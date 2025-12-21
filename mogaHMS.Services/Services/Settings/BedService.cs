using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.Settings
{
    public class BedService : IBedService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BedService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(
            BedRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var roomExists = await _unitOfWork.Repository<Room>()
                    .AnyAsync(r => r.Id == request.RoomId && !r.IsDeleted, cancellationToken);

                if (!roomExists)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var exists = await _unitOfWork.Repository<Bed>()
                    .AnyAsync(b =>
                        b.RoomId == request.RoomId &&
                        b.Number == request.Number &&
                        !b.IsDeleted,
                        cancellationToken);

                if (exists)
                    return ApiResponse<string>.Failure(AppErrors.AlreadyExists);

                var bed = new Bed
                {
                    Number = request.Number,
                    Status = request.Status,
                    RoomId = request.RoomId
                };

                await _unitOfWork.Repository<Bed>().AddAsync(bed, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<BedResponse>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new BedSpecification(id);
                var bed = await _unitOfWork.Repository<Bed>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (bed == null)
                    return ApiResponse<BedResponse>.Failure(AppErrors.NotFound);

                return ApiResponse<BedResponse>.Success(
                    AppErrors.Success,
                    new BedResponse
                    {
                        Id = bed.Id,
                        Number = bed.Number,
                        Status = bed.Status,
                        RoomId = bed.RoomId,
                        RoomNumber =bed.Room.Number
                    });
            }
            catch
            {
                return ApiResponse<BedResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<BedResponse>>> GetByRoomAsync(
            int roomId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new BedSpecification(roomId, true);
                var beds = await _unitOfWork.Repository<Bed>()
                    .ListAsync(spec, cancellationToken);

                var result = beds.Select(b => new BedResponse
                {
                    Id = b.Id,
                    Number = b.Number,
                    Status = b.Status,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.Number

                }).ToList();

                return ApiResponse<IReadOnlyList<BedResponse>>
                    .Success(AppErrors.Success, result);
            }
            catch
            {
                return ApiResponse<IReadOnlyList<BedResponse>>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<BedResponse>>> GetAllAsync(
            SearchRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new BedSpecification(request);
                var beds = await _unitOfWork.Repository<Bed>()
                    .ListAsync(spec, cancellationToken);

                var countSpec = new BedSpecification(request);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<Bed>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                var result = beds.Select(b => new BedResponse
                {
                    Id = b.Id,
                    Number = b.Number,
                    Status = b.Status,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.Number

                }).ToList();

                return ApiResponse<PagedResponse<BedResponse>>.Success(
                    AppErrors.Success,
                    new PagedResponse<BedResponse>(
                        result,
                        totalCount,
                        request.PageNumber,
                        request.PageSize));
            }
            catch
            {
                return ApiResponse<PagedResponse<BedResponse>>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(
            int id,
            BedRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var bed = await _unitOfWork.Repository<Bed>()
                    .GetByIdAsync(id, cancellationToken);

                if (bed == null || bed.IsDeleted)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                bed.Number = request.Number;
                bed.Status = request.Status;

                _unitOfWork.Repository<Bed>().Update(bed);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var bed = await _unitOfWork.Repository<Bed>()
                    .GetByIdAsync(id, cancellationToken);

                if (bed == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (bed.Status == BedStatus.NotAvailable)
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

                bed.IsDeleted = true;

                _unitOfWork.Repository<Bed>().Update(bed);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
