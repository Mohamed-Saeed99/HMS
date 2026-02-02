using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Contracts.Reports;
using mogaHMS.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.ReportsModule
{
    public class StoreReportService(IUnitOfWork unitOfWork, ILogger<StoreReportService> logger) : IStoreReportService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<StoreReportService> _logger = logger;

        public async Task<ApiResponse<List<StoreMovementResponse>>> GetStoreMovementsAsync(int storeId, GetStoresMovementsRequest request, CancellationToken cancellationToken = default)
        {
            var store = await _unitOfWork.Repository<Store>()
                   .Query(x => x.Id == storeId && !x.IsDeleted)
                   .Include(x => x.StoreType)
                   .FirstOrDefaultAsync(cancellationToken);

            if (store == null)
                return ApiResponse<List<StoreMovementResponse>>.Failure(AppErrors.NotFound);

            var lastReceiptPermissionNo = await _unitOfWork.Repository<ReceiptPermission>()
                    .Query(x => x.StoreId == storeId && !x.IsDeleted)
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.PermissionNumber)
                    .FirstOrDefaultAsync(cancellationToken);

            var lastIssuePermissionNo = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.StoreId == storeId && !x.IsDeleted)
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.PermissionNumber)
                    .FirstOrDefaultAsync(cancellationToken);

            var fromDate = request.fromDate?.Date ?? DateTime.Now.AddMonths(-1).Date;
            var toDate = request.toDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Now.Date.AddDays(1).AddTicks(-1);

            var receiptItemIds = await _unitOfWork.Repository<ReceiptPermissionItem>()
                    .Query(x => x.ReceiptPermission.StoreId == storeId
                              && x.ReceiptPermission.PermissionDate >= fromDate
                              && x.ReceiptPermission.PermissionDate <= toDate
                              )
                    .Include(x => x.ReceiptPermission)
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

            var issueItemIds = await _unitOfWork.Repository<MaterialIssueItem>()
                    .Query(x => x.MaterialIssuePermission.StoreId == storeId
                              && x.MaterialIssuePermission.PermissionDate >= fromDate
                              && x.MaterialIssuePermission.PermissionDate <= toDate)
                    .Include(x => x.MaterialIssuePermission)
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

            var allItemIds = receiptItemIds.Union(issueItemIds).Distinct().ToList();

            var itemsQuery = _unitOfWork.Repository<Item>()
                    .Query(x => allItemIds.Contains(x.Id) && !x.IsDeleted)
                    .Include(x => x.Group)
                    .ThenInclude(g => g.MainGroup)
                    .AsQueryable();

            var items = await itemsQuery.ToListAsync(cancellationToken);


            var receiptDetails = await _unitOfWork.Repository<ReceiptPermissionItem>()
                    .Query(x => x.ReceiptPermission.StoreId == storeId
                              && x.ReceiptPermission.PermissionDate >= fromDate
                              && x.ReceiptPermission.PermissionDate <= toDate)
                    .Include(x => x.ReceiptPermission)
                    .ToListAsync(cancellationToken);

            var issueDetails = await _unitOfWork.Repository<MaterialIssueItem>()
                    .Query(x => x.MaterialIssuePermission.StoreId == storeId
                              && x.MaterialIssuePermission.PermissionDate >= fromDate
                              && x.MaterialIssuePermission.PermissionDate <= toDate)
                    .Include(x => x.MaterialIssuePermission)
                    .ToListAsync(cancellationToken);


            var itemMovements = items.Select(item =>
            {
                var openingBalance = item.OpeningBalance;

                var receivedBalance = receiptDetails.Where(r => r.ItemId == item.Id).Sum(r => r.Quantity);
                var issueBalance = issueDetails.Where(i => i.ItemId == item.Id).Sum(i => i.Quantity);
                var totalBalance = openingBalance + receivedBalance - issueBalance;

                return new ItemMovementResponse
                {
                    ItemId = item.Id,
                    ItemName = item.Name,
                    OpeningBalance = openingBalance,
                    ReceivedBalance = receivedBalance,
                    IssueBalance = issueBalance,
                    TotalBalance = totalBalance
                };

            }).ToList();


            var filteredItems = items.AsQueryable();

            if (request.MainGroupId.HasValue)
                filteredItems = filteredItems.Where(x => x.Group.MainGroupId == request.MainGroupId.Value);

            if (request.ItemGroupId.HasValue)
                filteredItems = filteredItems.Where(x => x.GroupId == request.ItemGroupId.Value);
            var groupedResult = filteredItems
                .Where(x => x.Group != null && x.Group.MainGroup != null)
                .GroupBy(x => x.Group.MainGroup)
                .Select(mainGroup => new StoreMovementResponse
                {
                    MainGroupId = mainGroup.Key.Id,
                    MainGroupName = mainGroup.Key.Name,
                    ItemGroups = mainGroup
                        .Where(i => i.Group != null)
                        .GroupBy(x => x.Group)
                        .Select(itemGroup => new ItemGroupsResponse
                        {
                            ItemGroupId = itemGroup.Key.Id,
                            ItemGroupName = itemGroup.Key.Name,
                            Items = itemMovements
                                .Where(m => itemGroup.Any(i => i.Id == m.ItemId))
                                .ToList()
                        }).ToList(),
                    LastReceiptPermissionNumber = lastReceiptPermissionNo,
                    MaterialIssuePermissionNumber = lastIssuePermissionNo
                })
                .ToList();


            return ApiResponse<List<StoreMovementResponse>>.Success(AppErrors.Success, groupedResult);
        }

        public async Task<ApiResponse<List<StoreRateResponse>>> GetStoreRateAsync(int storeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
        {
            var store = await _unitOfWork.Repository<Store>()
                .Query(x => x.Id == storeId && !x.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (store == null)
                return ApiResponse<List<StoreRateResponse>>.Failure(AppErrors.NotFound);

            var from = fromDate.Date;
            var to = toDate.Date.AddDays(1).AddMilliseconds(-1);
            var storeItemIds = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x =>
                    !x.ReceiptPermission.IsDeleted &&
                    x.ReceiptPermission.StoreId == storeId &&
                    x.ReceiptPermission.PermissionDate >= from &&
                    x.ReceiptPermission.PermissionDate <= to)
                .Select(x => x.ItemId)
                .Union(
                    _unitOfWork.Repository<MaterialIssueItem>()
                    .Query(x =>
                        x.MaterialIssuePermission.StoreId == storeId &&
                        x.MaterialIssuePermission.PermissionDate >= from &&
                        x.MaterialIssuePermission.PermissionDate <= to)
                    .Select(x => x.ItemId)
                )
                .Distinct()
                .ToListAsync(cancellationToken);

            if (!storeItemIds.Any())
                return ApiResponse<List<StoreRateResponse>>.Success(AppErrors.Success, new List<StoreRateResponse>());

            var items = await _unitOfWork.Repository<Item>()
                .Query(x => !x.IsDeleted && storeItemIds.Contains(x.Id) && x.GroupId != null)
                .Include(x => x.Group)
                    .ThenInclude(g => g.MainGroup)
                .ToListAsync(cancellationToken);


            var receipts = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x =>
                    x.ReceiptPermission.StoreId == storeId &&
                    storeItemIds.Contains(x.ItemId) &&
                    !x.ReceiptPermission.IsDeleted &&
                    x.ReceiptPermission.PermissionDate >= from &&
                    x.ReceiptPermission.PermissionDate <= to)
                .Include(x => x.ReceiptPermission)
                .ToListAsync(cancellationToken);


            var issues = await _unitOfWork.Repository<MaterialIssueItem>()
                .Query(x =>
                    x.MaterialIssuePermission.StoreId == storeId &&
                    storeItemIds.Contains(x.ItemId) &&
                    !x.MaterialIssuePermission.IsDeleted &&
                    x.MaterialIssuePermission.PermissionDate >= from &&
                    x.MaterialIssuePermission.PermissionDate <= to)
                .Include(x => x.MaterialIssuePermission)
                .ToListAsync(cancellationToken);

            var result = items
                .Where(x => x.Group != null && x.Group.MainGroup != null)
                .GroupBy(x => x.Group.MainGroup)
                .Select(mainGroup =>
                {
                    var itemGroups = mainGroup
                        .GroupBy(i => i.Group)
                        .Select(g =>
                        {
                            var groupItems = g.ToList();

                            var rateItems = groupItems.Select(item =>
                            {
                                var received = receipts.Where(r => r.ItemId == item.Id).Sum(r => r.Quantity);
                                var issued = issues.Where(i => i.ItemId == item.Id).Sum(i => i.Quantity);
                                var balance = item.OpeningBalance + received - issued;
                                var totalAmount = balance * item.AverageCost;

                                return new StoreRateItemsResponse
                                {
                                    ItemId = item.Id,
                                    ItemName = item.Name,
                                    Balance = balance,
                                    TotalAmount = totalAmount
                                };
                            }).ToList();

                            return new StoreRateItemGroupResponse
                            {
                                ItemGroupId = g.Key.Id,
                                ItemGroupName = g.Key.Name,
                                Items = rateItems
                            };
                        })
                        .ToList();

                    return new StoreRateResponse
                    {
                        MainGroupId = mainGroup.Key.Id,
                        MainGroupName = mainGroup.Key.Name,
                        StoreId = store.Id,
                        StoreName = store.Name,
                        ItemGroups = itemGroups
                    };
                })
                .ToList();

            return ApiResponse<List<StoreRateResponse>>.Success(AppErrors.Success, result);
        }

        public async Task<ApiResponse<List<MainGroupResult>>> GetItemsOrderLimitAsync(int storeId, CancellationToken cancellationToken = default)
        {
            var store = await _unitOfWork.Repository<Store>()
             .Query(x => x.Id == storeId && !x.IsDeleted)
             .FirstOrDefaultAsync(cancellationToken);

            if (store == null)
                return ApiResponse<List<MainGroupResult>>.Failure(AppErrors.NotFound);

            var storeItemIds = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x => x.ReceiptPermission.StoreId == storeId)
                .Select(x => x.ItemId)
                .Union(
                    _unitOfWork.Repository<MaterialIssueItem>()
                    .Query(x => x.MaterialIssuePermission.StoreId == storeId)
                    .Select(x => x.ItemId)
                )
                .Distinct()
                .ToListAsync(cancellationToken);

            if (!storeItemIds.Any())
                return ApiResponse<List<MainGroupResult>>.Success(AppErrors.Success, new List<MainGroupResult>());

            var items = await _unitOfWork.Repository<Item>()
                .Query(x => !x.IsDeleted && storeItemIds.Contains(x.Id) && x.GroupId != null)
                .Include(x => x.Group)
                    .ThenInclude(g => g.MainGroup)
                .ToListAsync(cancellationToken);

            var receipts = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x => x.ReceiptPermission.StoreId == storeId && storeItemIds.Contains(x.ItemId))
                .Include(x => x.ReceiptPermission)
                .ToListAsync(cancellationToken);

            var issues = await _unitOfWork.Repository<MaterialIssueItem>()
                .Query(x => x.MaterialIssuePermission.StoreId == storeId && storeItemIds.Contains(x.ItemId))
                .Include(x => x.MaterialIssuePermission)
                .ToListAsync(cancellationToken);

            // Group by MainGroup → ItemGroup
            var result = items
                .Where(x => x.Group != null && x.Group.MainGroup != null)
                .GroupBy(x => x.Group.MainGroup) // group by MainGroup
                .Select(mainGroup =>
                {
                    var itemGroups = mainGroup
                        .GroupBy(i => i.Group) // then group by ItemGroup
                        .Select(g =>
                        {
                            var groupItems = g.ToList();

                            var itemLimits = groupItems
                                .Select(item =>
                                {
                                    var received = receipts.Where(r => r.ItemId == item.Id).Sum(r => r.Quantity);
                                    var issued = issues.Where(i => i.ItemId == item.Id).Sum(i => i.Quantity);
                                    var balance = item.OpeningBalance + received - issued;

                                    return new ItemLimitsResponse
                                    {
                                        ItemId = item.Id,
                                        ItemName = item.Name,
                                        OrderLimit = item.OrderLimit,
                                        Balance = balance
                                    };
                                })

                                .Where(x => x.Balance <= x.OrderLimit)
                                .ToList();

                            return new ItemsOrderLimitResponse
                            {
                                ItemGroupId = g.Key.Id,
                                ItemGroupName = g.Key.Name,
                                Items = itemLimits
                            };
                        })
                        .Where(g => g.Items.Any())
                        .ToList();

                    return new MainGroupResult
                    {
                        MainGroupId = mainGroup.Key.Id,
                        MainGroupName = mainGroup.Key.Name,
                        StoreId = store.Id,
                        StoreName = store.Name,
                        ItemGroups = itemGroups
                    };
                })
                .Where(mg => mg.ItemGroups.Any())
                .ToList();

            return ApiResponse<List<MainGroupResult>>.Success(AppErrors.Success, result);
        }
    }
}
