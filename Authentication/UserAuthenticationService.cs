using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace App.Authentication
{
    public class UserAuthenticationService
    {
        private readonly ILogger<UserAuthenticationService> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public UserAuthenticationService(
            ILogger<UserAuthenticationService> logger,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> LoginWithEmailAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User not found.");
                return false;
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Login failed: Invalid credentials.");
                return false;
            }

            _logger.LogInformation("User logged in successfully.");
            return true;
        }

        public async Task<bool> LoginWithMobileAsync(string mobileNumber, string password)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == mobileNumber);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User not found.");
                return false;
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Login failed: Invalid credentials.");
                return false;
            }

            _logger.LogInformation("User logged in successfully.");
            return true;
        }
    }
}