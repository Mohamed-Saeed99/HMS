using mogaHMS.Domain.Contracts.Inventory.Stores;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Interfaces.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class InventoryCountService : IInventoryCountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDailyRestrictionService _dailyRestrictionService;

        public InventoryCountService(IUnitOfWork unitOfWork , IDailyRestrictionService dailyRestrictionService)
        {
            _unitOfWork = unitOfWork;
            _dailyRestrictionService = dailyRestrictionService;
        }

        public async Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync( int storeId, CancellationToken cancellationToken = default)
        {
            var items = await _unitOfWork.Repository<ItemBatch>()
                .Query(b => b.StoreId == storeId)
                .GroupBy(b => new { b.ItemId, b.Item.Name })
                .Select(g => new StockSheetItemResponse
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.Name,
                    SystemQuantity = g.Sum(x => x.RemainingQuantity)
                })
                .OrderBy(x => x.ItemName)
                .ToListAsync(cancellationToken);

            return ApiResponse<List<StockSheetItemResponse>>
                .Success(AppErrors.Success, items);
        }

        public async Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync( CancellationToken cancellationToken = default)
        {
            var counts = await _unitOfWork.Repository<InventoryCount>()
                .Query()
                .Include(c => c.Store)
                .Include(c => c.DailyRestriction)
                .ThenInclude(r => r.Details)
                .OrderByDescending(c => c.CountDate)
                .Select(c => new
                {
                    c.Id,
                    c.CountDate,
                    c.Notes,
                    StoreName = c.Store.Name,

                    ShortageValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 74)
                            .Sum(d => d.Debit ?? 0)
                        : 0,

                    SurplusValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 73)
                            .Sum(d => d.Credit ?? 0)
                        : 0,

                    TotalDebit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Debit ?? 0)
                        : 0,

                    TotalCredit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Credit ?? 0)
                        : 0
                })
                .Select(x => new InventoryCountResponse
                {
                    Id = x.Id,
                    Date = x.CountDate,
                    Description = x.Notes,
                    StoreName = x.StoreName,

                    TotalDebit = x.TotalDebit,
                    TotalCredit = x.TotalCredit,

                    ShortageValue = x.ShortageValue,
                    SurplusValue = x.SurplusValue,

                    HasIssues = x.ShortageValue > 0 || x.SurplusValue > 0,
                    StatusLabel = x.ShortageValue > 0 && x.SurplusValue > 0
                        ? "زيادة وعجز"
                        : x.ShortageValue > 0
                            ? "عجز"
                            : x.SurplusValue > 0
                                ? "زيادة"
                                : "سليم"
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<List<InventoryCountResponse>>
                .Success(AppErrors.Success, counts);
        }

        public async Task<ApiResponse<InventoryCountDetailsResponse>> GetStockCountByIdAsync( int id, CancellationToken cancellationToken = default)
        {
            var count = await _unitOfWork.Repository<InventoryCount>()
                .Query(c => c.Id == id)
                .Include(c => c.Store)
                .Include(c => c.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(cancellationToken);

            if (count == null)
                return ApiResponse<InventoryCountDetailsResponse>.Failure(AppErrors.NotFound);

            var response = new InventoryCountDetailsResponse
            {
                Id = count.Id,
                Date = count.CountDate,
                Notes = count.Notes,
                StoreName = count.Store.Name,
                Status = count.Status.ToString()
            };

            foreach (var item in count.Items)
            {
                var diff = item.Difference;

                response.Items.Add(new InventoryCountItemResponse
                {
                    ItemId = item.ItemId,
                    ItemName = item.Item.Name,

                    SystemQuantity = item.SystemQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Difference = diff,

                    HasIssue = diff != 0,
                    StatusLabel = diff == 0
                        ? "سليم"
                        : diff > 0
                            ? "زيادة"
                            : "عجز"
                });

                if (diff > 0)
                    response.TotalSurplus += diff;

                if (diff < 0)
                    response.TotalShortage += Math.Abs(diff);
            }

            return ApiResponse<InventoryCountDetailsResponse>
                .Success(AppErrors.Success, response);
        }


        public async Task<ApiResponse<string>> ExecuteStockCountAsync( InventoryStockCountRequest request, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var storeRepo = _unitOfWork.Repository<Store>();
                var itemRepo = _unitOfWork.Repository<Item>();
                var batchRepo = _unitOfWork.Repository<ItemBatch>();
                var countRepo = _unitOfWork.Repository<InventoryCount>();
                var restrictionRepo = _unitOfWork.Repository<DailyRestriction>();

                var store = await storeRepo.GetByIdAsync(request.StoreId, cancellationToken);
                if (store == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound, "المخزن غير موجود");

                var inventoryCount = new InventoryCount
                {
                    StoreId = store.Id,
                    Notes = request.Notes,
                    Status = InventoryCountStatus.Draft,
                    CountDate = DateTime.Now
                };

                await countRepo.AddAsync(inventoryCount, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                decimal totalSurplusValue = 0m;
                decimal totalShortageValue = 0m;

                foreach (var line in request.Items)
                {
                    var item = await itemRepo.GetByIdAsync(line.ItemId, cancellationToken);
                    if (item == null)
                        throw new Exception($"الصنف غير موجود (ID: {line.ItemId})");

                    var systemQty = await batchRepo.Query(b =>
                            b.StoreId == store.Id &&
                            b.ItemId == item.Id)
                        .SumAsync(b => b.RemainingQuantity, cancellationToken);

                    var countItem = new InventoryCountItem
                    {
                        InventoryCountId = inventoryCount.Id,
                        ItemId = item.Id,
                        SystemQuantity = systemQty,
                        ActualQuantity = line.ActualQuantity
                    };

                    inventoryCount.Items.Add(countItem);

                    var diff = countItem.Difference;

                    if (diff == 0)
                        continue;

                    if (diff < 0)
                    {
                        var shortageQty = Math.Abs(diff);

                        var batches = await batchRepo.Query(b =>
                                b.StoreId == store.Id &&
                                b.ItemId == item.Id &&
                                b.RemainingQuantity > 0)
                            .OrderBy(b => b.ProductionDate)
                            .ToListAsync(cancellationToken);

                        var remaining = shortageQty;

                        foreach (var batch in batches)
                        {
                            if (remaining == 0) break;

                            var deduct = Math.Min(batch.RemainingQuantity, remaining);
                            batch.RemainingQuantity -= deduct;
                            remaining -= deduct;

                            batchRepo.Update(batch);
                        }

                        if (remaining > 0)
                            throw new Exception($"كمية العجز أكبر من المتاح للصنف {item.Name}");

                        totalShortageValue += shortageQty * item.AverageCost;
                    }
                    else
                    {
                        var surplusQty = diff;

                        await batchRepo.AddAsync(new ItemBatch
                        {
                            ItemId = item.Id,
                            StoreId = store.Id,
                            BatchNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}-{item.Id}",
                            Quantity = surplusQty,
                            RemainingQuantity = surplusQty,
                            UnitCost = item.AverageCost,
                            IsOpeningBalance = false
                        }, cancellationToken);

                        totalSurplusValue += surplusQty * item.AverageCost;
                    }

                    item.CurrentBalance = (long)await batchRepo.Query(b =>
                            b.StoreId == store.Id &&
                            b.ItemId == item.Id)
                        .SumAsync(b => b.RemainingQuantity, cancellationToken);

                    itemRepo.Update(item);
                }

                if (totalShortageValue > 0 || totalSurplusValue > 0)
                {
                    var restriction = new DailyRestriction
                    {
                        RestrictionNumber =
                            await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                        RestrictionDate = DateTime.Now,
                        AccountingGuidance = AccountingGuidances.Stores,
                        RestrictionType = RestrictionTypes.DoubleEntry,
                        Description = $"قيد تسوية جرد مخزن {store.Name}",
                        IsFromTransaction = true,
                        Details = new List<DailyRestrictionDetail>()
                    };

                    if (totalShortageValue > 0)
                    {
                        restriction.Details.Add(new DailyRestrictionDetail
                        {
                            AccountId = 74, // TODO
                            Debit = totalShortageValue,
                            Credit = 0,
                            From = store.Name,
                            To = "فروق جرد عجز"
                        });

                        restriction.Details.Add(new DailyRestrictionDetail
                        {
                            AccountId = store.AccountId,
                            Debit = 0,
                            Credit = totalShortageValue,
                            From = store.Name,
                            To = "فروق جرد عجز"
                        });
                    }

                    if (totalSurplusValue > 0)
                    {
                        restriction.Details.Add(new DailyRestrictionDetail
                        {
                            AccountId = store.AccountId,
                            Debit = totalSurplusValue,
                            Credit = 0,
                            From = "فروق جرد زيادة",
                            To = store.Name
                        });

                        restriction.Details.Add(new DailyRestrictionDetail
                        {
                            AccountId = 73,
                            Debit = 0,
                            Credit = totalSurplusValue,
                            From = "فروق جرد زيادة",
                            To = store.Name
                        });
                    }

                    await restrictionRepo.AddAsync(restriction, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    inventoryCount.DailyRestrictionId = restriction.Id;
                }

                inventoryCount.Status = InventoryCountStatus.Approved;
                countRepo.Update(inventoryCount);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success, "تم تنفيذ الجرد وإنشاء القيد بنجاح");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, ex.Message);
            }
        }

    }
}