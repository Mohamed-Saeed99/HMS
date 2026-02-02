using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.HR.Punishment;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.HR_Module
{
    public class PunishmentService(
        IUnitOfWork unitOfWork,
        ILogger<PunishmentService> logger
    ) : IPunishmentService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<PunishmentService> _logger = logger;

        public async Task<ApiResponse<string>> CreateAsync(PunishmentRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                if (!Enum.TryParse<PunishmentTypes>(request.PunishmentType, true, out var punishmentType))
                    return ApiResponse<string>.Failure(new ErrorModel(" نوع العقوبة غير صحيح", AppStatusCode.Failed));

                var staffExists = await _unitOfWork.Repository<Staff>().AnyAsync(s => s.Id == request.StaffId, cancellationToken);
                if (!staffExists)
                    return ApiResponse<string>.Failure(new ErrorModel(" الموظف غير موجود", AppStatusCode.NotFound));

                var punishment = new Punishment
                {
                    StaffId = request.StaffId,
                    PunishmentType = punishmentType,
                    DeductionReason = request.DeductionReason?.Trim(),
                    DeductionAmount = request.DeductionAmount,
                    PunishmentDate = request.PunishmentDate,
                    Notes = request.Notes?.Trim(),
                    IsDeleted = false
                };

                await _unitOfWork.Repository<Punishment>().AddAsync(punishment, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(ErrorModel.None, punishment.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error creating punishment");
                return ApiResponse<string>.Failure(new ErrorModel("فشل في إنشاء العقوبة", AppStatusCode.Failed));
            }
        }
        public async Task<ApiResponse<string>> UpdateAsync(int id, PunishmentRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var punishment = await _unitOfWork.Repository<Punishment>().GetByIdAsync(id, cancellationToken);
                if (punishment == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (!Enum.TryParse<PunishmentTypes>(request.PunishmentType, true, out var punishmentType))
                    return ApiResponse<string>.Failure(new ErrorModel("نوع العقوبة غير صحيح", AppStatusCode.Failed));

                punishment.StaffId = request.StaffId;
                punishment.PunishmentType = punishmentType;
                punishment.DeductionReason = request.DeductionReason?.Trim();
                punishment.DeductionAmount = request.DeductionAmount;
                punishment.PunishmentDate = request.PunishmentDate;
                punishment.Notes = request.Notes?.Trim();

                _unitOfWork.Repository<Punishment>().Update(punishment);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(ErrorModel.None, punishment.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error updating punishment {Id}", id);
                return ApiResponse<string>.Failure(new ErrorModel("فشل في تعديل العقوبة", AppStatusCode.Failed));
            }
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var punishment = await _unitOfWork.Repository<Punishment>().GetByIdAsync(id, cancellationToken);

                if (punishment == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                punishment.IsDeleted = !punishment.IsDeleted;


                _unitOfWork.Repository<Punishment>().Update(punishment);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var message = punishment.IsDeleted ? "تم حذف العقوبة بنجاح" : "تم استعادة العقوبة بنجاح";

                return ApiResponse<string>.Success(new ErrorModel(message, AppErrors.DeleteSuccess.Status));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting punishment {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }



        public async Task<ApiResponse<PunishmentResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var punishment = await _unitOfWork.Repository<Punishment>().GetByIdAsync(id, cancellationToken);
                if (punishment == null)
                    return ApiResponse<PunishmentResponse>.Failure(AppErrors.NotFound);

                var response = new PunishmentResponse
                {
                    Id = punishment.Id,
                    StaffId = punishment.StaffId,
                    StaffName = punishment.Staff?.FullName,
                    PunishmentType = punishment.PunishmentType.ToString(),
                    DeductionReason = punishment.DeductionReason,
                    DeductionAmount = punishment.DeductionAmount,
                    PunishmentDate = punishment.PunishmentDate,
                    Notes = punishment.Notes,
                    CreatedBy = punishment.CreatedBy,
                    CreatedOn = punishment.CreatedOn,
                    UpdatedBy = punishment.UpdatedBy,
                    UpdatedOn = punishment.UpdatedOn

                };


                return ApiResponse<PunishmentResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting punishment {Id}", id);
                return ApiResponse<PunishmentResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<PunishmentResponse>>> GetAllAsync(
      SearchRequest request,
      CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new PunishmentSpecification(request);
                var countSpec = new PunishmentSpecification(request);
                countSpec.DisablePagination(); // لإيجاد العدد الكلي بدون pagination

                var punishments = await _unitOfWork.Repository<Punishment>().ListAsync(spec, cancellationToken);
                var totalCount = await _unitOfWork.Repository<Punishment>().CountBySpecAsync(countSpec, cancellationToken);

                var response = punishments.Select(p => new PunishmentResponse
                {
                    Id = p.Id,
                    StaffId = p.StaffId,
                    StaffName = p.Staff?.FullName,
                    PunishmentType = p.PunishmentType.ToString(),
                    DeductionReason = p.DeductionReason,
                    DeductionAmount = p.DeductionAmount,
                    PunishmentDate = p.PunishmentDate,
                    Notes = p.Notes,
                    IsDeleted = p.IsDeleted
                }).ToList();

                var pagedResponse = new PagedResponse<PunishmentResponse>(response, totalCount, request.PageNumber, request.PageSize);

                return ApiResponse<PagedResponse<PunishmentResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all punishments");
                return ApiResponse<PagedResponse<PunishmentResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }


    }
}
