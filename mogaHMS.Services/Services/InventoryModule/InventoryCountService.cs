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

        public async Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync(int storeId, CancellationToken cancellationToken = default)
        {
            var items = await (
                from item in _unitOfWork.Repository<Item>().Query()
                join batch in _unitOfWork.Repository<ItemBatch>().Query(b => b.StoreId == storeId)
                    on item.Id equals batch.ItemId into batches
                from batch in batches.DefaultIfEmpty()
                group batch by new { item.Id, item.Name } into g
                select new StockSheetItemResponse
                {
                    ItemId = g.Key.Id,
                    ItemName = g.Key.Name,
                    SystemQuantity = g.Sum(x => x != null ? x.RemainingQuantity : 0)
                }
            )
            .OrderBy(x => x.ItemName)
            .ToListAsync(cancellationToken);

            return ApiResponse<List<StockSheetItemResponse>>
                .Success(AppErrors.Success, items);
        }


        public async Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync(CancellationToken cancellationToken = default)
        {
            var counts = await _unitOfWork.Repository<InventoryCount>()
                .Query()
                .Include(c => c.Store)
                .Include(c => c.Items)
                .OrderByDescending(c => c.CountDate)
                .Select(c => new InventoryCountResponse
                {
                    Id = c.Id,
                    Date = c.CountDate,
                    Description = c.Notes,
                    StoreName = c.Store.Name,

                    TotalDebit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Debit ?? 0)
                        : 0,

                    TotalCredit = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details.Sum(d => d.Credit ?? 0)
                        : 0,

                    ShortageValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 74)
                            .Sum(d => d.Debit ?? 0)
                        : 0,

                    SurplusValue = c.DailyRestrictionId != null
                        ? c.DailyRestriction.Details
                            .Where(d => d.AccountId == 73)
                            .Sum(d => d.Credit ?? 0)
                        : 0
                })
                .ToListAsync(cancellationToken);

            return ApiResponse<List<InventoryCountResponse>>
                .Success(AppErrors.Success, counts);
        }


        public async Task<ApiResponse<string>> ExecuteStockCountAsync(int inventoryCountId, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var countRepo = _unitOfWork.Repository<InventoryCount>();
                var batchRepo = _unitOfWork.Repository<ItemBatch>();
                var itemRepo = _unitOfWork.Repository<Item>();
                var restrictionRepo = _unitOfWork.Repository<DailyRestriction>();
                var storeRepo = _unitOfWork.Repository<Store>();

                var count = await countRepo
                    .Query(c => c.Id == inventoryCountId)
                    .Include(c => c.Items)
                    .Include(c => c.Store)
                    .FirstOrDefaultAsync(cancellationToken);

                if (count == null)
                    throw new Exception("الجرد غير موجود");

                if (count.Status == InventoryCountStatus.Approved)
                    throw new Exception("تم اعتماد الجرد مسبقًا");

                var store = count.Store;

                decimal totalShortageValue = 0m;
                decimal totalSurplusValue = 0m;

                foreach (var line in count.Items)
                {
                    var item = await itemRepo.GetByIdAsync(line.ItemId, cancellationToken);
                    if (item == null)
                        throw new Exception($"الصنف غير موجود (ID: {line.ItemId})");

                    var difference = line.Difference;
                    if (difference == 0)
                        continue;

                    if (difference < 0)
                    {
                        var shortageQty = Math.Abs(difference);

                        var batches = await batchRepo
                            .Query(b =>
                                b.ItemId == line.ItemId &&
                                b.StoreId == store.Id &&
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
                            throw new Exception("كمية العجز أكبر من المخزون المتاح");

                        totalShortageValue += shortageQty * item.AverageCost;
                    }
                    else
                    {
                        var surplusQty = difference;

                        await batchRepo.AddAsync(new ItemBatch
                        {
                            ItemId = item.Id,
                            StoreId = store.Id,
                            BatchNumber = $"INV-{DateTime.Now:yyyyMMdd}-{item.Id}",
                            Quantity = surplusQty,
                            RemainingQuantity = surplusQty,
                            UnitCost = item.AverageCost,
                            IsOpeningBalance = false
                        }, cancellationToken);

                        totalSurplusValue += surplusQty * item.AverageCost;
                    }

                    item.CurrentBalance = (long)await batchRepo
                        .Query(b => b.ItemId == item.Id && b.StoreId == store.Id)
                        .SumAsync(b => b.RemainingQuantity, cancellationToken);

                    itemRepo.Update(item);
                }

                if (totalShortageValue == 0 && totalSurplusValue == 0)
                {
                    count.Status = InventoryCountStatus.Approved;
                    countRepo.Update(count);

                    await _unitOfWork.CompleteAsync(cancellationToken);
                    await _unitOfWork.CommitTransactionAsync(cancellationToken);

                    return ApiResponse<string>.Success(AppErrors.Success);
                }

                var restriction = new DailyRestriction
                {
                    RestrictionNumber =
                        await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = DateTime.Now,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Stores,
                    Description = $"قيد تسوية جرد مخزن {store.Name}",
                    IsFromTransaction = true,
                    Details = new List<DailyRestrictionDetail>()
                };

                if (totalShortageValue > 0)
                {
                    restriction.Details.Add(new DailyRestrictionDetail
                    {
                        AccountId = 74,
                        Debit = totalShortageValue
                    });

                    restriction.Details.Add(new DailyRestrictionDetail
                    {
                        AccountId = store.AccountId,
                        Credit = totalShortageValue
                    });
                }

                if (totalSurplusValue > 0)
                {
                    restriction.Details.Add(new DailyRestrictionDetail
                    {
                        AccountId = store.AccountId,
                        Debit = totalSurplusValue
                    });

                    restriction.Details.Add(new DailyRestrictionDetail
                    {
                        AccountId = 73,
                        Credit = totalSurplusValue
                    });
                }

                await restrictionRepo.AddAsync(restriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                count.DailyRestrictionId = restriction.Id;
                count.Status = InventoryCountStatus.Approved;

                countRepo.Update(count);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, ex.Message);
            }
        }

    }
}