using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.Settings
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(RoomRequest request,CancellationToken cancellationToken = default)
        {
            try
            {
                var wardExists = await _unitOfWork.Repository<Ward>()
                    .AnyAsync(w => w.Id == request.WardId && !w.IsDeleted, cancellationToken);

                if (!wardExists)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var room = new Room
                {
                    Number = request.Number,
                    Type = request.Type,
                    Status = request.Status,
                    DailyPrice = request.DailyPrice,
                    WardId = request.WardId
                };

                await _unitOfWork.Repository<Room>().AddAsync(room, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<RoomResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new RoomSpecification(id);
                var room = await _unitOfWork.Repository<Room>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (room == null)
                    return ApiResponse<RoomResponse>.Failure(AppErrors.NotFound);

                return ApiResponse<RoomResponse>.Success(
                    AppErrors.Success,
                    new RoomResponse
                    {
                        Id = room.Id,
                        Number = room.Number,
                        Type = room.Type,
                        Status = room.Status,
                        DailyPrice = room.DailyPrice,
                        WardId = room.WardId,
                        WardName = room.Ward.Name,
                        Beds = room.Beds.Select(b => new BedResponse
                        {
                            Id = b.Id,
                            Number = b.Number,
                            Status = b.Status
                        }).ToList()
                    });
            }
            catch
            {
                return ApiResponse<RoomResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<RoomResponse>>> GetAllAsync( SearchRequest request,CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new RoomSpecification(request);
                var rooms = await _unitOfWork.Repository<Room>().ListAsync(spec, cancellationToken);

                var countSpec = new RoomSpecification(request);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<Room>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                var result = rooms.Select(r => new RoomResponse
                {
                    Id = r.Id,
                    Number = r.Number,
                    Type = r.Type,
                    Status = r.Status,
                    DailyPrice = r.DailyPrice,
                    WardId = r.WardId,
                    WardName = r.Ward.Name
                }).ToList();

                return ApiResponse<PagedResponse<RoomResponse>>.Success(
                    AppErrors.Success,
                    new PagedResponse<RoomResponse>(
                        result, totalCount, request.PageNumber, request.PageSize));
            }
            catch
            {
                return ApiResponse<PagedResponse<RoomResponse>>
                    .Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id,RoomRequest request,CancellationToken cancellationToken = default)
        {
            try
            {
                var room = await _unitOfWork.Repository<Room>()
                    .GetByIdAsync(id, cancellationToken);

                if (room == null || room.IsDeleted)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                room.Number = request.Number;
                room.Type = request.Type;
                room.Status = request.Status;
                room.DailyPrice = request.DailyPrice;
                room.WardId = request.WardId;
                _unitOfWork.Repository<Room>().Update(room);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var room = await _unitOfWork.Repository<Room>()
                    .GetByIdAsync(id, cancellationToken);

                if (room == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (room.Beds.Any())
                    return ApiResponse<string>.Failure(AppErrors.TransactionFailed);

                room.IsDeleted = true;
                _unitOfWork.Repository<Room>().Update(room);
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
