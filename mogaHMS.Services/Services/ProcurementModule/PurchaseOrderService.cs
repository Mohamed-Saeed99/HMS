using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseOrder;
using mogaHMS.Domain.Contracts.ProcurementModule.PurchaseRequest;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.ProcurementModule;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ProcurementModule
{
    public class PurchaseOrderService(IUnitOfWork unitOfWork) : IPurchaseOrderService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ApiResponse<PurchaseOrderResponse>> CreateAsync( PurchaseOrderRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var supplier = await _unitOfWork.Repository<Supplier>()
                    .Query(x => x.Id == request.SupplierId)
                    .Select(x => new { x.Id, x.Name })
                    .FirstOrDefaultAsync(cancellationToken);

                if (supplier == null)
                    return ApiResponse<PurchaseOrderResponse>.Failure(AppErrors.NotFound);

                var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>()
                    .Query(x => x.Id == request.PurchaseRequestId)
                    .Select(x => new { x.Id, x.RequestNumber })
                    .FirstOrDefaultAsync(cancellationToken);

                if (purchaseRequest == null)
                    return ApiResponse<PurchaseOrderResponse>.Failure(AppErrors.NotFound);

                var order = new PurchaseOrder
                {
                    OrderNumber = await GenerateOrderNumber(cancellationToken),
                    OrderDate = request.OrderDate,
                    SupplierId = supplier.Id,
                    PurchaseRequestId = purchaseRequest.Id,
                    ReferenceNumber = request.ReferenceNumber,
                    Description = request.Description,

                    Items = request.Items.Select(i => new PurchaseOrderItem
                    {
                        ItemId = i.ItemId,
                        RequestedQuantity = i.RequestedQuantity,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
                };

                await _unitOfWork.Repository<PurchaseOrder>()
                    .AddAsync(order, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                var response = await _unitOfWork.Repository<PurchaseOrder>()
                    .Query(x => x.Id == order.Id)
                    .Select(x => new PurchaseOrderResponse
                    {
                        Id = x.Id,
                        OrderNumber = x.OrderNumber,
                        ReferenceNumber = x.ReferenceNumber,
                        OrderDate = x.OrderDate,
                        Description = x.Description,
                        Status = x.Status.ToString(),

                        SupplierId = x.SupplierId,
                        SupplierName = x.Supplier.Name,

                        PurchaseRequestId = x.PurchaseRequestId,
                        PurchaseRequestNumber = x.PurchaseRequest.RequestNumber,

                        Items = x.Items.Select(i => new PurchaseOrderItemResponse
                        {
                            ItemId = i.ItemId,
                            ItemName = i.Item.Name,
                            RequestedQuantity = i.RequestedQuantity,
                            Quantity = i.Quantity,
                            UnitPrice = i.UnitPrice,
                            TotalPrice = i.Quantity * i.UnitPrice,
                            HasExpiryDate = i.Item.HasExpiryDate
                        }).ToList()
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                return ApiResponse<PurchaseOrderResponse>
                    .Success(AppErrors.AddSuccess, response);
            }
            catch (Exception)
            {
                return ApiResponse<PurchaseOrderResponse>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id, cancellationToken);
                if (order == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "Purchase order not found!");
                if (order.HasReceiptPermission)
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "لا يمكن حذف أمر توريد مرتبط بإذن استلام");
                order.IsDeleted = !order.IsDeleted;

                _unitOfWork.Repository<PurchaseOrder>().Update(order);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<PurchaseOrderResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new PurchaseOrderSpecification(searchRequest);

                var totalSpec = new PurchaseOrderSpecification(searchRequest, true);

                totalSpec.DisablePagination(); // Disable pagination for count query

                var orders = await _unitOfWork.Repository<PurchaseOrder>()
                    .ListAsync(spec, cancellationToken);

                var orderCount = await _unitOfWork.Repository<PurchaseOrder>()
                    .CountBySpecAsync(totalSpec, cancellationToken);

                var orderResponses = orders.Select(order => new PurchaseOrderResponse
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    OrderDate = order.OrderDate,
                    SupplierId = order.SupplierId,
                    SupplierName = order.Supplier?.Name,
                    Description = order.Description,
                    Status = order.Status.ToString(),
                    PurchaseRequestId = order.PurchaseRequestId,
                    PurchaseRequestNumber = order.PurchaseRequest?.RequestNumber,
                    ReferenceNumber = order.ReferenceNumber,
                    HasReceiptPermission = order.HasReceiptPermission,
                    IsDeleted = order.IsDeleted,
                    Items = order.Items.Select(i => new PurchaseOrderItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name,
                        RequestedQuantity = i.RequestedQuantity,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                    }).ToList()

                }).ToList();

                var pagedResponse = new PagedResponse<PurchaseOrderResponse>(orderResponses, orderCount, searchRequest.PageNumber, searchRequest.PageSize);

                return ApiResponse<PagedResponse<PurchaseOrderResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<PurchaseOrderResponse>>.Failure(AppErrors.TransactionFailed);
            }

        }
        public async Task<ApiResponse<PurchaseOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new PurchaseOrderSpecification(id);

                var order = await _unitOfWork.Repository<PurchaseOrder>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (order == null)
                    return ApiResponse<PurchaseOrderResponse>.Failure(AppErrors.NotFound, new PurchaseOrderResponse());

                var response = new PurchaseOrderResponse
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    OrderDate = order.OrderDate,
                    SupplierId = order.SupplierId,
                    SupplierName = order.Supplier?.Name,
                    Description = order.Description,
                    PurchaseRequestId = order.PurchaseRequestId,
                    PurchaseRequestNumber = order.PurchaseRequest?.RequestNumber,
                    ReferenceNumber = order.ReferenceNumber,
                    Status = order.Status.ToString(),
                    Items = order.Items.Select(i => new PurchaseOrderItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name,
                        RequestedQuantity = i.RequestedQuantity,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        HasExpiryDate = i.Item?.HasExpiryDate ?? false

                    }).ToList(),
                };

                return ApiResponse<PurchaseOrderResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<PurchaseOrderResponse>.Failure(AppErrors.TransactionFailed);
            }

        }
        public async Task<ApiResponse<string>> UpdateAsync(int id, PurchaseOrderRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var existingOrder = await _unitOfWork.Repository<PurchaseOrder>()
                    .GetByIdAsync(id, cancellationToken);

                if (existingOrder == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "Purchase order not found!");

                var supplierExists = await _unitOfWork.Repository<Supplier>()
                    .AnyAsync(x => x.Id == request.SupplierId, cancellationToken);

                if (!supplierExists)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "Supplier not found!");

                var purchaseRequest = await _unitOfWork.Repository<PurchaseRequest>()
                    .GetByIdAsync(request.PurchaseRequestId, cancellationToken);

                if (purchaseRequest == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "Purchase request not found!");

                if (purchaseRequest.Status != PurchaseStatus.Approved)
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Purchase request is not approved.");

                existingOrder.OrderDate = request.OrderDate;
                existingOrder.SupplierId = request.SupplierId;
                existingOrder.Description = request.Description;
                existingOrder.PurchaseRequestId = request.PurchaseRequestId;
                existingOrder.ReferenceNumber = request.ReferenceNumber;

                var orderItemsRepo = _unitOfWork.Repository<PurchaseOrderItem>();
                var oldItems = existingOrder.Items.ToList();
                foreach (var oldItem in oldItems)
                {
                    orderItemsRepo.Remove(oldItem);
                }

                existingOrder.Items = request.Items.Select(i => new PurchaseOrderItem
                {
                    ItemId = i.ItemId,
                    RequestedQuantity = i.RequestedQuantity,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList();


                _unitOfWork.Repository<PurchaseOrder>().Update(existingOrder);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, existingOrder.Id.ToString());
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task<string> GenerateOrderNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<PurchaseOrder>()
                .CountAsync(x => x.OrderDate.HasValue && x.OrderDate.Value.Year == year, cancellationToken);
            return $"PO-{year}-{(count + 1):D5}";
        }
    }
}
