using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Qlabs.Models.Enums;
using Qlabs.Repositories.Interface;

namespace Qlabs.Services.Implementation
{
    /// <summary>
    /// Coordinates deferred beacon logouts on tab unload so page refreshes (same tabId)
    /// cancel the pending logout, while actual tab closes commit the logout after a short grace period.
    /// </summary>
    public class PendingBeaconLogoutService
    {
        private static readonly TimeSpan GracePeriod = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan RetentionAfterCommit = TimeSpan.FromSeconds(30);

        private sealed class PendingEntry
        {
            public object SyncRoot { get; } = new object();
            public CancellationTokenSource Cts { get; } = new CancellationTokenSource();
            public DateTime RequestedAtUtc { get; init; }
            public LogoutType LogoutType { get; init; }
            public bool Cancelled { get; set; }
            public int? ClosedLogId { get; set; }
        }

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ConcurrentDictionary<string, PendingEntry> _entries = new();

        public PendingBeaconLogoutService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        private static string BuildKey(int userId, string tabId) => $"{userId}:{tabId}";

        public void ScheduleLogout(int userId, string tabId, LogoutType logoutType)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(tabId))
                return;

            var key = BuildKey(userId, tabId.Trim());
            var entry = new PendingEntry
            {
                RequestedAtUtc = DateTime.UtcNow,
                LogoutType = logoutType
            };

            _entries.AddOrUpdate(
                key,
                entry,
                (_, existing) =>
                {
                    lock (existing.SyncRoot)
                    {
                        existing.Cancelled = true;
                        existing.Cts.Cancel();
                    }
                    return entry;
                });

            _ = ExecuteDeferredLogoutAsync(key, userId, entry);
        }

        private async Task ExecuteDeferredLogoutAsync(string key, int userId, PendingEntry entry)
        {
            try
            {
                await Task.Delay(GracePeriod, entry.Cts.Token);

                lock (entry.SyncRoot)
                {
                    if (entry.Cancelled)
                        return;
                }

                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ILoginHistoryRepository>();

                var activeSession = await repo.GetActiveSessionOnOrBeforeAsync(userId, entry.RequestedAtUtc);
                if (activeSession != null)
                {
                    lock (entry.SyncRoot)
                    {
                        if (entry.Cancelled)
                            return;
                    }

                    activeSession.LogoutDateTime = entry.RequestedAtUtc;
                    activeSession.LogoutType = entry.LogoutType;

                    var updateResult = await repo.UpdateAsync(activeSession);
                    if (updateResult.IsSuccess)
                    {
                        bool cancelledDuringSave;
                        lock (entry.SyncRoot)
                        {
                            entry.ClosedLogId = activeSession.LoginHistoryId;
                            cancelledDuringSave = entry.Cancelled;
                        }

                        if (cancelledDuringSave)
                        {
                            activeSession.LogoutDateTime = null;
                            activeSession.LogoutType = null;
                            await repo.UpdateAsync(activeSession);
                        }
                    }
                }

                // Keep entry briefly in case a slow refresh checks back in right after grace period
                await Task.Delay(RetentionAfterCommit, entry.Cts.Token);
            }
            catch (OperationCanceledException)
            {
                // Cancelled because the same tab refreshed or user logged out explicitly
            }
            catch
            {
                // Best-effort background cleanup
            }
            finally
            {
                _entries.TryRemove(new KeyValuePair<string, PendingEntry>(key, entry));
                entry.Cts.Dispose();
            }
        }

        public async Task CancelOrRestoreLogoutAsync(int userId, string tabId)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(tabId))
                return;

            var key = BuildKey(userId, tabId.Trim());
            if (!_entries.TryRemove(key, out var entry))
                return;

            int? closedLogIdToRestore;
            DateTime requestedAtUtc;

            lock (entry.SyncRoot)
            {
                entry.Cancelled = true;
                entry.Cts.Cancel();
                closedLogIdToRestore = entry.ClosedLogId;
                requestedAtUtc = entry.RequestedAtUtc;
            }

            if (closedLogIdToRestore.HasValue)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<ILoginHistoryRepository>();
                    var log = await repo.GetByIdAsync(closedLogIdToRestore.Value);
                    if (log != null && log.LogoutDateTime == requestedAtUtc)
                    {
                        log.LogoutDateTime = null;
                        log.LogoutType = null;
                        await repo.UpdateAsync(log);
                    }
                }
                catch
                {
                    // Ignore restore failures
                }
            }
        }

        public void CancelAllPendingForUser(int userId)
        {
            if (userId <= 0)
                return;

            var prefix = $"{userId}:";
            foreach (var kvp in _entries)
            {
                if (kvp.Key.StartsWith(prefix, StringComparison.Ordinal) && _entries.TryRemove(kvp.Key, out var entry))
                {
                    lock (entry.SyncRoot)
                    {
                        entry.Cancelled = true;
                        entry.Cts.Cancel();
                    }
                }
            }
        }
    }
}
