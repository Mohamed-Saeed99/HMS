using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
namespace mogaHMS.Services.Services.Settings
{
    public class InsuranceCompanyService(IUnitOfWork unitOfWork, IAccountTreeService accountTreeService) : IInsuranceCompanyService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IAccountTreeService _accountTreeService = accountTreeService;
        public async Task<ApiResponse<string>> CreateInsuranceCompanyAsync(
     InsuranceCompanyCreateRequest request,
     CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var codeExists = await _unitOfWork.Repository<InsuranceCompany>()
                    .AnyAsync(x => x.Code == request.Code, cancellationToken);

                if (codeExists)
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "كود شركة التأمين مستخدم بالفعل",
                            AppErrors.TransactionFailed.Status));

                if (!request.Plans.Any())
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "يجب إضافة خطة واحدة على الأقل",
                            AppErrors.TransactionFailed.Status));
                foreach (var planRequest in request.Plans)
                {
                    if (planRequest.StartDate >= planRequest.EndDate)
                        return ApiResponse<string>.Failure(
                            new ErrorModel(
                                "تاريخ بداية الخطة يجب أن يكون قبل تاريخ النهاية",
                                AppErrors.TransactionFailed.Status));

                    if (planRequest.DefaultCoveragePercentage +
                        planRequest.DefaultPatientSharePercentage != 100)
                        return ApiResponse<string>.Failure(
                            new ErrorModel(
                                "مجموع نسبة التغطية ونسبة المريض يجب أن يساوي 100%",
                                AppErrors.TransactionFailed.Status));

                    foreach (var category in planRequest.Categories)
                    {
                        if (category.CoveragePercentage +
                            category.PatientSharePercentage != 100)
                            return ApiResponse<string>.Failure(
                                new ErrorModel(
                                    $"فئة ({category.Name}) مجموع النسب يجب أن يساوي 100%",
                                    AppErrors.TransactionFailed.Status));
                    }
                }

                const int InsuranceCompaniesAccountId = 32;

                var parentAccount = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(InsuranceCompaniesAccountId, cancellationToken);

                if (parentAccount == null)
                    throw new Exception("حساب ذمم شركات التأمين غير موجود");

                var accountNumberResult = await _accountTreeService.GenerateAccountNumberAsync(
                    InsuranceCompaniesAccountId,
                    cancellationToken);

                var insuranceCompanyAcc = new AccountTree
                {
                    ParentAccountId = parentAccount.Id,
                    AccountLevel = parentAccount.AccountLevel + 1,
                    AccountNumber = accountNumberResult.Result,
                    NameAR = $"شركة التأمين - {request.Name}",
                    NameEN = $"Insurance Company - {request.Name}",
                    AccountType = AccountTypes.ListFinancialCenters,
                    AccountNature = AccountNature.Debit,
                    AllowPosting = true,
                    IsParent = false,
                    IsActive = true
                };

                await _unitOfWork.Repository<AccountTree>().AddAsync(insuranceCompanyAcc, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var company = new InsuranceCompany
                {
                    Name = request.Name,
                    Code = request.Code,
                    Phone = request.Phone,
                    Email = request.Email,
                    AccountTreeId = insuranceCompanyAcc.Id
                };

                await _unitOfWork.Repository<InsuranceCompany>().AddAsync(company, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                foreach (var planRequest in request.Plans)
                {
                    var plan = new InsurancePlan
                    {
                        InsuranceCompanyId = company.Id,
                        ContractName = planRequest.ContractName,
                        StartDate = planRequest.StartDate,
                        EndDate = planRequest.EndDate,
                        DefaultCoveragePercentage = planRequest.DefaultCoveragePercentage,
                        DefaultPatientSharePercentage = planRequest.DefaultPatientSharePercentage,
                        RequiresApproval = planRequest.RequiresApproval
                    };

                    await _unitOfWork.Repository<InsurancePlan>().AddAsync(plan, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    if (planRequest.Categories.Any())
                    {
                        var categories = planRequest.Categories.Select(c => new InsuranceCategory
                        {
                            InsurancePlanId = plan.Id,
                            Name = c.Name,
                            CoveragePercentage = c.CoveragePercentage,
                            PatientSharePercentage = c.PatientSharePercentage
                        });

                        await _unitOfWork.Repository<InsuranceCategory>()
                            .AddRangeAsync(categories, cancellationToken);
                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(
                    AppErrors.AddSuccess,
                    company.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<PagedResponse<InsuranceCompanyResponse>>> GetAllInsuranceCompaniesAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new InsuranceCompanySpecification(request);

                var companies = await _unitOfWork
                    .Repository<InsuranceCompany>()
                    .ListAsync(spec, cancellationToken);

                var countSpec = new InsuranceCompanySpecification(request);
                countSpec.DisablePagination(); // علشان يجيب العدد الكلي بدون Skip/Take

                var totalCount = await _unitOfWork
                    .Repository<InsuranceCompany>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                var responses = companies.Select(x => new InsuranceCompanyResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = x.Code,
                    Phone = x.Phone,
                    Email = x.Email,
                    IsActive = x.IsActive
                }).ToList();

                var paged = new PagedResponse<InsuranceCompanyResponse>(
                    responses,
                    totalCount,
                    request.PageNumber,
                    request.PageSize
                );

                return ApiResponse<PagedResponse<InsuranceCompanyResponse>>
                    .Success(AppErrors.Success, paged);
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResponse<InsuranceCompanyResponse>>
                    .Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<InsuranceCompanyDetailsResponse>> GetInsuranceCompanyByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var company = await _unitOfWork.Repository<InsuranceCompany>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Plans)
                        .ThenInclude(p => p.Categories)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (company == null)
                    return ApiResponse<InsuranceCompanyDetailsResponse>.Failure(AppErrors.NotFound);

                var response = new InsuranceCompanyDetailsResponse
                {
                    Id = company.Id,
                    Name = company.Name,
                    Code = company.Code,
                    Phone = company.Phone,
                    Email = company.Email,
                    IsActive = company.IsActive,

                    Plans = company.Plans
                        .Where(p => !p.IsDeleted)
                        .Select(p => new InsurancePlanResponse
                        {
                            Id = p.Id,
                            ContractName = p.ContractName,
                            StartDate = p.StartDate,
                            EndDate = p.EndDate,
                            DefaultCoveragePercentage = p.DefaultCoveragePercentage,
                            DefaultPatientSharePercentage = p.DefaultPatientSharePercentage,
                            RequiresApproval = p.RequiresApproval,
                            IsActive = p.IsActive,

                            Categories = p.Categories
                                .Where(c => !c.IsDeleted)
                                .Select(c => new InsuranceCategoryResponse
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    CoveragePercentage = c.CoveragePercentage,
                                    PatientSharePercentage = c.PatientSharePercentage,
                                    IsActive = c.IsActive
                                })
                                .ToList()
                        })
                        .ToList()
                };

                return ApiResponse<InsuranceCompanyDetailsResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                return ApiResponse<InsuranceCompanyDetailsResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateInsuranceCompanyAsync(
            int id,
            InsuranceCompanyCreateRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var company = await _unitOfWork.Repository<InsuranceCompany>()
                    .GetByIdAsync(id, cancellationToken);

                if (company == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var codeExists = await _unitOfWork.Repository<InsuranceCompany>()
                    .AnyAsync(x => x.Code == request.Code && x.Id != id, cancellationToken);

                if (codeExists)
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "كود شركة التأمين مستخدم بالفعل",
                            AppErrors.TransactionFailed.Status));

                company.Name = request.Name;
                company.Code = request.Code;
                company.Phone = request.Phone;
                company.Email = request.Email;

                _unitOfWork.Repository<InsuranceCompany>().Update(company);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var existingPlans = await _unitOfWork.Repository<InsurancePlan>()
                    .Query(x => x.InsuranceCompanyId == company.Id && x.IsActive)
                    .ToListAsync(cancellationToken);

                var planIdsToKeep = request.Plans
                    .Where(p => p.Id != 0)
                    .Select(p => p.Id)
                    .ToList();

                var plansToRemove = existingPlans
                    .Where(p => !planIdsToKeep.Contains(p.Id))
                    .ToList();

                if (plansToRemove.Any())
                {
                    _unitOfWork.Repository<InsurancePlan>().RemoveRange(plansToRemove);
                }

                foreach (var planRequest in request.Plans)
                {
                    if (planRequest.StartDate >= planRequest.EndDate)
                        return ApiResponse<string>.Failure(
                            new ErrorModel(
                                "تاريخ بداية الخطة يجب أن يكون قبل تاريخ النهاية",
                                AppErrors.TransactionFailed.Status));

                    if (planRequest.DefaultCoveragePercentage +
                        planRequest.DefaultPatientSharePercentage != 100)
                        return ApiResponse<string>.Failure(
                            new ErrorModel(
                                "مجموع نسبة التغطية ونسبة المريض يجب أن يساوي 100%",
                                AppErrors.TransactionFailed.Status));

                    foreach (var category in planRequest.Categories)
                    {
                        if (category.CoveragePercentage + category.PatientSharePercentage != 100)
                            return ApiResponse<string>.Failure(
                                new ErrorModel(
                                    $"فئة ({category.Name}) مجموع النسب يجب أن يساوي 100%",
                                    AppErrors.TransactionFailed.Status));
                    }

                    InsurancePlan planEntity;

                    if (planRequest.Id != 0)
                    {
                        planEntity = existingPlans.First(p => p.Id == planRequest.Id);
                        planEntity.ContractName = planRequest.ContractName;
                        planEntity.StartDate = planRequest.StartDate;
                        planEntity.EndDate = planRequest.EndDate;
                        planEntity.DefaultCoveragePercentage = planRequest.DefaultCoveragePercentage;
                        planEntity.DefaultPatientSharePercentage = planRequest.DefaultPatientSharePercentage;
                        planEntity.RequiresApproval = planRequest.RequiresApproval;

                        _unitOfWork.Repository<InsurancePlan>().Update(planEntity);

                        var oldCategories = await _unitOfWork.Repository<InsuranceCategory>()
                            .Query(x => x.InsurancePlanId == planEntity.Id)
                            .ToListAsync(cancellationToken);

                        if (oldCategories.Any())
                            _unitOfWork.Repository<InsuranceCategory>().RemoveRange(oldCategories);
                    }
                    else
                    {
                        planEntity = new InsurancePlan
                        {
                            InsuranceCompanyId = company.Id,
                            ContractName = planRequest.ContractName,
                            StartDate = planRequest.StartDate,
                            EndDate = planRequest.EndDate,
                            DefaultCoveragePercentage = planRequest.DefaultCoveragePercentage,
                            DefaultPatientSharePercentage = planRequest.DefaultPatientSharePercentage,
                            RequiresApproval = planRequest.RequiresApproval
                        };

                        await _unitOfWork.Repository<InsurancePlan>().AddAsync(planEntity, cancellationToken);
                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }

                    if (planRequest.Categories.Any())
                    {
                        var newCategories = planRequest.Categories.Select(c => new InsuranceCategory
                        {
                            InsurancePlanId = planEntity.Id,
                            Name = c.Name,
                            CoveragePercentage = c.CoveragePercentage,
                            PatientSharePercentage = c.PatientSharePercentage
                        });

                        await _unitOfWork.Repository<InsuranceCategory>()
                            .AddRangeAsync(newCategories, cancellationToken);
                    }

                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<string>> InactiveInsuranceCompanyAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var company = await _unitOfWork.Repository<InsuranceCompany>()
                    .GetByIdAsync(id, cancellationToken);

                if (company == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                company.IsActive = !company.IsActive;

                _unitOfWork.Repository<InsuranceCompany>().Update(company);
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
