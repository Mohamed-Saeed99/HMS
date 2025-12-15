using mogaHMS.Domain.Contracts.Labs;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Labs;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.LabModule
{
    public class LabOrderService : ILabOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LabOrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(CreateLabOrderRequest request,CancellationToken cancellationToken = default)
        {
            var encounter = await _unitOfWork.Repository<Encounter>().GetByIdAsync(request.EncounterId, cancellationToken);

            if (encounter == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            if (request.LabTestIds == null || !request.LabTestIds.Any())
                return ApiResponse<string>.Failure(AppErrors.InvalidInput);

            var labOrder = new LabOrder
            {
                EncounterId = request.EncounterId,
                Status = LabOrderStatus.Requested
            };

            await _unitOfWork.Repository<LabOrder>().AddAsync(labOrder, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            var items = request.LabTestIds.Select(testId => new LabOrderItem
            {
                LabOrderId = labOrder.Id,
                LabTestId = testId
            }).ToList();

            await _unitOfWork.Repository<LabOrderItem>().AddRangeAsync(items, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess);
        }

        public async Task<ApiResponse<LabOrderResponse>> GetByIdAsync( int id,CancellationToken cancellationToken = default)
        {
            var spec = new LabOrderSpecification(id);
            var order = await _unitOfWork.Repository<LabOrder>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (order == null)
                return ApiResponse<LabOrderResponse>.Failure(AppErrors.NotFound);

            return ApiResponse<LabOrderResponse>.Success(AppErrors.Success, MapToResponse(order));
        }

        public async Task<ApiResponse<IReadOnlyList<LabOrderResponse>>> GetByEncounterAsync(int encounterId,CancellationToken cancellationToken = default)
        {
            var spec = new LabOrderSpecification(encounterId, true);
            var orders = await _unitOfWork.Repository<LabOrder>().ListAsync(spec, cancellationToken);

            return ApiResponse<IReadOnlyList<LabOrderResponse>>.Success(AppErrors.Success, orders.Select(MapToResponse).ToList());
        }

        public async Task<ApiResponse<string>> UpdateStatusAsync( int labOrderId,UpdateLabOrderStatusRequest request,CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Repository<LabOrder>().GetByIdAsync(labOrderId, cancellationToken);

            if (order == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            order.Status = request.Status;

            _unitOfWork.Repository<LabOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.StatusChangedSuccess);
        }

        private static LabOrderResponse MapToResponse(LabOrder o)
            => new()
            {
                Id = o.Id,
                EncounterId = o.EncounterId,
                Status = o.Status.GetArabicValue(),
                CreatedOn = o.CreatedOn,
                Items = o.Items.Select(i => new LabOrderItemResponse
                {
                    LabTestId = i.LabTestId,
                    LabTestName = i.LabTest?.Name ?? string.Empty
                }).ToList()
            };
    }

}
