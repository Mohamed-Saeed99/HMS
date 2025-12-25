using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule
{
    public class SuppliersReportService : ISupplierReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SuppliersReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ActiveSuppliersReportResponse>> GetActiveSuppliersReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            var from = fromDate;
            var to = toDate;


            // Fetch all suppliers
            var suppliers = await _unitOfWork.Repository<Supplier>()
                .Query(s => !s.IsDeleted)
                .ToListAsync(cancellationToken);

            // Fetch related purchase orders in date range
            var purchaseOrders = await _unitOfWork.Repository<PurchaseOrder>()
                .Query(po => po.OrderDate >= from && po.OrderDate <= to && !po.IsDeleted)
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                .ToListAsync(cancellationToken);
            // Fetch receipt permissions in date range
            var receipts = await _unitOfWork.Repository<ReceiptPermission>()
                .Query(rp => rp.PermissionDate >= from && rp.PermissionDate <= to && !rp.IsDeleted)
                .Include(rp => rp.Supplier)
                .Include(rp => rp.Items)
                .ToListAsync(cancellationToken);

            var activeSuppliers = suppliers
                .Where(s =>
                    purchaseOrders.Any(po => po.SupplierId == s.Id) ||
                    receipts.Any(rp => rp.Supplier != null && rp.Supplier.Id == s.Id))
                .Select(s =>
                {
                    var supplierOrders = purchaseOrders.Where(po => po.SupplierId == s.Id).ToList();
                    var supplierReceipts = receipts.Where(rp => rp.TargetId == s.Id).ToList();

                    var totalOrders = supplierOrders.Count;
                    var totalReceipts = supplierReceipts.Count;
                    var totalValue = supplierReceipts.Sum(rp => rp.Items.Sum(i => i.TotalPrice));
                    var lastTransaction = supplierReceipts
                        .Select(rp => rp.PermissionDate)
                        .Concat(supplierOrders.Select(po => po.OrderDate))
                        .DefaultIfEmpty()
                        .Max();

                    return new ActiveSupplierDto
                    {
                        SupplierId = s.Id,
                        SupplierName = s.Name,
                        AccountCode = s.AccountCode,
                        Phone = s.Phone1,
                        Email = s.Email,
                        TotalOrders = totalOrders,
                        TotalReceipts = totalReceipts,
                        TotalPurchaseValue = Math.Round(totalValue, 2),
                        LastTransactionDate = lastTransaction
                    };
                })
                .OrderByDescending(x => x.LastTransactionDate)
                .ToList();

            var response = new ActiveSuppliersReportResponse
            {
                FromDate = from,
                ToDate = to,
                ActiveSuppliers = activeSuppliers,
                TotalSuppliers = activeSuppliers.Count,
                TotalValue = activeSuppliers.Sum(x => x.TotalPurchaseValue)
            };

            return ApiResponse<ActiveSuppliersReportResponse>.Success(AppErrors.Success, response);
        }
        public async Task<ApiResponse<GetSupplierPerformanceResponse>> GetSupplierPerformanceReportAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default)
        {
            var from = fromDate;
            var to = toDate;


            // Fetch all suppliers
            var suppliers = await _unitOfWork.Repository<Supplier>()
                .Query(s => !s.IsDeleted)
                .ToListAsync(cancellationToken);

            // Fetch all purchase Orders
            var purchaseOrders = await _unitOfWork.Repository<PurchaseOrder>()
                .Query(po => po.OrderDate >= from && po.OrderDate <= to && !po.IsDeleted)
                .Include(po => po.Supplier)
                .Include(po => po.Items)
                .ToListAsync(cancellationToken);

            // Fetch all receipts
            var receipts = await _unitOfWork.Repository<ReceiptPermission>()
                .Query(rp => rp.PermissionDate >= from && rp.PermissionDate <= to && !rp.IsDeleted)
                .Include(rp => rp.Supplier)
                .Include(rp => rp.Items)
                .ToListAsync(cancellationToken);

            var performanceList = suppliers
                .Where(s =>
                    purchaseOrders.Any(po => po.SupplierId == s.Id) ||
                    receipts.Any(rp => rp.TargetId == s.Id))
                .Select(s =>
                {
                    var supplierOrders = purchaseOrders.Where(po => po.SupplierId == s.Id).ToList();
                    var supplierReceipts = receipts.Where(rp => rp.TargetId == s.Id).ToList();

                    var totalOrders = supplierOrders.Count;
                    var totalReceipts = supplierReceipts.Count;

                    var totalPurchaseValue = supplierReceipts.Sum(rp =>
                        rp.Items.Sum(i => (i.Quantity) * (i.UnitPrice)));

                    var averageOrderValue = totalOrders > 0
                        ? supplierOrders.Average(po => po.Items.Sum(i => (i.RequestedQuantity) * (i.UnitPrice)))
                        : 0;

                    var executionRate = totalOrders > 0
                        ? Math.Round(((double)totalReceipts / totalOrders) * 100, 2)
                        : 0;

                    var lastTransaction = supplierReceipts
                        .Select(rp => rp.PermissionDate)
                        .Concat(supplierOrders.Select(po => po.OrderDate))
                        .DefaultIfEmpty()
                        .Max();

                    return new SupplierPerformanceDto
                    {
                        SupplierId = s.Id,
                        SupplierName = s.Name,
                        AccountCode = s.AccountCode,
                        TotalOrders = totalOrders,
                        TotalReceipts = totalReceipts,
                        TotalPurchaseValue = Math.Round(totalPurchaseValue, 2),
                        AverageOrderValue = Math.Round((decimal)averageOrderValue, 2),
                        ExecutionRate = executionRate,
                        LastTransactionDate = lastTransaction == default ? null : lastTransaction,
                    };
                })
                .OrderByDescending(x => x.TotalPurchaseValue)
                .ToList();

            var response = new GetSupplierPerformanceResponse
            {
                FromDate = fromDate,
                ToDate = toDate,
                SuppliersPerformance = performanceList
            };

            return ApiResponse<GetSupplierPerformanceResponse>.Success(AppErrors.Success, response);
        }
    }
}
