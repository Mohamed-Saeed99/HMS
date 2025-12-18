using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MimeKit;
using mogaHMS.Domain.Contracts.ProcurementModule.PriceQuotation;
using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest;
using mogaHMS.Domain.Interfaces.Notifications;
using mogaHMS.Domain.Interfaces.ProcurementModule;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ProcurementModule
{
    public class PurchaseRequestService(
        IUnitOfWork unitOfWork,
        ILogger<PurchaseRequestService> logger,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager) : IPurchaseRequestService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<PurchaseRequestService> _logger = logger;
        private readonly INotificationService _notificationService = notificationService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ApiResponse<string>> CreatePurchaseRequestAsync(PurchaseRequestRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine("Starting CreatePurchaseRequestAsync...");

                await _unitOfWork.BeginTransactionAsync(cancellationToken);
                Console.WriteLine("Transaction started.");

                var storeExists = await _unitOfWork.Repository<Store>()
                                     .AnyAsync(s => s.Id == request.StoreId, cancellationToken);

                if (!storeExists)
                {
                    Console.WriteLine("Store not found.");
                    return ApiResponse<string>.Failure(new ErrorModel("Store not Found", AppStatusCode.NotFound));
                }

                Console.WriteLine("Store exists. Creating purchase request...");


                var token = Guid.NewGuid().ToString();
                Console.WriteLine($"Generated SecurityToken: {token}");

                var purchaseRequest = new PurchaseRequest
                {
                    StoreId = request.StoreId,
                    RequestDate = request.RequestDate,
                    RequestNumber = await GenerateRequestNumber(cancellationToken),
                    Purpose = request.Purpose,
                    Notes = request.Notes,
                    DueDate = request.DueDate,
                    Items = request.Items.Select(i => new PurchaseRequestItem
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        Notes = i.Notes,
                    }).ToList()
                };

                await _unitOfWork.Repository<PurchaseRequest>().AddAsync(purchaseRequest, cancellationToken);
                Console.WriteLine("Purchase request added to repository.");

                await _unitOfWork.CompleteAsync(cancellationToken);
                Console.WriteLine("UnitOfWork completed after add.");


                Console.WriteLine("Calling SendPurchaseRequestEmail...");
                await SendPurchaseRequestEmail(purchaseRequest, "created", cancellationToken);

                await SendPurchaseRequestNotification(purchaseRequest, "created", cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                Console.WriteLine("Transaction committed.");

                return ApiResponse<string>.Success(AppErrors.AddSuccess, purchaseRequest.RequestNumber);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                Console.WriteLine("Exception caught in CreatePurchaseRequestAsync: " + ex.Message);
                var message = ex.InnerException?.Message ?? ex.Message;
                return ApiResponse<string>.Failure(new ErrorModel(message, AppStatusCode.Failed));
            }
        }

        private async Task SendPurchaseRequestEmail(PurchaseRequest request, string action, CancellationToken cancellationToken)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("mogasoftpage@gmail.com"));
            email.To.Add(MailboxAddress.Parse("magd@mogasoft.net"));
            email.Subject = $"طلب شراء {request.RequestNumber} - {action}";



            var approveUrl = $"https://mogasoft-erp.runasp.net/api/PurchaseRequests/{request.Id}/approve";
            var rejectUrl = $"https://mogasoft-erp.runasp.net/api/PurchaseRequests/{request.Id}/reject";

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<style>
    body {{
        font-family: Arial, sans-serif;
        background-color: #f4f6f9;
        padding: 20px;
        margin: 0;
        direction: rtl;
        text-align: right;
    }}
    .container {{
        background: white;
        max-width: 600px;
        margin: auto;
        padding: 20px;
        border-radius: 12px;
        box-shadow: 0 2px 10px rgba(0,0,0,0.1);
    }}
    .info {{
        background: #f8f9fa;
        padding: 12px;
        border-radius: 8px;
        margin-bottom: 15px;
        color: #34495e;
    }}
    .items {{
        padding: 0;
        list-style: none;
    }}
    .items li {{
        background: #ecf0f1;
        padding: 10px;
        margin-bottom: 8px;
        border-radius: 6px;
        font-size: 15px;
        color: #2c3e50;
    }}
    .items li span {{
        font-weight: bold;
        color: #16a085;
    }}
    .btns {{
        text-align: center;
        margin-top: 20px;
    }}
    .approve-btn, .reject-btn {{
        padding: 12px 25px;
        border-radius: 30px;
        font-size: 16px;
        text-decoration: none;
        font-weight: bold;
        margin: 5px;
        display: inline-block;
        color: white;
    }}
    .approve-btn {{ background: #27ae60; }}
    .reject-btn {{ background: #e74c3c; }}
    .footer {{
        text-align: center;
        font-size: 13px;
        color: #7f8c8d;
        margin-top: 25px;
        border-top: 1px solid #dcdde1;
        padding-top: 15px;
    }}
</style>
</head>
<body>

<div class='container'>

    <h3 style='color:#2c3e50; margin-top:0;'>🛒 طلب شراء — {request.RequestNumber}</h3>

    <div class='info'>
        <p><b>🏪 معرف الفرع:</b> {request.StoreId}</p>
        <p><b>🎯 الغرض:</b> {request.Purpose}</p>
        <p><b>📅 تاريخ الطلب:</b> {request.RequestDate:dd MMM yyyy}</p>
        <p><b>📝 ملاحظات:</b> {request.Notes}</p>
    </div>

    <h4 style='color:#34495e;'>📦 الأصناف المطلوبة</h4>
    <ul class='items'>
        {string.Join("", request.Items.Select(i => $@"
            <li>
                <span>معرف الصنف:</span> {i.ItemId}<br/>
                <span>الكمية:</span> {i.Quantity}<br/>
                <span>ملاحظات:</span> {i.Notes}
            </li>
        "))} 
    </ul>

    <div class='btns'>
        <a href='{approveUrl}' class='approve-btn'>✔ موافقة</a>
        <a href='{rejectUrl}' class='reject-btn'>✖ رفض</a>
    </div>

    <div class='footer'>
        <p>تم الإرسال عبر نظام الشراء باستخدام MailKit &amp; MimeKit</p>
        <p>&copy; 2025 جميع الحقوق محفوظة</p>
    </div>

</div>

</body>
</html>",
                ContentTransferEncoding = ContentEncoding.Base64
            };


            try
            {
                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls, cancellationToken);
                await smtp.AuthenticateAsync("mogasoftpage@gmail.com", "hhgyblcvvntpperd", cancellationToken);
                await smtp.SendAsync(email, cancellationToken);
                await smtp.DisconnectAsync(true, cancellationToken);
            }
            catch
            {
                throw;
            }
        }



        public async Task<ApiResponse<string>> UpdatePurchaseRequestStatusAsync(int requestId, PurchaseStatus status)
        {
            try
            {
                var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>().GetByIdAsync(requestId);
                if (purchaseRequest == null)
                {
                    Console.WriteLine($"Purchase request with ID {requestId} not found.");
                    return ApiResponse<string>.Failure(new ErrorModel("Purchase request not found", AppStatusCode.NotFound));
                }

                purchaseRequest.Status = status;
                await _unitOfWork.CompleteAsync();

                Console.WriteLine($"Purchase request {purchaseRequest.RequestNumber} status updated to {status}.");

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, purchaseRequest.RequestNumber);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating purchase request status: " + ex.Message);
                return ApiResponse<string>.Failure(new ErrorModel(ex.Message, AppStatusCode.Failed));
            }
        }





        public async Task<ApiResponse<string>> DeletePurchaseRequestAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>().GetByIdAsync(id, cancellationToken);
                if (purchaseRequest == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                var hasPurchaseOrder = await _unitOfWork.Repository<PurchaseOrder>()
                .AnyAsync(po => po.PurchaseRequestId == id && !po.IsDeleted, cancellationToken);
                if (hasPurchaseOrder)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف طلب الشراء لأنه مرتبط بأمر توريد.", AppStatusCode.Failed)
                    );
                }
                purchaseRequest.IsDeleted = !purchaseRequest.IsDeleted;

                _unitOfWork.Repository<PurchaseRequest>().Update(purchaseRequest);
                await _unitOfWork.CompleteAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<PurchaseRequestResponse>>> GetAllPurchaseRequestsAsync(SearchRequest search, CancellationToken cancellationToken = default)
        {
            var spec = new PurchaseRequestWithDetailsSpecification(search, asNoTracking: true);

            var purchaseRequests = await _unitOfWork.Repository<PurchaseRequest>()
                .ListAsync(spec, cancellationToken);

            var countSpec = new PurchaseRequestWithDetailsSpecification(search);
            countSpec.DisablePagination(); // To get the total count without pagination

            var totalCount = await _unitOfWork.Repository<PurchaseRequest>()
                .CountBySpecAsync(countSpec, cancellationToken);

            var purchaseRequestResponses = purchaseRequests.Select(pr => new PurchaseRequestResponse
            {
                Id = pr.Id,
                RequestNumber = pr.RequestNumber,
                DueDate = pr.DueDate,
                StoreId = pr.StoreId,
                StoreName = pr.Store.Name,
                Status = pr.Status.ToString(),
                Notes = pr.Notes,
                Purpose = pr.Purpose,
                RequestDate = pr.RequestDate,
                IsDeleted = pr.IsDeleted,
                Items = pr.Items.Select(i => new PurchaseRequestItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    Quantity = i.Quantity,
                    Notes = i.Notes,

                }).ToList(),

            }).ToList();

            var pagedResponse = new PagedResponse<PurchaseRequestResponse>(purchaseRequestResponses, totalCount, search.PageNumber, search.PageSize);

            return ApiResponse<PagedResponse<PurchaseRequestResponse>>.Success(AppErrors.Success, pagedResponse);
        }

        public async Task<ApiResponse<PurchaseRequestResponse>> GetPurchaseRequestByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var spec = new PurchaseRequestWithDetailsSpecification(id);

            var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (purchaseRequest == null)
                return ApiResponse<PurchaseRequestResponse>.Failure(AppErrors.NotFound);

            var response = new PurchaseRequestResponse
            {
                Id = purchaseRequest.Id,
                RequestNumber = purchaseRequest.RequestNumber,
                RequestDate = purchaseRequest.RequestDate,
                StoreId = purchaseRequest.StoreId,
                StoreName = purchaseRequest.Store.Name,
                Purpose = purchaseRequest.Purpose,
                Notes = purchaseRequest.Notes,
                DueDate = purchaseRequest.DueDate,
                Status = purchaseRequest.Status.ToString(),
                Items = purchaseRequest.Items.Select(i => new PurchaseRequestItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    Quantity = i.Quantity,
                    Notes = i.Notes,

                }).ToList(),


                CreatedBy = purchaseRequest.CreatedBy,
                CreatedById = purchaseRequest.CreatedById,
                CreatedOn = purchaseRequest.CreatedOn,
                UpdatedBy = purchaseRequest.UpdatedBy,
                UpdatedById = purchaseRequest.UpdatedById,
                UpdatedOn = purchaseRequest.UpdatedOn,

                PriceQuotation = purchaseRequest.AwardedQuotation != null
                        ? new PriceQuotationResponse
                        {
                            Id = purchaseRequest.AwardedQuotation.Id,
                            QuotationNumber = purchaseRequest.AwardedQuotation.QuotationNumber,
                            QuotationDate = purchaseRequest.AwardedQuotation.QuotationDate,
                            SupplierId = purchaseRequest.AwardedQuotation.SupplierId,
                            SupplierName = purchaseRequest.AwardedQuotation.Supplier?.Name ?? string.Empty,
                            Notes = purchaseRequest.AwardedQuotation.Notes,
                            Status = purchaseRequest.AwardedQuotation.Status.ToString(),
                            TotalAmount = purchaseRequest.AwardedQuotation.Items.Sum(i => i.Quantity * i.UnitPrice),
                            PurchaseRequestId = purchaseRequest.AwardedQuotation.PurchaseRequestId,
                            PurchaseRequestNumber = purchaseRequest.AwardedQuotation.PurchaseRequest?.RequestNumber ?? string.Empty,
                            Items = purchaseRequest.AwardedQuotation.Items.Select(i => new PriceQuotationItemResponse
                            {
                                ItemId = i.ItemId,
                                Name = i.Item.Name,
                                Quantity = i.Quantity,
                                UnitPrice = i.UnitPrice,
                                TotalPrice = i.Quantity * i.UnitPrice,
                                Notes = i.Notes,
                                Unit = i.Item.Unit != null ? i.Item.Unit.Name : null
                            }).ToList()
                        }
                        : null
            };

            return ApiResponse<PurchaseRequestResponse>.Success(AppErrors.Success, response);

        }

        public async Task<ApiResponse<string>> UpdatePurchaseRequestAsync(int id, PurchaseRequestRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>()
                    .GetByIdAsync(id, cancellationToken);

                if (purchaseRequest is null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var storeExists = await _unitOfWork.Repository<Store>()
                    .AnyAsync(s => s.Id == request.StoreId, cancellationToken);

                if (!storeExists)
                    return ApiResponse<string>.Failure(new ErrorModel("Store not Found", AppStatusCode.NotFound));


                purchaseRequest.StoreId = request.StoreId;
                purchaseRequest.RequestDate = request.RequestDate;
                purchaseRequest.Purpose = request.Purpose;
                purchaseRequest.Notes = request.Notes;
                purchaseRequest.DueDate = request.DueDate;

                // Handle Items updates

                var existingItems = await _unitOfWork.Repository<PurchaseRequestItem>()
                    .Query(i => i.PurchaseRequestId == id, asNoTracking: false)
                    .ToListAsync(cancellationToken);

                var requestItemIds = request.Items.Select(ri => ri.ItemId).ToHashSet();

                var itemsToRemove = existingItems.Where(ei => !requestItemIds.Contains(ei.ItemId)).ToList();

                if (itemsToRemove.Count != 0)
                    _unitOfWork.Repository<PurchaseRequestItem>().RemoveRange(itemsToRemove);


                foreach (var existing in existingItems.Where(ei => requestItemIds.Contains(ei.ItemId)))
                {
                    var reqItem = request.Items.First(ri => ri.ItemId == existing.ItemId);
                    existing.Quantity = reqItem.Quantity;
                    existing.Notes = reqItem.Notes;
                }

                var existingItemIds = existingItems.Select(ei => ei.ItemId).ToHashSet();

                var newItems = request.Items
                    .Where(ri => !existingItemIds.Contains(ri.ItemId))
                    .Select(ri => new PurchaseRequestItem
                    {
                        ItemId = ri.ItemId,
                        Quantity = ri.Quantity,
                        Notes = ri.Notes,
                        PurchaseRequestId = id
                    })
                    .ToList();

                if (newItems.Count != 0)
                    await _unitOfWork.Repository<PurchaseRequestItem>().AddRangeAsync(newItems, cancellationToken);

                _unitOfWork.Repository<PurchaseRequest>().Update(purchaseRequest);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // Send notification after successful update
                await SendPurchaseRequestNotification(purchaseRequest, "updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating PurchaseRequest with Id {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }

        }

        public async Task<ApiResponse<IReadOnlyList<PurchaseRequestResponse>>> GetAllApprovedAsync(CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<PurchaseRequest>().Query(x => x.Status == PurchaseStatus.Approved && !x.IsDeleted)
                    .Include(x => x.Store);

            var list = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new PurchaseRequestResponse
                {
                    Id = x.Id,
                    RequestNumber = x.RequestNumber,
                    RequestDate = x.RequestDate,
                    DueDate = x.DueDate,
                    Purpose = x.Purpose,
                    StoreName = x.Store.Name,
                    Status = x.Status.ToString(),
                    Notes = x.Notes,
                    Items = new()
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<IReadOnlyList<PurchaseRequestResponse>>.Success(AppErrors.Success, list);
        }
        public async Task<ApiResponse<string>> ApprovePurchaseRequestAsync(int id, CancellationToken cancellationToken = default)
        {
            var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

            if (purchaseRequest == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            purchaseRequest.Status = PurchaseStatus.Approved;

            _unitOfWork.Repository<PurchaseRequest>().Update(purchaseRequest);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // Send notification after successful approval
            await SendPurchaseRequestNotification(purchaseRequest, "approved", cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess, purchaseRequest.Id.ToString());
        }

        private async Task<string> GenerateRequestNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<PurchaseRequest>()
                .CountAsync(x => x.RequestDate.HasValue && x.RequestDate.Value.Year == year, cancellationToken);
            return $"PR-{year}-{(count + 1):D5}";
        }

        // ----------- 
        // Notifications
        // -----------
        private async Task SendPurchaseRequestNotification(PurchaseRequest request, string action, CancellationToken cancellationToken)
        {
            try
            {
                var notificationType = action switch
                {
                    "created" => "PurchaseRequest.Created",
                    "updated" => "PurchaseRequest.Updated",
                    "approved" => "PurchaseRequest.Approved",
                    "rejected" => "PurchaseRequest.Rejected",
                    _ => "PurchaseRequest.General"
                };

                // ⬇️ التعديل: جعل الرسالة واضحة ومفصلة
                var dateStr = request.RequestDate?.ToString("yyyy-MM-dd");
                var message = action switch
                {
                    "created" => $" تم إنشاء طلب شراء جديد\n• الرقم: {request.RequestNumber}\n• التاريخ: {dateStr}\n• الحالة: {request.Status}",
                    "updated" => $" تم تعديل طلب الشراء\n• الرقم: {request.RequestNumber}\n• التاريخ: {dateStr}\n• الحالة: {request.Status}",
                    "approved" => $" تم اعتماد طلب الشراء\n• الرقم: {request.RequestNumber}\n• التاريخ: {dateStr}",
                    "rejected" => $" تم رفض طلب الشراء\n• الرقم: {request.RequestNumber}\n• التاريخ: {dateStr}",
                    _ => $" إجراء على طلب الشراء\n• الرقم: {request.RequestNumber}\n• الإجراء: {action}\n• التاريخ: {dateStr}"
                };

                // ⬇️ التعديل: جلب كل المستخدمين بدل system admins فقط
                IList<ApplicationUser>? allUsers = null;

                try
                {
                    allUsers = await _userManager.Users
                        .Where(u => u.IsActive)
                        .ToListAsync(cancellationToken);

                    _logger.LogInformation("Found {UserCount} active users to send purchase request notifications", allUsers?.Count ?? 0);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load all users for purchase request notification");
                    return;
                }

                if (allUsers == null || !allUsers.Any())
                {
                    _logger.LogWarning("No active users found to send purchase request notifications");
                    return;
                }

                var url = $"/purchases/purchase-request";

                _logger.LogInformation("Sending purchase request notification to {UserCount} users", allUsers.Count);

                var sendTasks = allUsers.Select(async user =>
                {
                    try
                    {
                        await _notificationService.CreateNotificationAsync(
                            user.Id,
                            message,
                            notificationType,
                            url,
                            cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "فشل إرسال إشعار طلب الشراء للمستخدم {UserId}", user.Id);
                    }
                });

                await Task.WhenAll(sendTasks);

                _logger.LogInformation("Successfully sent purchase request notifications to {UserCount} users", allUsers.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إرسال إشعار طلب الشراء رقم {RequestNumber}", request.RequestNumber);
            }
        }
    }
}
