using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.Inventory
{
    public interface IInventoryMonitoringService
    {
        // check stock and expiryDate for an item.
        Task CheckItemStockAsync(int itemId, CancellationToken cancellationToken = default);
        Task CheckAllItemsExpiryAsync(CancellationToken cancellationToken = default);
    }
}
