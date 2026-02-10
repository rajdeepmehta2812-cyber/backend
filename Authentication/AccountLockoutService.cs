using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace App.Authentication
{
    public class AccountLockoutService
    {
        private readonly ILogger<AccountLockoutService> _logger;
        private readonly ConcurrentDictionary<string, int> _failedLoginAttempts;
        private readonly ConcurrentDictionary<string, DateTime> _lockedAccounts;
        private readonly int _maxFailedAttempts;
        private readonly TimeSpan _lockoutDuration;

        public AccountLockoutService(
            ILogger<AccountLockoutService> logger,
            int maxFailedAttempts = 5,
            TimeSpan? lockoutDuration = null)
        {
            _logger = logger;
            _failedLoginAttempts = new ConcurrentDictionary<string, int>();
            _lockedAccounts = new ConcurrentDictionary<string, DateTime>();
            _maxFailedAttempts = maxFailedAttempts;
            _lockoutDuration = lockoutDuration ?? TimeSpan.FromMinutes(15);
        }

        public bool IsAccountLocked(string userId)
        {
            if (_lockedAccounts.TryGetValue(userId, out var lockoutEndTime))
            {
                if (DateTime.UtcNow < lockoutEndTime)
                {
                    _logger.LogWarning($"Account {userId} is locked until {lockoutEndTime}.");
                    return true;
                }

                _lockedAccounts.TryRemove(userId, out _);
            }

            return false;
        }

        public void RegisterFailedLoginAttempt(string userId)
        {
            if (IsAccountLocked(userId)) return;

            var attempts = _failedLoginAttempts.AddOrUpdate(userId, 1, (_, current) => current + 1);

            if (attempts >= _maxFailedAttempts)
            {
                _lockedAccounts[userId] = DateTime.UtcNow.Add(_lockoutDuration);
                _failedLoginAttempts.TryRemove(userId, out _);
                _logger.LogWarning($"Account {userId} has been locked due to repeated failed login attempts.");
            }
        }

        public void ResetFailedLoginAttempts(string userId)
        {
            _failedLoginAttempts.TryRemove(userId, out _);
            _logger.LogInformation($"Failed login attempts for account {userId} have been reset.");
        }
    }
}