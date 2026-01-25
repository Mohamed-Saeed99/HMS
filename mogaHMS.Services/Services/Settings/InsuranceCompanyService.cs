using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Settings;
namespace mogaHMS.Services.Services.Settings
{
    public class InsuranceCompanyService(IUnitOfWork unitOfWork, IAccountTreeService accountTreeService) : IInsuranceCompanyService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IAccountTreeService _accountTreeService = accountTreeService;
        public async Task<ApiResponse<string>> CreateInsuranceCompanyAsync( InsuranceCompanyCreateRequest request, CancellationToken cancellationToken = default)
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

                var planRequest = request.Plan;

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

                const int InsuranceCompaniesAccountId = 32;

                var parentAccount = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(InsuranceCompaniesAccountId, cancellationToken);

                if (parentAccount == null)
                    throw new Exception("حساب ذمم شركات التأمين غير موجود");

                var accountNumberResult =
                    await _accountTreeService.GenerateAccountNumberAsync(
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

                await _unitOfWork.Repository<AccountTree>()
                    .AddAsync(insuranceCompanyAcc, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                var company = new InsuranceCompany
                {
                    Name = request.Name,
                    Code = request.Code,
                    Phone = request.Phone,
                    Email = request.Email,
                    AccountTreeId = insuranceCompanyAcc.Id
                };

                await _unitOfWork.Repository<InsuranceCompany>()
                    .AddAsync(company, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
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

                await _unitOfWork.Repository<InsurancePlan>()
                    .AddAsync(plan, cancellationToken);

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

        public async Task<ApiResponse<IReadOnlyList<InsuranceCompanyResponse>>> GetAllInsuranceCompaniesAsync( SearchRequest request, CancellationToken cancellationToken = default)
        {
            var query = _unitOfWork.Repository<InsuranceCompany>().Query();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(search)
                                      || x.Code.ToLower().Contains(search));
            }

            var companies = await query
                .Select(x => new InsuranceCompanyResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = x.Code,
                    Phone = x.Phone,
                    Email = x.Email,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<IReadOnlyList<InsuranceCompanyResponse>>.Success(AppErrors.Success, companies);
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

        public async Task<ApiResponse<string>> UpdateInsuranceCompanyAsync(int id, InsuranceCompanyCreateRequest request, CancellationToken cancellationToken = default)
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
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "كود شركة التأمين مستخدم بالفعل",
                            AppErrors.TransactionFailed.Status));
                }

                var planRequest = request.Plan;

                if (planRequest.StartDate >= planRequest.EndDate)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "تاريخ بداية الخطة يجب أن يكون قبل تاريخ النهاية",
                            AppErrors.TransactionFailed.Status));
                }

                if (planRequest.DefaultCoveragePercentage +
                    planRequest.DefaultPatientSharePercentage != 100)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel(
                            "مجموع نسبة التغطية ونسبة المريض يجب أن يساوي 100%",
                            AppErrors.TransactionFailed.Status));
                }

                foreach (var category in planRequest.Categories)
                {
                    if (category.CoveragePercentage +
                        category.PatientSharePercentage != 100)
                    {
                        return ApiResponse<string>.Failure(
                            new ErrorModel(
                                $"فئة ({category.Name}) مجموع النسب يجب أن يساوي 100%",
                                AppErrors.TransactionFailed.Status));
                    }
                }

                company.Name = request.Name;
                company.Code = request.Code;
                company.Phone = request.Phone;
                company.Email = request.Email;

                _unitOfWork.Repository<InsuranceCompany>().Update(company);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var plan = await _unitOfWork.Repository<InsurancePlan>()
                    .Query(x => x.InsuranceCompanyId == company.Id && x.IsActive)
                    .FirstOrDefaultAsync(cancellationToken);

                if (plan == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                plan.ContractName = planRequest.ContractName;
                plan.StartDate = planRequest.StartDate;
                plan.EndDate = planRequest.EndDate;
                plan.DefaultCoveragePercentage = planRequest.DefaultCoveragePercentage;
                plan.DefaultPatientSharePercentage = planRequest.DefaultPatientSharePercentage;
                plan.RequiresApproval = planRequest.RequiresApproval;

                _unitOfWork.Repository<InsurancePlan>().Update(plan);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var categoryRepo = _unitOfWork.Repository<InsuranceCategory>();

                var oldCategories = await categoryRepo
                    .Query(x => x.InsurancePlanId == plan.Id)
                    .ToListAsync(cancellationToken);

                if (oldCategories.Any())
                    categoryRepo.RemoveRange(oldCategories);

                if (planRequest.Categories.Any())
                {
                    var newCategories = planRequest.Categories.Select(c => new InsuranceCategory
                    {
                        InsurancePlanId = plan.Id,
                        Name = c.Name,
                        CoveragePercentage = c.CoveragePercentage,
                        PatientSharePercentage = c.PatientSharePercentage
                    });

                    await categoryRepo.AddRangeAsync(newCategories, cancellationToken);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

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
