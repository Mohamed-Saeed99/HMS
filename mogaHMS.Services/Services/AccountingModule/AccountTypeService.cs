using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.AccountingModule
{
    public class AccountTypeService : IAccountTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AccountTypeService> _logger;

        public AccountTypeService(IUnitOfWork unitOfWork, ILogger<AccountTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        //public async Task<ApiResponse<AccountTypeResponse>> CreateAsync(AccountTypeRequest request, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var newType = new AccountType
        //        {
        //            NameAR = request.NameAR,
        //            NameEN = string.IsNullOrEmpty(request.NameEN) ? request.NameAR : request.NameEN,
        //            IsActive = request.IsActive
        //        };

        //        await _unitOfWork.Repository<AccountType>().AddAsync(newType, cancellationToken);
        //        await _unitOfWork.CompleteAsync(cancellationToken);

        //        var response = new AccountTypeResponse
        //        {
        //            Id = newType.Id,
        //            NameAR = newType.NameAR,
        //            NameEN = newType.NameEN,
        //            IsActive = newType.IsActive
        //        };

        //        return ApiResponse<AccountTypeResponse>.Success(AppErrors.AddSuccess, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating account type");
        //        return ApiResponse<AccountTypeResponse>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        //public async Task<ApiResponse<AccountTypeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var type = await _unitOfWork.Repository<AccountType>()
        //            .Query(x => x.Id == id)
        //            .FirstOrDefaultAsync(cancellationToken);

        //        if (type == null)
        //            return ApiResponse<AccountTypeResponse>.Failure(AppErrors.NotFound);

        //        var response = new AccountTypeResponse
        //        {
        //            Id = type.Id,
        //            NameAR = type.NameAR,
        //            NameEN = type.NameEN,
        //            IsActive = type.IsActive
        //        };

        //        return ApiResponse<AccountTypeResponse>.Success(AppErrors.Success, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching account type {Id}", id);
        //        return ApiResponse<AccountTypeResponse>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        //public async Task<ApiResponse<PagedResponse<AccountTypeResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var query = _unitOfWork.Repository<AccountType>().Query();

        //        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        //        {
        //            var search = request.SearchTerm.Trim();
        //            query = query.Where(x => x.NameAR.Contains(search) || x.NameEN.Contains(search));
        //        }

        //        var totalCount = await query.CountAsync(cancellationToken);
        //        var items = await query
        //            .OrderBy(x => x.NameAR)
        //            .Skip((request.PageNumber - 1) * request.PageSize)
        //            .Take(request.PageSize)
        //            .ToListAsync(cancellationToken);

        //        var data = items.Select(x => new AccountTypeResponse
        //        {
        //            Id = x.Id,
        //            NameAR = x.NameAR,
        //            NameEN = x.NameEN,
        //            IsActive = x.IsActive
        //        }).ToList();

        //        var pagedResult = new PagedResponse<AccountTypeResponse>(data, totalCount, request.PageNumber, request.PageSize);
        //        return ApiResponse<PagedResponse<AccountTypeResponse>>.Success(AppErrors.Success, pagedResult);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching account type list");
        //        return ApiResponse<PagedResponse<AccountTypeResponse>>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        //public async Task<ApiResponse<string>> UpdateAsync(int id, AccountTypeRequest request, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var type = await _unitOfWork.Repository<AccountType>().GetByIdAsync(id, cancellationToken);
        //        if (type == null)
        //            return ApiResponse<string>.Failure(AppErrors.NotFound);

        //        type.NameAR = request.NameAR;
        //        type.NameEN = string.IsNullOrEmpty(request.NameEN) ? request.NameAR : request.NameEN;
        //        type.IsActive = request.IsActive;

        //        _unitOfWork.Repository<AccountType>().Update(type);
        //        await _unitOfWork.CompleteAsync(cancellationToken);

        //        return ApiResponse<string>.Success(AppErrors.UpdateSuccess, "تم تحديث نوع الحساب بنجاح.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating account type {Id}", id);
        //        return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        //    }
        //}

        //public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var type = await _unitOfWork.Repository<AccountType>().GetByIdAsync(id, cancellationToken);
        //        if (type == null)
        //            return ApiResponse<string>.Failure(AppErrors.NotFound);

        //        _unitOfWork.Repository<AccountType>().Remove(type);
        //        await _unitOfWork.CompleteAsync(cancellationToken);

        //        return ApiResponse<string>.Success(AppErrors.DeleteSuccess, "تم حذف نوع الحساب بنجاح.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting account type {Id}", id);
        //        return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        //    }
        //}
    }
}
