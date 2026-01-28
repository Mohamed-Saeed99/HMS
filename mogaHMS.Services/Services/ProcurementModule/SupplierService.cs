using mogaHMS.Domain.Contracts.ProcurementModule.Supplier;
using mogaHMS.Domain.Entities;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.ProcurementModule;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Services.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ProcurementModule
{
    public class SupplierService(IUnitOfWork unitOfWork, IMapper mapper , IAccountTreeService accountTreeService , ISettingsService settingsService) : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IAccountTreeService _accountTreeService = accountTreeService;
        private readonly ISettingsService _settingsService = settingsService;
        public async Task<ApiResponse<string>> CreateSupplierAsync( SupplierRequest request, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var exists = await _unitOfWork.Repository<Supplier>()
                    .AnyAsync(x =>
                        !x.IsDeleted &&
                        (x.Name == request.Name || x.Phone1 == request.Phone1),
                        cancellationToken);

                if (exists)
                    return ApiResponse<string>
                        .Failure(AppErrors.DuplicateSupplier, "المورد مسجل بالفعل");

                PaymentType paymentType = PaymentType.Cash;

                if (!string.IsNullOrEmpty(request.PaymentType) &&
                    !Enum.TryParse<PaymentType>(request.PaymentType, true, out paymentType))
                {
                    return ApiResponse<string>
                        .Failure(AppErrors.TransactionFailed, "نوع الدفع غير صالح");
                }

                var settingsResult = await _settingsService.GetAsync(cancellationToken);

                var suppliersAccountId = settingsResult.Result.SuppliersAccountId;

                if (suppliersAccountId == null)
                {
                    throw new Exception("حساب الموردين الرئيسي غير معرف في الإعدادات");
                }
                var SuppliersLiabilityAccountId = suppliersAccountId;

                var parentAccount = await _unitOfWork.Repository<AccountTree>()
                    .GetByIdAsync(SuppliersLiabilityAccountId, cancellationToken);

                if (parentAccount == null)
                    throw new Exception("حساب مستحقات الموردين غير موجود");

                var accountNumberResult =
                    await _accountTreeService
                        .GenerateAccountNumberAsync(
                            SuppliersLiabilityAccountId,
                            cancellationToken);

                var supplierAccount = new AccountTree
                {
                    ParentAccountId = parentAccount.Id,
                    AccountLevel = parentAccount.AccountLevel + 1,
                    AccountNumber = accountNumberResult.Result,
                    NameAR = $"حساب المورد - {request.Name}",
                    NameEN = $"Supplier - {request.Name}",
                    AccountType = AccountTypes.ListFinancialCenters,
                    AccountNature = AccountNature.Credit,
                    AllowPosting = true,
                    IsParent = false,
                    IsActive = true,
                    PreDebit = 0,
                    PreCredit = 0
                };

                await _unitOfWork.Repository<AccountTree>()
                    .AddAsync(supplierAccount, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                var supplier = _mapper.Map<Supplier>(request);
                supplier.AccountId = supplierAccount.Id;
                supplier.PaymentType = paymentType;

                await _unitOfWork.Repository<Supplier>()
                    .AddAsync(supplier, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteSupplierAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id, cancellationToken);
                if (supplier == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var hasQuotations = await _unitOfWork.Repository<PriceQuotation>()
                    .AnyAsync(q => q.SupplierId == id, cancellationToken);

                if (hasQuotations)
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف مورد مرتبط بعروض أسعار", AppErrors.TransactionFailed.Status)
                    );

                supplier.IsDeleted = !supplier.IsDeleted;

                _unitOfWork.Repository<Supplier>().Update(supplier);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(
                    new ErrorModel(AppErrors.DeleteSuccess.Message, AppErrors.DeleteSuccess.Status)
                );
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<PagedResponse<SupplierResponse>>> GetAllSuppliersAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            var spec = new SupplierSpecification(request);

            var suppliers = await _unitOfWork.Repository<Supplier>().ListAsync(spec, cancellationToken);

            var supplierResponses = _mapper.Map<IReadOnlyList<SupplierResponse>>(suppliers);

            var countSpec = new SupplierSpecification(request);
            countSpec.DisablePagination(); // To get the total count without pagination

            var totalCount = await _unitOfWork.Repository<Supplier>().CountBySpecAsync(countSpec, cancellationToken);

            var pagedSuppliers = new PagedResponse<SupplierResponse>(supplierResponses, totalCount, request.PageNumber, request.PageSize);

            return ApiResponse<PagedResponse<SupplierResponse>>.Success(AppErrors.Success, pagedSuppliers);
        }

        public async Task<ApiResponse<SupplierResponse>> GetSupplierByIdAsync(int id, CancellationToken cancellationToken = default)
        {

            var spec = new SupplierSpecification(id);

            var supplier = await _unitOfWork.Repository<Supplier>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (supplier == null)
                return ApiResponse<SupplierResponse>.Failure(AppErrors.NotFound);

            var supplierResponse = _mapper.Map<SupplierResponse>(supplier);

            return ApiResponse<SupplierResponse>.Success(AppErrors.Success, supplierResponse);
        }

        public async Task<ApiResponse<string>> UpdateSupplierAsync(int id, SupplierRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id, cancellationToken);
                if (supplier == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                _mapper.Map(request, supplier);
                _unitOfWork.Repository<Supplier>().Update(supplier);
                await _unitOfWork.CompleteAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
