using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MimeKit;
using mogaHMS.Domain.Contracts.Inventory.DisbursementRequest;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Interfaces.Notifications;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class DisbursementRequestService(IUnitOfWork unitOfWork,
        ILogger<DisbursementRequestService> logger,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager) : IDisbursementRequestService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<DisbursementRequestService> _logger = logger;
        private readonly INotificationService _notificationService = notificationService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ApiResponse<DisbursementToReturnResponse>> CreateAsync(DisbursementRequestRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (request.Items == null || request.Items.Count == 0)
                    return ApiResponse<DisbursementToReturnResponse>.Failure(
                        new ErrorModel("At least one item is required.", AppStatusCode.Failed),
                        new DisbursementToReturnResponse());

                if (request.Items.Any(i => i.Quantity <= 0))
                    return ApiResponse<DisbursementToReturnResponse>.Failure(
                        new ErrorModel("Item quantity must be greater than zero.", AppStatusCode.Failed),
                        new DisbursementToReturnResponse());

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var (targetId, targetName) = await ResolveTargetAsync(request.Type, request.TargetId, cancellationToken);

                var disbursementRequest = new DisbursementRequest
                {
                    Number = await GenerateDisbursementNumber(cancellationToken),
                    Date = request.Date,
                    Notes = request.Notes,
                    Type = request.Type,
                    TargetId = targetId,

                    Items = request.Items.Select(item => new DisbursementRequestItem
                    {
                        ItemId = item.ItemId,
                        Quantity = item.Quantity
                    }).ToList()
                };

                await _unitOfWork.Repository<DisbursementRequest>().AddAsync(disbursementRequest, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await SendDisbursementRequestEmail(disbursementRequest, "created", cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var items = await _unitOfWork.Repository<DisbursementRequest>()
                    .Query(x => x.Id == disbursementRequest.Id)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(cancellationToken);

                var response = new DisbursementToReturnResponse
                {
                    Id = disbursementRequest.Id,
                    Number = disbursementRequest.Number,
                    TargetId = targetId,
                    TargetName = targetName,
                    ItemsNames = items?.Items.Select(i => i.Item?.Name ?? "").ToList() ?? [],
                };

                // send notification
                await SendDisbursementRequestNotification(disbursementRequest, "created", cancellationToken);




                return ApiResponse<DisbursementToReturnResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error while creating DisbursementRequest");
                return ApiResponse<DisbursementToReturnResponse>.Failure(AppErrors.TransactionFailed, new DisbursementToReturnResponse());
            }
        }

        private async Task SendDisbursementRequestEmail(DisbursementRequest request, string action, CancellationToken cancellationToken)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("mogasoftpage@gmail.com"));
            email.To.Add(MailboxAddress.Parse("magd@mogasoft.net"));
            email.Subject = $" طلب صرف {request.Number} {action}";


            var approveUrl = $"https://mogasoft-erp.runasp.net/api/DisbursementRequest/{request.Id}/approve";
            var rejectUrl = $"https://mogasoft-erp.runasp.net/api/DisbursementRequest/{request.Id}/reject";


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
                        /* باقي التنسيقات زي السابق */
                    </style>
                    </head>
                    <body>
                    <div class='container'>
                        <h3 style='color:#2c3e50; margin-top:0;'>🛒 طلب صرف — {request.Number}</h3>
                        <div class='info'>
                            <p><b>📅 التاريخ:</b> {request.Date:dd MMM yyyy}</p>
                            <p><b>🎯 معرف الهدف:</b> {request.TargetId}</p>
                            <p><b>📝 ملاحظات:</b> {request.Notes}</p>
                        </div>
                        <h4 style='color:#34495e;'>📦 الأصناف المطلوبة</h4>
                        <ul class='items'>
                            {string.Join("", request.Items.Select(i => $@"
                                <li>
                                    <span>معرف الصنف:</span> {i.ItemId}<br/>
                                    <span>الكمية:</span> {i.Quantity}<br/>
                                    <span>معرف الطلب:</span> {i.DisbursementRequestId}
                                </li>
                            "))} 
                        </ul>
                    <div class='btns'>
                        <a href='{approveUrl}' style='display:inline-block; padding:10px 20px; background-color:#28a745; color:white; text-decoration:none; border-radius:5px;'>✔ موافقة</a>
                        <a href='{rejectUrl}' style='display:inline-block; padding:10px 20px; background-color:#dc3545; color:white; text-decoration:none; border-radius:5px;'>✖ رفض</a>
                    </div>

                        <div class='footer'>
                            <p>تم الإرسال عبر نظام الصرف باستخدام MailKit &amp; MimeKit</p>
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
                var disbursementRequest = await _unitOfWork.Repository<DisbursementRequest>()
                    .Query(x => x.Id == requestId)
                    .AsTracking()
                    .FirstOrDefaultAsync();

                if (disbursementRequest == null)
                    return ApiResponse<string>.Failure(new ErrorModel("Disbursement request not found", AppStatusCode.NotFound));

                disbursementRequest.Status = status;

                await _unitOfWork.CompleteAsync();

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, disbursementRequest.Number);
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Failure(new ErrorModel(ex.Message, AppStatusCode.Failed));
            }
        }





        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var disbursementRequest = await _unitOfWork.Repository<DisbursementRequest>()
                    .GetByIdAsync(id, cancellationToken);

                if (disbursementRequest == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var hasMaterialIssue = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .AnyAsync(x => x.DisbursementRequestId == id && !x.IsDeleted, cancellationToken);

                if (hasMaterialIssue)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف طلب الصرف مرتبط بإذن صرف .", AppStatusCode.Failed));
                }

                disbursementRequest.IsDeleted = !disbursementRequest.IsDeleted;
                _unitOfWork.Repository<DisbursementRequest>().Update(disbursementRequest);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting DisbursementRequest with Id {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<DisbursementRequestResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DisbursementRequestSpecification(request);

                var query = _unitOfWork.Repository<DisbursementRequest>().Query(spec);

                var countSpec = new DisbursementRequestSpecification(request);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<DisbursementRequest>().CountBySpecAsync(countSpec, cancellationToken);

                // Get paged data
                var data = await query.ToListAsync(cancellationToken);


                // Resolve target names in batch to avoid N+1 queries
                var storeTargetIds = data
                    .Where(d => d.Type == DisbursementRequestType.StoreTransfer && d.TargetId.HasValue)
                    .Select(d => d.TargetId!.Value)
                    .Distinct()
                    .ToList();

                var deptTargetIds = data
                    .Where(d => d.Type == DisbursementRequestType.DepartmentTransfer && d.TargetId.HasValue)
                    .Select(d => d.TargetId!.Value)
                    .Distinct()
                    .ToList();

                var storeNames = new Dictionary<int, string>();

                if (storeTargetIds.Count > 0)
                {
                    var stores = await _unitOfWork.Repository<Store>()
                        .Query(s => storeTargetIds.Contains(s.Id))
                        .Select(s => new { s.Id, s.Name })
                        .ToListAsync(cancellationToken);

                    storeNames = stores.ToDictionary(s => s.Id, s => s.Name);
                }



                // Map entities to response DTOs
                var responseData = data.Select(d =>
                {
                    string? resolvedTargetName = null;
                    if (d.TargetId.HasValue)
                    {
                        if (d.Type == DisbursementRequestType.StoreTransfer)
                        {
                            storeNames.TryGetValue(d.TargetId.Value, out resolvedTargetName);
                        }
 
                    }

                    return new DisbursementRequestResponse
                    {
                        Id = d.Id,
                        Number = d.Number,
                        Date = d.Date,
                        Notes = d.Notes,
                        Status = d.Status.ToString(),
                        TargetId = d.TargetId,
                        TargetName = resolvedTargetName,
                        Type = d.Type.ToString(),
                        IsDeleted = d.IsDeleted,
                        CreatedById = d.CreatedById,
                        CreatedBy = d.CreatedBy,
                        CreatedOn = d.CreatedOn,
                        UpdatedById = d.UpdatedById,
                        UpdatedBy = d.UpdatedBy,
                        UpdatedOn = d.UpdatedOn,

                        Items = d.Items?.Select(i => new DisbursementItemResponse
                        {
                            ItemId = i.ItemId,
                            Quantity = i.Quantity,
                            ItemName = i.Item?.Name ?? string.Empty,
                            Price = i.Item?.Price ?? 0m,
                            PriceAfterTax = i.Item?.PriceAfterTax ?? 0m,
                            Unit = i.Item?.Unit?.Name
                        }).ToList() ?? new List<DisbursementItemResponse>(),
                    };
                }).ToList();

                var pagedResponse = new PagedResponse<DisbursementRequestResponse>(
                    responseData,
                    totalCount,
                    request.PageNumber,
                    request.PageSize
                );

                return ApiResponse<PagedResponse<DisbursementRequestResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting all DisbursementRequests");
                return ApiResponse<PagedResponse<DisbursementRequestResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<DisbursementRequestResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DisbursementRequestSpecification(id);

                var disbursementRequest = await _unitOfWork.Repository<DisbursementRequest>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (disbursementRequest == null)
                    return ApiResponse<DisbursementRequestResponse>.Failure(AppErrors.NotFound, null);

                // get target name and id 

                var (targetId, targetName) = await ResolveTargetAsync(disbursementRequest.Type, disbursementRequest.TargetId, cancellationToken);

                var response = new DisbursementRequestResponse
                {
                    Id = disbursementRequest.Id,
                    Number = disbursementRequest.Number,
                    Date = disbursementRequest.Date,
                    Notes = disbursementRequest.Notes,
                    Status = disbursementRequest.Status.ToString(),
                    Type = disbursementRequest.Type.ToString(),
                    TargetName = targetName,
                    TargetId = targetId,
                    CreatedById = disbursementRequest.CreatedById,
                    CreatedBy = disbursementRequest.CreatedBy,
                    CreatedOn = disbursementRequest.CreatedOn,
                    UpdatedById = disbursementRequest.UpdatedById,
                    UpdatedBy = disbursementRequest.UpdatedBy,
                    UpdatedOn = disbursementRequest.UpdatedOn,
                    Items = disbursementRequest.Items?.Select(i => new DisbursementItemResponse
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        ItemName = i.Item?.Name,
                        Price = i.Item.Price,
                        PriceAfterTax = i.Item.PriceAfterTax,
                        Unit = i.Item.Unit.Name,
                    }).ToList() ?? [],

                };

                return ApiResponse<DisbursementRequestResponse>.Success(AppErrors.Success, response);

            }
            catch (Exception)
            {
                return ApiResponse<DisbursementRequestResponse>.Failure(AppErrors.TransactionFailed, new DisbursementRequestResponse());
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, DisbursementRequestRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var disbursementRequest = await _unitOfWork.Repository<DisbursementRequest>().Query(x => x.Id == id)
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(cancellationToken);


                if (disbursementRequest == null || disbursementRequest.IsDeleted)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (request.Items == null || request.Items.Count == 0)
                    return ApiResponse<string>.Failure(new ErrorModel("At least one item is required.", AppStatusCode.Failed));

                if (request.Items.Any(i => i.Quantity <= 0))
                    return ApiResponse<string>.Failure(new ErrorModel("Item quantity must be greater than zero.", AppStatusCode.Failed));

                var (targetId, targetName) = await ResolveTargetAsync(request.Type, request.TargetId, cancellationToken);

                // Update fields
                disbursementRequest.Date = request.Date;
                disbursementRequest.Notes = request.Notes;
                disbursementRequest.TargetId = targetId;


                if (disbursementRequest.Items != null && disbursementRequest.Items.Count > 0)
                {
                    _unitOfWork.Repository<DisbursementRequestItem>().RemoveRange(disbursementRequest.Items);
                }

                disbursementRequest.Items.Clear();

                foreach (var item in request.Items)
                {
                    disbursementRequest.Items.Add(new DisbursementRequestItem
                    {
                        ItemId = item.ItemId,
                        Quantity = item.Quantity,
                        DisbursementRequestId = disbursementRequest.Id
                    });
                }

                _unitOfWork.Repository<DisbursementRequest>().Update(disbursementRequest);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notification
                await SendDisbursementRequestNotification(disbursementRequest, "updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating DisbursementRequest with Id {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> ApproveDisbursementRequestAsync(int id, CancellationToken cancellationToken = default)
        {
            var disbursementRequest = await _unitOfWork.Repository<DisbursementRequest>()
                .GetByIdAsync(id, cancellationToken);

            if (disbursementRequest == null)
            {
                return ApiResponse<string>.Failure(AppErrors.NotFound);
            }

            disbursementRequest.Status = PurchaseStatus.Approved;
            _unitOfWork.Repository<DisbursementRequest>().Update(disbursementRequest);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // send notification
            await SendDisbursementRequestNotification(disbursementRequest, "approved", cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }


        public async Task<ApiResponse<PagedResponse<DisbursementRequestResponse>>> GetAllApprovedAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new DisbursementRequestSpecification(request, PurchaseStatus.Approved);

                var query = _unitOfWork.Repository<DisbursementRequest>().Query(spec);

                var countSpec = new DisbursementRequestSpecification(request, PurchaseStatus.Approved);

                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<DisbursementRequest>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                // Get paged data
                var data = await query.ToListAsync(cancellationToken);

                // Resolve target names in batch to avoid N+1 queries
                var storeTargetIds = data
                    .Where(d => d.Type == DisbursementRequestType.StoreTransfer && d.TargetId.HasValue)
                    .Select(d => d.TargetId!.Value)
                    .Distinct()
                    .ToList();

                var deptTargetIds = data
                    .Where(d => d.Type == DisbursementRequestType.DepartmentTransfer && d.TargetId.HasValue)
                    .Select(d => d.TargetId!.Value)
                    .Distinct()
                    .ToList();

                var storeNames = new Dictionary<int, string>();

                if (storeTargetIds.Count > 0)
                {
                    var stores = await _unitOfWork.Repository<Store>()
                        .Query(s => storeTargetIds.Contains(s.Id))
                        .Select(s => new { s.Id, s.Name })
                        .ToListAsync(cancellationToken);

                    storeNames = stores.ToDictionary(s => s.Id, s => s.Name);
                }



                // Map entities to response DTOs
                var responseData = data.Select(d =>
                {
                    string? resolvedTargetName = null;
                    if (d.TargetId.HasValue)
                    {
                        if (d.Type == DisbursementRequestType.StoreTransfer)
                        {
                            storeNames.TryGetValue(d.TargetId.Value, out resolvedTargetName);
                        }
                    }

                    return new DisbursementRequestResponse
                    {
                        Id = d.Id,
                        Number = d.Number,
                        Date = d.Date,
                        Notes = d.Notes,
                        Status = d.Status.ToString(),
                        TargetId = d.TargetId,
                        TargetName = resolvedTargetName,
                        Type = d.Type.ToString(),

                        CreatedById = d.CreatedById,
                        CreatedBy = d.CreatedBy,
                        CreatedOn = d.CreatedOn,
                        UpdatedById = d.UpdatedById,
                        UpdatedBy = d.UpdatedBy,
                        UpdatedOn = d.UpdatedOn,

                        Items = d.Items?.Select(i => new DisbursementItemResponse
                        {
                            ItemId = i.ItemId,
                            Quantity = i.Quantity,
                            ItemName = i.Item?.Name ?? string.Empty,
                            Price = i.Item?.Price ?? 0m,
                            PriceAfterTax = i.Item?.PriceAfterTax ?? 0m,
                            Unit = i.Item?.Unit?.Name
                        }).ToList() ?? new List<DisbursementItemResponse>(),
                    };
                }).ToList();

                var pagedResponse = new PagedResponse<DisbursementRequestResponse>(
                    responseData,
                    totalCount,
                    request.PageNumber,
                    request.PageSize
                );


                return ApiResponse<PagedResponse<DisbursementRequestResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting all approved DisbursementRequests");
                return ApiResponse<PagedResponse<DisbursementRequestResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task<string> GenerateDisbursementNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<DisbursementRequest>()
                .CountAsync(x => x.CreatedOn.Year == year, cancellationToken);
            return $"DR-{year}-{(count + 1):D5}";
        }

        // HELPERS

        private async Task<(int? TargetId, string TargetName)> ResolveTargetAsync(DisbursementRequestType type, int? targetId, CancellationToken cancellationToken)
        {
            switch (type)
            {

                case DisbursementRequestType.StoreTransfer:
                    var store = await _unitOfWork.Repository<Store>().GetByIdAsync(targetId ?? 0, cancellationToken);
                    return store is not null ? (store.Id, store.Name) : (null, string.Empty);

                case DisbursementRequestType.DoctorTransfer:
                    var doctor = await _unitOfWork.Repository<Doctor>()
                        .GetByIdAsync(targetId ?? 0, cancellationToken);
                    return doctor is not null ? (doctor.Id, doctor.FullName) : (null, string.Empty);

                case DisbursementRequestType.DepartmentTransfer:
                    var department = await _unitOfWork.Repository<Department>()
                        .GetByIdAsync(targetId ?? 0, cancellationToken);
                    return department is not null ? (department.Id, department.Name) : (null, string.Empty);
                default:
                    return (null, "N/A");
            }
        }


        // ----------- 
        // Notifications
        // -----------
        private async Task SendDisbursementRequestNotification(DisbursementRequest request, string action, CancellationToken cancellationToken)
        {
            try
            {
                var notificationType = action switch
                {
                    "created" => "DisbursementRequest.Created",
                    "updated" => "DisbursementRequest.Updated",
                    "approved" => "DisbursementRequest.Approved",
                    _ => "DisbursementRequest.General"
                };

                var dateStr = request.Date?.ToString("yyyy-MM-dd");
                var message = action switch
                {
                    "created" => $"تم إنشاء طلب صرف جديد رقم {request.Number} بتاريخ {dateStr}",
                    "updated" => $"تم تعديل طلب الصرف رقم {request.Number} بتاريخ {dateStr}",
                    "approved" => $"تم اعتماد طلب الصرف رقم {request.Number} بتاريخ {dateStr}",
                    _ => $"تم تنفيذ إجراء '{action}' على طلب الصرف رقم {request.Number} بتاريخ {dateStr}"
                };

                IList<ApplicationUser>? allUsers = null;

                try
                {
                    allUsers = await _userManager.Users
                        .Where(u => u.IsActive)
                        .ToListAsync(cancellationToken);

                    _logger.LogInformation("Found {UserCount} active users to send disbursement request notifications", allUsers?.Count ?? 0);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load all users for disbursement request notification");
                    return;
                }

                if (allUsers == null || !allUsers.Any())
                {
                    _logger.LogWarning("No active users found to send disbursement request notifications");
                    return;
                }

                var url = $"/inventory/exchange-request";

                _logger.LogInformation("Sending disbursement request notification to {UserCount} users", allUsers.Count);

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
                        _logger.LogWarning(ex, "فشل إرسال إشعار طلب الصرف للمستخدم {UserId}", user.Id);
                    }
                });

                await Task.WhenAll(sendTasks);

                _logger.LogInformation("Successfully sent disbursement request notifications to {UserCount} users", allUsers.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إرسال إشعار طلب الصرف رقم {RequestNumber}", request.Number);
            }
        }
    }
}
