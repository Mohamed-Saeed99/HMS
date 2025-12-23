using mogaHMS.Domain.Contracts.HR.EmployeeAdvance;
using mogaHMS.Domain.Interfaces.HR_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.HR_Module
{
    public class VacationService : IVacationService
    {
        private readonly ISQLHelper _sQLHelper;
        private readonly IUnitOfWork _unitOfWork;
        public VacationService(ISQLHelper sQLHelper, IUnitOfWork unitOfWork)
        {
            _sQLHelper = sQLHelper;
            _unitOfWork = unitOfWork;
        }


        public async Task<ApiResponse<string>> AddNewEmployeeVacation(
            int employeeId,
            EmployeeVacationDto model,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (model == null)
                    return ApiResponse<string>.Failure(AppErrors.InvalidInput);

                int period = 0;
                if (model.FromDate.HasValue && model.ToDate.HasValue)
                    period = (model.ToDate.Value - model.FromDate.Value).Days;




                var vacation = new Vacation
                {
                    StaffId = employeeId,
                    Type = model.Type,
                    FromDate = model.FromDate,
                    ToDate = model.ToDate,
                    LastDayWork = model.LastDayWork,
                    Period = period > 0 ? period : null,
                    Notes = model.Notes,
                    WorkflowStatusId = (int)HRWorkflowStatus.Pending,
                };

                await _unitOfWork.Repository<Vacation>().AddAsync(vacation, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, "Vacation added successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }



        public async Task<ApiResponse<string>> ApproveEmployeeVacation(int VacationId, int EmployeeId, bool ApproveStatus)
        {
            try
            {
                var vacation = await _unitOfWork.Repository<Vacation>().Query(i => i.VacationId == VacationId && i.StaffId == EmployeeId).FirstOrDefaultAsync();

                if (vacation != null)
                {
                    vacation.WorkflowStatusId = ApproveStatus ? (int)HRWorkflowStatus.Approved : (int)HRWorkflowStatus.Rejected; ;

                    await _unitOfWork.CompleteAsync();
                    return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
                }
                else
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteVacation(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var vacation = await _unitOfWork.Repository<Vacation>().GetByIdAsync(id, cancellationToken);
                if (vacation == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                vacation.IsDeleted = !vacation.IsDeleted;

                _unitOfWork.Repository<Vacation>().Update(vacation);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var message = vacation.IsDeleted
                    ? "تم حذف الإجازة بنجاح"
                    : "تمت استعادة الإجازة بنجاح";

                return ApiResponse<string>.Success(new ErrorModel(message, AppErrors.DeleteSuccess.Status));
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> EditVacation(int EmployeeId, EmployeeVacationDto model)
        {
            try
            {
                var vacation = await _unitOfWork.Repository<Vacation>().GetByIdAsync(model.VacationId.Value);
                if (vacation != null)
                {
                    vacation.FromDate = model.FromDate;
                    vacation.ToDate = model.ToDate;
                    vacation.Type = model.Type;
                    vacation.LastDayWork = model.LastDayWork;
                    if (model.FromDate.HasValue && model.ToDate.HasValue)
                        vacation.Period = (model.ToDate.Value - model.FromDate.Value).Days;

                    vacation.Notes = model.Notes;

                    await _unitOfWork.CompleteAsync();


                    return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
                }
                else
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<EmployeeVacationDto>>> GetAllEmployeeVacationsDataAsync(
            SearchRequest searchRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _unitOfWork.Repository<Vacation>().Query()
                 .Include(v => v.Staff)
                 .Select(v => new EmployeeVacationDto
                 {
                     EmployeeId = v.StaffId,
                     EmployeeName = v.Staff.FullName,
                     VacationId = v.VacationId,
                     Type = v.Type,
                     WorkflowStatusId = v.WorkflowStatusId,
                     FromDate = v.FromDate,
                     ToDate = v.ToDate,
                     LastDayWork = v.LastDayWork,
                     Period = v.Period,
                     Notes = v.Notes,
                     IsDeleted = v.IsDeleted
                 });


                if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
                {
                    var term = searchRequest.SearchTerm.ToLower();
                    query = query.Where(v => v.EmployeeName.ToLower().Contains(term));
                }

                var totalCount = await query.CountAsync(cancellationToken);
                if (searchRequest.PageNumber > 0 && searchRequest.PageSize > 0)
                {
                    int skip = (searchRequest.PageNumber - 1) * searchRequest.PageSize;
                    query = query.Skip(skip).Take(searchRequest.PageSize);
                }

                var vacations = await query.ToListAsync(cancellationToken);

                var pagedResponse = new PagedResponse<EmployeeVacationDto>(
                    vacations,
                    totalCount,
                    searchRequest.PageNumber,
                    searchRequest.PageSize
                );

                return ApiResponse<PagedResponse<EmployeeVacationDto>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception)
            {
                return ApiResponse<PagedResponse<EmployeeVacationDto>>.Failure(AppErrors.TransactionFailed);
            }
        }


        public List<EmployeeVacationDto> GetVacationsByEmployeeId(int employeeId, SearchRequest SearchModel)
        {
            var query = from vacation in _unitOfWork.Repository<Vacation>().Query()
                        join emp in _unitOfWork.Repository<Staff>().Query() on vacation.StaffId equals emp.Id
                        where vacation.StaffId == employeeId
                        select new EmployeeVacationDto
                        {
                            EmployeeId = emp.Id,
                            EmployeeName = emp.FullName,
                            VacationId = vacation.VacationId,
                            Type = vacation.Type,
                            WorkflowStatusId = vacation.WorkflowStatusId,
                            FromDate = vacation.FromDate,
                            ToDate = vacation.ToDate,
                            LastDayWork = vacation.LastDayWork,
                            Period = vacation.Period,
                            Notes = vacation.Notes
                        };
            int totalCount = query.Count();
            if (SearchModel.PageNumber > 0 && SearchModel.PageSize > 0)
            {
                int skip = (SearchModel.PageNumber - 1) * SearchModel.PageSize;
                query = query.Skip(skip).Take(SearchModel.PageSize);
            }

            var results = query.ToList();
            results.ForEach(x => x.TotalCount = totalCount);
            return results;
        }

    }
}
