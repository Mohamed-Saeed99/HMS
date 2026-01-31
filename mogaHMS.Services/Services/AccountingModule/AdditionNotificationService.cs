using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.AdditionNotice;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.AccountingModule;
using mogaHMS.Domain.Interfaces.Notifications;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class AdditionNotificationService(
        IUnitOfWork unitOfWork,
        ILogger<AdditionNotificationService> logger,
        IDailyRestrictionService dailyRestrictionService,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager) : IAdditionNotificationService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<AdditionNotificationService> _logger = logger;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
        private readonly INotificationService _notificationService = notificationService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(AdditionNotificationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var account = await _unitOfWork.Repository<AccountTree>()
                    .Query(x => x.Id == request.AccountId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (account == null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.NotFound);

                var bank = await _unitOfWork.Repository<Bank>()
                    .Query(x => x.Id == request.BankId && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (bank == null)
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.NotFound);

                var additionNoticeNumber = await GenerateAdditionNoticeNumber(cancellationToken);

                var customer = await _unitOfWork.Repository<Customer>()
                    .Query(c => c.AccountId == request.AccountId && !c.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                decimal remainingAmount = request.Amount;
                List<InvoicePayment> payments = new List<InvoicePayment>();
                decimal totalPaidToInvoices = 0;


                var notification = new AdditionNotice
                {
                    Date = request.Date,
                    BankId = request.BankId,
                    AccountId = request.AccountId,
                    CheckNumber = request.CheckNumber,
                    Amount = request.Amount,
                    Notes = request.Notes,
                    AdditionNoticeNumber = additionNoticeNumber
                };

                await _unitOfWork.Repository<AdditionNotice>().AddAsync(notification, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (payments.Any())
                {
                    foreach (var payment in payments)
                    {
                        await _unitOfWork.Repository<InvoicePayment>().AddAsync(payment, cancellationToken);
                    }
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                bank.CurrentBalance += request.Amount;
                _unitOfWork.Repository<Bank>().Update(bank);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = additionNoticeNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Banks,
                    RestrictionDate = request.Date,
                    Description = request.Notes ??
                      (totalPaidToInvoices > 0
                          ? $"إيداع بنكي مع سداد فواتير بقيمة {totalPaidToInvoices:N2}"
                          : $"إيداع بنكي من {account.NameAR}"),
                    Details = [
                    new DailyRestrictionDetail
                    {
                        AccountId = bank.AccountId,
                        CostCenterId = null,
                        Debit = request.Amount,
                        Credit = 0,
                        Note = totalPaidToInvoices > 0
                            ? $"مدين: إيداع بنكي (إشعار إضافة رقم {additionNoticeNumber}) بقيمة {request.Amount:N2} في '{bank.Name}' - تم تخصيص {totalPaidToInvoices:N2} لسداد فواتير"
                            : $"مدين: إيداع بنكي (إشعار إضافة رقم {additionNoticeNumber}) بقيمة {request.Amount:N2} في '{bank.Name}' من {account.NameAR}",
                        From = account.NameAR,
                        To = bank.Name
                    },

                    new DailyRestrictionDetail
                    {
                        AccountId = request.AccountId,
                        CostCenterId = null,
                        Debit = 0,
                        Credit = request.Amount,
                        Note = totalPaidToInvoices > 0
                            ? $"دائن: إيداع بنكي (إشعار إضافة رقم {additionNoticeNumber}) بقيمة {request.Amount:N2} - تم سداد {totalPaidToInvoices:N2} من الفواتير"
                            : $"دائن: إيداع بنكي (إشعار إضافة رقم {additionNoticeNumber}) بقيمة {request.Amount:N2} من {account.NameAR} إلى البنك",
                        From = account.NameAR,
                        To = bank.Name
                    }
                    ]
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                notification.DailyRestrictionId = dailyRestriction.Id;
                _unitOfWork.Repository<AdditionNotice>().Update(notification);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var response = new PartialDailyRestrictionResponse
                {
                    Id = notification.Id,
                    AccountingGuidanceName = AccountingGuidances.Banks.ToString(),
                    Amount = request.Amount,
                    From = account.NameAR,
                    To = bank.Name,
                    RestrictionDate = dailyRestriction.RestrictionDate,
                    RestrictionNumber = dailyRestriction.RestrictionNumber,
                    Number = additionNoticeNumber
                };

                await SendAdditionalNotification(notification, "created", cancellationToken);

                return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.AddSuccess, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error creating addition notification");
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                if (id <= 0)
                    return ApiResponse<string>.Failure(new ErrorModel("Invalid notification id.", AppStatusCode.Failed));

                var notification = await _unitOfWork.Repository<AdditionNotice>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Bank)
                    .FirstOrDefaultAsync(cancellationToken);

                if (notification == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                bool isDeleting = !notification.IsDeleted;
                notification.IsDeleted = isDeleting;

                if (notification.Bank != null)
                {
                    if (isDeleting)
                    {
                        notification.Bank.CurrentBalance -= notification.Amount;
                    }
                    else
                    {
                        notification.Bank.CurrentBalance += notification.Amount;
                    }
                    _unitOfWork.Repository<Bank>().Update(notification.Bank);
                }

                if (notification.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .GetByIdAsync(notification.DailyRestrictionId.Value, cancellationToken);

                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                var invoicePayments = await _unitOfWork.Repository<InvoicePayment>()
                    .Query(p => p.DocumentNumber == notification.AdditionNoticeNumber)
                    .Include(p => p.Invoice)
                    .ToListAsync(cancellationToken);


                _unitOfWork.Repository<AdditionNotice>().Update(notification);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var message = isDeleting ? "تم حذف إشعار الإضافة بنجاح" : "تم استعادة إشعار الإضافة بنجاح";
                return ApiResponse<string>.Success(AppErrors.Success, message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error toggling addition notification");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<AdditionNotificationResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new AdditionNotificationSpecification(searchRequest);

                var notifications = await _unitOfWork.Repository<AdditionNotice>().ListAsync(spec, cancellationToken);

                var countSpec = new AdditionNotificationSpecification(searchRequest);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<AdditionNotice>().CountBySpecAsync(countSpec, cancellationToken);

                var data = notifications.Select(n => new AdditionNotificationResponse
                {
                    Id = n.Id,
                    AdditionNoticeNumber = n.AdditionNoticeNumber,
                    Date = n.Date,
                    BankId = n.BankId,
                    BankName = n.Bank?.Name ?? string.Empty,
                    AccountId = n.AccountId,
                    AccountName = n.Account?.NameAR ?? string.Empty,
                    CheckNumber = n.CheckNumber ?? string.Empty,
                    Amount = n.Amount,
                    Notes = n.Notes,
                    IsDeleted = n.IsDeleted,
                    DailyRestriction = n.DailyRestriction != null
                        ? new PartialDailyRestrictionResponse
                        {
                            Id = n.DailyRestriction.Id,
                            RestrictionNumber = n.DailyRestriction.RestrictionNumber,
                            RestrictionDate = n.DailyRestriction.RestrictionDate,
                            AccountingGuidanceName = n.DailyRestriction.AccountingGuidance.ToString(),
                            From = n.Bank?.Name ?? string.Empty,
                            To = n.Account?.NameAR ?? string.Empty,
                            Amount = n.Amount
                        }
                        : new PartialDailyRestrictionResponse(),

                }).ToList();

                var pagedResponse = new PagedResponse<AdditionNotificationResponse>(data, totalCount, searchRequest.PageNumber, searchRequest.PageSize);

                return ApiResponse<PagedResponse<AdditionNotificationResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<AdditionNotificationResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<AdditionNotificationResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ApiResponse<AdditionNotificationResponse>.Failure(new ErrorModel("Invalid notification id.", AppStatusCode.Failed));

            var spec = new AdditionNotificationSpecification(id);
            var notification = await _unitOfWork.Repository<AdditionNotice>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (notification == null || notification.IsDeleted)
                return ApiResponse<AdditionNotificationResponse>.Failure(AppErrors.NotFound);

            var response = new AdditionNotificationResponse
            {
                Id = notification.Id,
                AdditionNoticeNumber = notification.AdditionNoticeNumber,
                Date = notification.Date,
                BankId = notification.BankId,
                BankName = notification.Bank?.Name ?? string.Empty,
                AccountId = notification.AccountId,
                AccountName = notification.Account?.NameAR ?? string.Empty,
                CheckNumber = notification.CheckNumber ?? string.Empty,
                Amount = notification.Amount,
                Notes = notification.Notes,
                IsDeleted = notification.IsDeleted,
                DailyRestriction = notification.DailyRestriction != null
                    ? new PartialDailyRestrictionResponse
                    {
                        Id = notification.DailyRestriction.Id,
                        RestrictionNumber = notification.DailyRestriction.RestrictionNumber,
                        RestrictionDate = notification.DailyRestriction.RestrictionDate,
                        AccountingGuidanceName = notification.DailyRestriction.AccountingGuidance.GetArabicValue(),
                        From = notification.Bank?.Name ?? string.Empty,
                        To = notification.Account?.NameAR ?? string.Empty,
                        Amount = notification.Amount
                    }
                    : new PartialDailyRestrictionResponse(),
                CreatedById = notification.CreatedById,
                CreatedBy = notification.CreatedBy,
                CreatedOn = notification.CreatedOn,
                UpdatedById = notification.UpdatedById,
                UpdatedBy = notification.UpdatedBy,
                UpdatedOn = notification.UpdatedOn
            };

            return ApiResponse<AdditionNotificationResponse>.Success(AppErrors.Success, response);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, AdditionNotificationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var notification = await _unitOfWork.Repository<AdditionNotice>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Bank)
                    .FirstOrDefaultAsync(cancellationToken);

                if (notification == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var account = await _unitOfWork.Repository<AccountTree>()
                    .Query(x => x.Id == request.AccountId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (account == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var bank = await _unitOfWork.Repository<Bank>()
                    .Query(x => x.Id == request.BankId && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (bank == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                decimal amountDifference = request.Amount - notification.Amount;

                if (notification.Bank != null)
                {
                    notification.Bank.CurrentBalance -= notification.Amount;
                    _unitOfWork.Repository<Bank>().Update(notification.Bank);
                }

                bank.CurrentBalance += request.Amount;
                _unitOfWork.Repository<Bank>().Update(bank);

                notification.Date = request.Date;
                notification.BankId = request.BankId;
                notification.AccountId = request.AccountId;
                notification.CheckNumber = request.CheckNumber;
                notification.Amount = request.Amount;
                notification.Notes = request.Notes;

                _unitOfWork.Repository<AdditionNotice>().Update(notification);

                if (amountDifference != 0)
                {
                    await HandleInvoicePaymentsUpdate(notification, amountDifference, cancellationToken);
                }

                if (notification.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .Query(x => x.Id == notification.DailyRestrictionId.Value)
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (restriction != null)
                    {
                        restriction.RestrictionDate = request.Date;
                        restriction.Description = request.Notes;
                        restriction.DocumentNumber = notification.AdditionNoticeNumber;

                        foreach (var detail in restriction.Details)
                        {
                            if (detail.AccountId == bank.AccountId || detail.AccountId == request.AccountId)
                            {
                                detail.Debit = detail.Debit > 0 ? request.Amount : 0;
                                detail.Credit = detail.Credit > 0 ? request.Amount : 0;

                                detail.Note = $"إشعار إضافة {notification.AdditionNoticeNumber} - {request.Notes}";
                                detail.From = account.NameAR;
                                detail.To = bank.Name;
                            }
                        }

                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                await SendAdditionalNotification(notification, "updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error updating addition notification");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task HandleInvoicePaymentsUpdate(AdditionNotice notification, decimal amountDifference, CancellationToken cancellationToken)
        {
            var existingPayments = await _unitOfWork.Repository<InvoicePayment>()
                .Query(p => p.DocumentNumber == notification.AdditionNoticeNumber)
                .Include(p => p.Invoice)
                .ToListAsync(cancellationToken);

            if (amountDifference > 0)
            {
                await ApplyAdditionalPayments(notification, amountDifference, cancellationToken);
            }
            else if (amountDifference < 0)
            {
                await RefundPartialPayments(notification, Math.Abs(amountDifference), existingPayments, cancellationToken);
            }
        }

        private async Task ApplyAdditionalPayments(AdditionNotice notification, decimal additionalAmount, CancellationToken cancellationToken)
        {
            var customer = await _unitOfWork.Repository<Customer>()
                .Query(c => c.AccountId == notification.AccountId && !c.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

        }

        private async Task RefundPartialPayments(AdditionNotice notification, decimal refundAmount, List<InvoicePayment> existingPayments, CancellationToken cancellationToken)
        {
            decimal remainingRefund = refundAmount;

            var paymentsToRefund = existingPayments
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            foreach (var payment in paymentsToRefund)
            {
                if (remainingRefund <= 0) break;

                decimal refundAmountForThisPayment = Math.Min(payment.Amount, remainingRefund);

                if (refundAmountForThisPayment == payment.Amount)
                {
                    _unitOfWork.Repository<InvoicePayment>().Remove(payment);
                }
                else
                {
                    payment.Amount -= refundAmountForThisPayment;
                    _unitOfWork.Repository<InvoicePayment>().Update(payment);
                }


                remainingRefund -= refundAmountForThisPayment;
            }
        }

        private async Task SendAdditionalNotification(AdditionNotice notice, string action, CancellationToken cancellationToken)
        {
            var notificationType = action switch
            {
                "created" => "AdditionNotification.Created",
                "updated" => "AdditionNotification.Updated",
                _ => "AdditionNotification.General"
            };

            var dateStr = notice.Date?.ToString("yyyy-MM-dd");

            var message = action switch
            {
                "created" => $"تم إنشاء إشعار اضافة جديد رقم {notice.Id} بمبلغ {notice.Amount:N2} بتاريخ {dateStr}",
                "updated" => $"تم تعديل اشعار الاضافة رقم {notice.Id}",
                _ => $"تم تنفيذ إجراء '{action}' على اشعار اضافة رقم {notice.Id} بمبلغ {notice.Amount:N2}"
            };

            // ⬇️ التعديل هنا: جلب كل المستخدمين بدل roles معينة
            IList<ApplicationUser>? allUsers = null;

            try
            {
                allUsers = await _userManager.Users
                    .Where(u => u.IsActive)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Found {UserCount} active users to send notifications", allUsers.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load all users for notification");
                return;
            }

            var recipients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (allUsers != null && allUsers.Count > 0)
            {
                foreach (var user in allUsers)
                {
                    if (!string.IsNullOrWhiteSpace(user?.Id))
                        recipients.Add(user.Id);
                }
            }

            if (recipients.Count == 0)
            {
                _logger.LogWarning("No users found to send notifications");
                return;
            }

            var url = $"/finance-managment/add-notice";

            _logger.LogInformation("Sending notification to {RecipientCount} users", recipients.Count);

            var tasks = recipients.Select(async userId =>
            {
                try
                {
                    var result = await _notificationService.CreateNotificationAsync(userId, message, notificationType, url, cancellationToken);
                    if (result == null || !result.IsSuccess)
                    {
                        _logger.LogWarning("Failed creating notification for user {UserId}. Response: {ResponseMessage}", userId, result?.Message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "فشل إرسال الإشعار للمستخدم {UserId}", userId);
                }
            }).ToList();

            await Task.WhenAll(tasks);

            _logger.LogInformation("Successfully sent notifications to {SuccessCount} out of {TotalCount} users",
                tasks.Count(t => t.IsCompletedSuccessfully), recipients.Count);
        }

        private async Task<string> GenerateAdditionNoticeNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<AdditionNotice>()
                .CountAsync(x => x.Date!.Value.Year == year, cancellationToken);
            return $"AN-{year}-{(count + 1):D5}";
        }
    }

}
