using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaHMS.Domain.Contracts.AccountingModule.DebitNotice;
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
    public class DebitNoticeService(
        IUnitOfWork unitOfWork,
        ILogger<DebitNoticeService> logger,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager,
        IDailyRestrictionService dailyRestrictionService) : IDebitNoticeService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<DebitNoticeService> _logger = logger;
        private readonly INotificationService _notificationService = notificationService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;

        public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(DebitNoticeRequest request, CancellationToken cancellationToken = default)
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

                var debitNoticeNumber = await GenerateDebitNoticeNumber(cancellationToken);

                var supplier = await _unitOfWork.Repository<Supplier>()
                    .Query(s => s.AccountId == request.AccountId && !s.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                decimal remainingAmount = request.Amount;
                List<ReceiptPayment> payments = new List<ReceiptPayment>();
                decimal totalPaidToReceipts = 0;

                if (supplier != null)
                {
                    var pendingReceipts = await _unitOfWork.Repository<ReceiptPermission>()
                        .Query(r => r.TargetId == supplier.Id &&
                                   r.Type == ReceiptType.Supplier &&
                                   !r.IsPaid &&
                                   r.RemainingAmount > 0 &&
                                   !r.IsDeleted)
                        .Include(r => r.Items)
                        .Include(r => r.Payments)
                        .OrderBy(r => r.PermissionDate)
                        .ToListAsync(cancellationToken);

                    foreach (var receipt in pendingReceipts)
                    {
                        if (remainingAmount <= 0) break;

                        decimal paymentAmount = Math.Min(receipt.RemainingAmount, remainingAmount);

                        var payment = new ReceiptPayment
                        {
                            ReceiptPermissionId = receipt.Id,
                            Amount = paymentAmount,
                            PaymentDate = DateTime.UtcNow,
                            PaymentType = PaymentType.Credit,
                            DocumentNumber = debitNoticeNumber
                        };

                        payments.Add(payment);
                        totalPaidToReceipts += paymentAmount;

                        receipt.PaidAmount = (receipt.Payments?.Sum(p => p.Amount) ?? 0m) + paymentAmount;
                        var receiptTotal = receipt.Items?.Sum(i => i.TotalPrice) ?? 0m;
                        receipt.RemainingAmount = Math.Max(0, receiptTotal - receipt.PaidAmount);
                        receipt.IsPaid = receipt.PaidAmount >= receiptTotal;

                        _unitOfWork.Repository<ReceiptPermission>().Update(receipt);
                        remainingAmount -= paymentAmount;
                    }
                }
                await _unitOfWork.CompleteAsync(cancellationToken);

                var debitNotice = new DebitNotice
                {
                    Date = request.Date,
                    BankId = request.BankId,
                    AccountId = request.AccountId,
                    CheckNumber = request.CheckNumber,
                    Amount = request.Amount,
                    Notes = request.Notes,
                    DebitNoticeNumber = debitNoticeNumber
                };

                await _unitOfWork.Repository<DebitNotice>().AddAsync(debitNotice, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (payments.Any())
                {
                    foreach (var payment in payments)
                    {
                        await _unitOfWork.Repository<ReceiptPayment>().AddAsync(payment, cancellationToken);
                    }
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                bank.CurrentBalance -= request.Amount;
                _unitOfWork.Repository<Bank>().Update(bank);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = debitNoticeNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Banks,
                    RestrictionDate = request.Date,
                    Description = request.Notes ??
                    (totalPaidToReceipts > 0
                        ? $"سحب بنكي مع سداد فواتير بقيمة {totalPaidToReceipts:N2}"
                        : $"سحب بنكي لسداد مستحقات '{account.NameAR}'"),
                    Details = [
                    new DailyRestrictionDetail
                {
                    AccountId = request.AccountId,
                    CostCenterId = null,
                    Debit = request.Amount,
                    Credit = 0,
                    Note = totalPaidToReceipts > 0
                        ? $"مدين: سحب بنكي (إشعار خصم رقم {debitNoticeNumber}) بقيمة {request.Amount:N2} لـ '{account.NameAR}' - تم تخصيص {totalPaidToReceipts:N2} لسداد فواتير"
                        : $"مدين: سحب بنكي (إشعار خصم رقم {debitNoticeNumber}) بقيمة {request.Amount:N2} لـ '{account.NameAR}' من البنك '{bank.Name}'",
                    From = bank.Name,
                    To = account.NameAR
                },
                new DailyRestrictionDetail
                {
                    AccountId = bank.AccountId,
                    CostCenterId = null,
                    Debit = 0,
                    Credit = request.Amount,
                    Note = totalPaidToReceipts > 0
                        ? $"دائن: خصم بنكي (إشعار خصم رقم {debitNoticeNumber}) بقيمة {request.Amount:N2} من '{bank.Name}' - تم سداد {totalPaidToReceipts:N2} من الفواتير"
                        : $"دائن: خصم بنكي (إشعار خصم رقم {debitNoticeNumber}) بقيمة {request.Amount:N2} من '{bank.Name}' لسداد مستحقات '{account.NameAR}'",
                    From = bank.Name,
                    To = account.NameAR
                }
                ]
                };
                await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                debitNotice.DailyRestrictionId = dailyRestriction.Id;
                _unitOfWork.Repository<DebitNotice>().Update(debitNotice);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                await SendDebitNoticeNotification(debitNotice, "created", cancellationToken);

                return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.AddSuccess, new PartialDailyRestrictionResponse
                {
                    Id = debitNotice.Id,
                    AccountingGuidanceName = AccountingGuidances.Banks.ToString(),
                    Amount = request.Amount,
                    From = bank.Name,
                    To = account.NameAR,
                    RestrictionDate = dailyRestriction.RestrictionDate,
                    RestrictionNumber = dailyRestriction.RestrictionNumber,
                    Number = debitNoticeNumber
                });
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error creating debit notification");
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var debitNotice = await _unitOfWork.Repository<DebitNotice>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Bank)
                    .FirstOrDefaultAsync(cancellationToken);

                if (debitNotice == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                bool isDeleting = !debitNotice.IsDeleted;
                debitNotice.IsDeleted = isDeleting;

                if (debitNotice.Bank != null)
                {
                    if (isDeleting)
                    {
                        debitNotice.Bank.CurrentBalance += debitNotice.Amount;
                    }
                    else
                    {
                        debitNotice.Bank.CurrentBalance -= debitNotice.Amount;
                    }
                    _unitOfWork.Repository<Bank>().Update(debitNotice.Bank);
                }

                if (debitNotice.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .GetByIdAsync(debitNotice.DailyRestrictionId.Value, cancellationToken);

                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                var receiptPayments = await _unitOfWork.Repository<ReceiptPayment>()
                    .Query(p => p.DocumentNumber == debitNotice.DebitNoticeNumber)
                    .Include(p => p.ReceiptPermission)
                    .ThenInclude(rp => rp.Items)
                    .ToListAsync(cancellationToken);

                if (receiptPayments.Any())
                {
                    foreach (var payment in receiptPayments)
                    {
                        if (isDeleting)
                        {
                            if (payment.ReceiptPermission != null)
                            {
                                payment.ReceiptPermission.PaidAmount -= payment.Amount;
                                var receiptTotal = payment.ReceiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                                payment.ReceiptPermission.RemainingAmount = Math.Max(0, receiptTotal - payment.ReceiptPermission.PaidAmount);
                                payment.ReceiptPermission.IsPaid = payment.ReceiptPermission.PaidAmount >= receiptTotal;

                                _unitOfWork.Repository<ReceiptPermission>().Update(payment.ReceiptPermission);
                            }

                            _unitOfWork.Repository<ReceiptPayment>().Remove(payment);
                        }
                        else
                        {
                            if (payment.ReceiptPermission != null)
                            {
                                payment.ReceiptPermission.PaidAmount += payment.Amount;
                                var receiptTotal = payment.ReceiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                                payment.ReceiptPermission.RemainingAmount = Math.Max(0, receiptTotal - payment.ReceiptPermission.PaidAmount);
                                payment.ReceiptPermission.IsPaid = payment.ReceiptPermission.PaidAmount >= receiptTotal;

                                _unitOfWork.Repository<ReceiptPermission>().Update(payment.ReceiptPermission);
                            }

                            payment.IsDeleted = false;
                            _unitOfWork.Repository<ReceiptPayment>().Update(payment);
                        }
                    }
                }

                _unitOfWork.Repository<DebitNotice>().Update(debitNotice);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var message = isDeleting ? "تم حذف إشعار الخصم بنجاح" : "تم استعادة إشعار الخصم بنجاح";
                return ApiResponse<string>.Success(AppErrors.Success, message);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error toggling debit notice");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<DebitNoticeResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DebitNoticeSpecification(searchRequest);

                var debitNotices = await _unitOfWork.Repository<DebitNotice>().ListAsync(spec, cancellationToken);

                var countSpec = new DebitNoticeSpecification(searchRequest);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<DebitNotice>().CountBySpecAsync(countSpec, cancellationToken);

                var data = debitNotices.Select(n => new DebitNoticeResponse
                {
                    Id = n.Id,
                    DebitNoticeNumber = n.DebitNoticeNumber,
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
                    CreatedById = n.CreatedById,
                    CreatedBy = n.CreatedBy,
                    CreatedOn = n.CreatedOn,
                    UpdatedById = n.UpdatedById,
                    UpdatedBy = n.UpdatedBy,
                    UpdatedOn = n.UpdatedOn
                }).ToList();

                var pagedResponse = new PagedResponse<DebitNoticeResponse>(data, totalCount, searchRequest.PageNumber, searchRequest.PageSize);

                return ApiResponse<PagedResponse<DebitNoticeResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<DebitNoticeResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<DebitNoticeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ApiResponse<DebitNoticeResponse>.Failure(new ErrorModel("Invalid debit notice id.", AppStatusCode.Failed));

            var spec = new DebitNoticeSpecification(id);
            var debitNotice = await _unitOfWork.Repository<DebitNotice>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (debitNotice == null || debitNotice.IsDeleted)
                return ApiResponse<DebitNoticeResponse>.Failure(AppErrors.NotFound);

            var response = new DebitNoticeResponse
            {
                Id = debitNotice.Id,
                DebitNoticeNumber = debitNotice.DebitNoticeNumber,
                Date = debitNotice.Date,
                BankId = debitNotice.BankId,
                BankName = debitNotice.Bank?.Name ?? string.Empty,
                AccountId = debitNotice.AccountId,
                AccountName = debitNotice.Account?.NameAR ?? string.Empty,
                CheckNumber = debitNotice.CheckNumber ?? string.Empty,
                Amount = debitNotice.Amount,
                Notes = debitNotice.Notes,
                IsDeleted = debitNotice.IsDeleted,
                DailyRestriction = debitNotice.DailyRestriction != null
                    ? new PartialDailyRestrictionResponse
                    {
                        Id = debitNotice.DailyRestriction.Id,
                        RestrictionNumber = debitNotice.DailyRestriction.RestrictionNumber,
                        RestrictionDate = debitNotice.DailyRestriction.RestrictionDate,
                        AccountingGuidanceName = debitNotice.DailyRestriction.AccountingGuidance.GetArabicValue(),
                        From = debitNotice.Bank?.Name ?? string.Empty,
                        To = debitNotice.Account?.NameAR ?? string.Empty,
                        Amount = debitNotice.Amount
                    }
                    : new PartialDailyRestrictionResponse(),
                CreatedById = debitNotice.CreatedById,
                CreatedBy = debitNotice.CreatedBy,
                CreatedOn = debitNotice.CreatedOn,
                UpdatedById = debitNotice.UpdatedById,
                UpdatedBy = debitNotice.UpdatedBy,
                UpdatedOn = debitNotice.UpdatedOn
            };

            return ApiResponse<DebitNoticeResponse>.Success(AppErrors.Success, response);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, DebitNoticeRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var debitNotice = await _unitOfWork.Repository<DebitNotice>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Bank)
                    .FirstOrDefaultAsync(cancellationToken);

                if (debitNotice == null || debitNotice.IsDeleted)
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

                decimal amountDifference = request.Amount - debitNotice.Amount;

                if (debitNotice.Bank != null)
                {
                    debitNotice.Bank.CurrentBalance += debitNotice.Amount;
                    _unitOfWork.Repository<Bank>().Update(debitNotice.Bank);
                }

                bank.CurrentBalance -= request.Amount;
                _unitOfWork.Repository<Bank>().Update(bank);

                debitNotice.Date = request.Date;
                debitNotice.BankId = request.BankId;
                debitNotice.AccountId = request.AccountId;
                debitNotice.CheckNumber = request.CheckNumber;
                debitNotice.Amount = request.Amount;
                debitNotice.Notes = request.Notes;

                _unitOfWork.Repository<DebitNotice>().Update(debitNotice);

                if (amountDifference != 0)
                {
                    await HandleReceiptPaymentsUpdate(debitNotice, amountDifference, cancellationToken);
                }

                if (debitNotice.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>()
                        .Query(x => x.Id == debitNotice.DailyRestrictionId.Value)
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (restriction != null)
                    {
                        restriction.RestrictionDate = request.Date;
                        restriction.Description = request.Notes;
                        restriction.DocumentNumber = debitNotice.DebitNoticeNumber;

                        foreach (var detail in restriction.Details)
                        {
                            if (detail.AccountId == bank.AccountId || detail.AccountId == request.AccountId)
                            {
                                detail.Debit = detail.Debit > 0 ? request.Amount : 0;
                                detail.Credit = detail.Credit > 0 ? request.Amount : 0;

                                detail.Note = $"إشعار خصم {debitNotice.DebitNoticeNumber} - {request.Notes}";
                                detail.From = bank.Name;
                                detail.To = account.NameAR;
                            }
                        }

                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                await SendDebitNoticeNotification(debitNotice, "updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error updating debit notice");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task HandleReceiptPaymentsUpdate(DebitNotice debitNotice, decimal amountDifference, CancellationToken cancellationToken)
        {
            var existingPayments = await _unitOfWork.Repository<ReceiptPayment>()
                .Query(p => p.DocumentNumber == debitNotice.DebitNoticeNumber)
                .Include(p => p.ReceiptPermission)
                .ThenInclude(rp => rp.Items)
                .ToListAsync(cancellationToken);

            if (amountDifference > 0)
            {
                await ApplyAdditionalReceiptPayments(debitNotice, amountDifference, cancellationToken);
            }
            else if (amountDifference < 0)
            {
                await RefundPartialReceiptPayments(debitNotice, Math.Abs(amountDifference), existingPayments, cancellationToken);
            }
        }

        private async Task ApplyAdditionalReceiptPayments(DebitNotice debitNotice, decimal additionalAmount, CancellationToken cancellationToken)
        {
            var supplier = await _unitOfWork.Repository<Supplier>()
                .Query(s => s.AccountId == debitNotice.AccountId && !s.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (supplier != null)
            {
                var pendingReceipts = await _unitOfWork.Repository<ReceiptPermission>()
                    .Query(r => r.TargetId == supplier.Id &&
                               r.Type == ReceiptType.Supplier &&
                               !r.IsPaid &&
                               r.RemainingAmount > 0 &&
                               !r.IsDeleted)
                    .Include(r => r.Items)
                    .Include(r => r.Payments)
                    .OrderBy(r => r.PermissionDate)
                    .ToListAsync(cancellationToken);

                decimal remainingAmount = additionalAmount;

                foreach (var receipt in pendingReceipts)
                {
                    if (remainingAmount <= 0) break;

                    decimal paymentAmount = Math.Min(receipt.RemainingAmount, remainingAmount);

                    var payment = new ReceiptPayment
                    {
                        ReceiptPermissionId = receipt.Id,
                        Amount = paymentAmount,
                        PaymentDate = DateTime.UtcNow,
                        PaymentType = PaymentType.Credit,
                        DocumentNumber = debitNotice.DebitNoticeNumber
                    };

                    await _unitOfWork.Repository<ReceiptPayment>().AddAsync(payment, cancellationToken);

                    receipt.PaidAmount = (receipt.Payments?.Sum(p => p.Amount) ?? 0m) + paymentAmount;
                    var receiptTotal = receipt.Items?.Sum(i => i.TotalPrice) ?? 0m;
                    receipt.RemainingAmount = Math.Max(0, receiptTotal - receipt.PaidAmount);
                    receipt.IsPaid = receipt.PaidAmount >= receiptTotal;

                    _unitOfWork.Repository<ReceiptPermission>().Update(receipt);
                    remainingAmount -= paymentAmount;
                }
            }
        }

        private async Task RefundPartialReceiptPayments(DebitNotice debitNotice, decimal refundAmount, List<ReceiptPayment> existingPayments, CancellationToken cancellationToken)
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
                    _unitOfWork.Repository<ReceiptPayment>().Remove(payment);
                }
                else
                {
                    payment.Amount -= refundAmountForThisPayment;
                    _unitOfWork.Repository<ReceiptPayment>().Update(payment);
                }

                if (payment.ReceiptPermission != null)
                {
                    payment.ReceiptPermission.PaidAmount -= refundAmountForThisPayment;
                    var receiptTotal = payment.ReceiptPermission.Items?.Sum(i => i.TotalPrice) ?? 0m;
                    payment.ReceiptPermission.RemainingAmount = Math.Max(0, receiptTotal - payment.ReceiptPermission.PaidAmount);
                    payment.ReceiptPermission.IsPaid = payment.ReceiptPermission.PaidAmount >= receiptTotal;

                    _unitOfWork.Repository<ReceiptPermission>().Update(payment.ReceiptPermission);
                }

                remainingRefund -= refundAmountForThisPayment;
            }
        }

        // send notifications method
        private async Task SendDebitNoticeNotification(DebitNotice notice, string action, CancellationToken cancellationToken)
        {
            var notificationType = action switch
            {
                "created" => "DebitNotification.Created",
                "updated" => "DebitNotification.Updated",
                _ => "DebitNotification.General"
            };

            var dateStr = notice.Date?.ToString("yyyy-MM-dd");
            var message = action switch
            {
                "created" => $"تم إنشاء إشعار خصم جديد رقم {notice.Id} بمبلغ {notice.Amount:N2} بتاريخ {dateStr}",
                "updated" => $"تم تعديل الإشعار خصم رقم {notice.Id}",
                _ => $"تم تنفيذ إجراء '{action}' على الإشعار خصم رقم {notice.Id} بمبلغ {notice.Amount:N2}"
            };

            IList<ApplicationUser>? allUsers = null;

            try
            {
                allUsers = await _userManager.Users
                    .Where(u => u.IsActive)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Found {UserCount} active users to send debit notifications", allUsers.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load all users for debit notification");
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
                _logger.LogWarning("No users found to send debit notifications");
                return;
            }

            var url = $"/finance-managment/deduct-notices";

            _logger.LogInformation("Sending debit notification to {RecipientCount} users", recipients.Count);

            var tasks = recipients.Select(async userId =>
            {
                try
                {
                    var result = await _notificationService.CreateNotificationAsync(userId, message, notificationType, url, cancellationToken);
                    if (result == null || !result.IsSuccess)
                    {
                        _logger.LogWarning("Failed creating debit notification for user {UserId}. Response: {ResponseMessage}", userId, result?.Message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "فشل إرسال إشعار الخصم للمستخدم {UserId}", userId);
                }
            }).ToList();

            await Task.WhenAll(tasks);

            _logger.LogInformation("Successfully sent debit notifications to {SuccessCount} out of {TotalCount} users",
                tasks.Count(t => t.IsCompletedSuccessfully), recipients.Count);
        }
        private async Task<string> GenerateDebitNoticeNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<DebitNotice>()
                .CountAsync(x => x.Date!.Value.Year == year, cancellationToken);
            return $"DN-{year}-{(count + 1):D5}";
        }
    }
}
