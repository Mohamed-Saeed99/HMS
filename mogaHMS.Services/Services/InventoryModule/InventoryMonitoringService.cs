using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaHMS.Domain.Interfaces.Inventory;
using mogaHMS.Domain.Interfaces.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.InventoryModule
{
    public class InventoryMonitoringService(
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager,
        ILogger<InventoryMonitoringService> logger) : IInventoryMonitoringService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly INotificationService _notificationService = notificationService;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly ILogger<InventoryMonitoringService> _logger = logger;

        public async Task CheckAllItemsExpiryAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var warningDays = 30;

                var batches = await _unitOfWork.Repository<ItemBatch>()
                    .Query(x =>
                        x.ExpiryDate != null &&
                        !x.IsDeleted &&
                        x.RemainingQuantity > 0 &&
                        x.Item.HasExpiryDate)
                    .Include(x => x.Item)
                    .ToListAsync(cancellationToken);

                if (!batches.Any())
                {
                    _logger.LogInformation("No batches with expiry dates found for checking.");
                    return;
                }

                IList<ApplicationUser>? allUsers = null;

                try
                {
                    allUsers = await _userManager.Users
                        .Where(u => u.IsActive)
                        .ToListAsync(cancellationToken);

                    _logger.LogInformation("Found {UserCount} active users for expiry notifications", allUsers?.Count ?? 0);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load all users for expiry notifications");
                    return;
                }

                if (allUsers == null || !allUsers.Any())
                {
                    _logger.LogWarning("No active users found for expiry notifications.");
                    return;
                }

                foreach (var batch in batches)
                {
                    if (!batch.ExpiryDate.HasValue) continue;

                    double? daysLeft = batch.ExpiryDate.HasValue
                        ? (batch.ExpiryDate.Value - DateTime.UtcNow).TotalDays
                        : null;

                    if (daysLeft > warningDays) continue;

                    string message;
                    string notificationType;

                    if (daysLeft <= 0)
                    {
                        message = $"⏰ انتهت الصلاحية\n• الصنف: {batch.Item.Name}\n• الدفعة: {batch.BatchNumber}\n• تاريخ الانتهاء: {batch.ExpiryDate:dd/MM/yyyy}\n• الكمية المتبقية: {batch.RemainingQuantity}";
                        notificationType = "Inventory.ItemBatchExpired";
                    }
                    else
                    {
                        message = $"⚠️ صلاحية قريبة\n• الصنف: {batch.Item.Name}\n• الدفعة: {batch.BatchNumber}\n• تاريخ الانتهاء: {batch.ExpiryDate:dd/MM/yyyy}\n• متبقي: {daysLeft:N0} يوم\n• الكمية المتبقية: {batch.RemainingQuantity}";
                        notificationType = "Inventory.ItemBatchNearExpiry";
                    }

                    var url = $"/system-settings/items/{batch.ItemId}";

                    var tasks = allUsers.Select(user =>
                        _notificationService.CreateNotificationAsync(
                            user.Id,
                            message,
                            notificationType,
                            url,
                            cancellationToken));

                    await Task.WhenAll(tasks);
                    _logger.LogInformation("Expiry alert sent to {UserCount} users for batch {BatchNumber}", allUsers.Count, batch.BatchNumber);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking expiry dates for item batches.");
            }
        }

        public async Task CheckItemStockAsync(int itemId, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _unitOfWork.Repository<Item>()
                    .Query(x => x.Id == itemId && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (item == null)
                {
                    _logger.LogWarning("Item with id {ItemId} not found while checking stock", itemId);
                    return;
                }

                var orderLimit = item.OrderLimit;
                var warningThreshold = orderLimit + (orderLimit * 0.1); // 10% above reorder level

                if (item.CurrentBalance <= warningThreshold)
                {
                    string message;
                    string notificationType;

                    if (item.CurrentBalance <= orderLimit)
                    {
                        message = $"📦 وصل لحد إعادة الطلب\n• الصنف: {item.Name}\n• الرصيد الحالي: {item.CurrentBalance}\n• حد إعادة الطلب: {orderLimit}\n• الحالة: وصل للحد الأدنى";
                        notificationType = "Inventory.ReorderLevelReached";
                    }
                    else
                    {
                        message = $"📦 يقترب من حد الطلب\n• الصنف: {item.Name}\n• الرصيد الحالي: {item.CurrentBalance}\n• حد إعادة الطلب: {orderLimit}\n• الحالة: يقترب من الحد الأدنى";
                        notificationType = "Inventory.ApproachingReorderLevel";
                    }

                    var url = $"/system-settings/items/{item.Id}";

                    // ⬇️ التعديل: جلب كل المستخدمين
                    IList<ApplicationUser>? allUsers = null;

                    try
                    {
                        allUsers = await _userManager.Users
                            .Where(u => u.IsActive)
                            .ToListAsync(cancellationToken);

                        _logger.LogInformation("Found {UserCount} active users for stock notifications", allUsers?.Count ?? 0);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to load all users for stock notification");
                        return;
                    }

                    if (allUsers == null || !allUsers.Any())
                    {
                        _logger.LogWarning("No active users found for stock alert. ItemId: {ItemId}", itemId);
                        return;
                    }

                    // Send notifications to all users
                    var notificationTasks = allUsers.Select(async user =>
                    {
                        try
                        {
                            var result = await _notificationService.CreateNotificationAsync(
                                user.Id,
                                message,
                                notificationType,
                                url,
                                cancellationToken
                            );

                            if (!result.IsSuccess)
                            {
                                _logger.LogWarning(
                                    "Failed to send stock notification to user {UserId} for item {ItemId}. Error: {Error}",
                                    user.Id, itemId, result.Message);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "Error sending stock notification to user {UserId} for item {ItemId}",
                                user.Id, itemId);
                        }
                    });

                    await Task.WhenAll(notificationTasks);

                    _logger.LogInformation(
                        "Stock alert sent to {UserCount} users for item {ItemId}. Current Balance: {CurrentBalance}, Reorder Level: {ReorderLevel}",
                        allUsers.Count, itemId, item.CurrentBalance, orderLimit);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking stock for item {ItemId}", itemId);
            }
        }
    }

}
