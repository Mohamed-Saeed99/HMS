using mogaHMS.Domain.Contracts.Radiology;
using mogaHMS.Domain.Extensions;
using mogaHMS.Domain.Interfaces.Radiology;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.RaiologyModule
{
    public class RadiologyOrderService : IRadiologyOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RadiologyOrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(
            CreateRadiologyOrderRequest request,
            CancellationToken cancellationToken)
        {
            var order = new RadiologyOrder
            {
                EncounterId = request.EncounterId
            };

            await _unitOfWork.Repository<RadiologyOrder>()
                .AddAsync(order, cancellationToken);

            foreach (var testId in request.RadiologyTestIds)
            {
                var item = new RadiologyOrderItem
                {
                    RadiologyOrderId = order.Id,
                    RadiologyTestId = testId
                };

                await _unitOfWork.Repository<RadiologyOrderItem>()
                    .AddAsync(item, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess);
        }

        public async Task<ApiResponse<RadiologyOrderResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var spec = new RadiologyOrderSpecification(id, true);

            var order = await _unitOfWork.Repository<RadiologyOrder>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (order == null)
                return ApiResponse<RadiologyOrderResponse>.Failure(AppErrors.NotFound);

            return ApiResponse<RadiologyOrderResponse>
                .Success(AppErrors.Success, MapToResponse(order));
        }

        public async Task<ApiResponse<IReadOnlyList<RadiologyOrderResponse>>> GetByEncounterAsync(
            int encounterId,
            CancellationToken cancellationToken)
        {
            var spec = new RadiologyOrderSpecification(encounterId);

            var orders = await _unitOfWork.Repository<RadiologyOrder>()
                .ListAsync(spec, cancellationToken);

            return ApiResponse<IReadOnlyList<RadiologyOrderResponse>>
                .Success(AppErrors.Success, orders.Select(MapToResponse).ToList());
        }

        public async Task<ApiResponse<string>> UpdateStatusAsync(
            int id,
            UpdateRadiologyOrderStatusRequest request,
            CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Repository<RadiologyOrder>()
                .GetByIdAsync(id, cancellationToken);

            if (order == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            order.Status = request.Status;

            _unitOfWork.Repository<RadiologyOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }

        private static RadiologyOrderResponse MapToResponse(RadiologyOrder o)
        {
            return new RadiologyOrderResponse
            {
                Id = o.Id,
                EncounterId = o.EncounterId,
                Status = o.Status.GetArabicValue(),
                CreatedOn = o.CreatedOn,
                Items = o.Items.Select(i => new RadiologyOrderItemResponse
                {
                    RadiologyTestId = i.RadiologyTestId,
                    RadiologyTestName = i.RadiologyTest.Name
                }).ToList()
            };
        }
    }

}
