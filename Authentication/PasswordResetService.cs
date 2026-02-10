using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace App.Authentication
{
    public class PasswordResetService
    {
        private readonly ILogger<PasswordResetService> _logger;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public PasswordResetService(
            ILogger<PasswordResetService> logger,
            IEmailService emailService,
            ISmsService smsService)
        {
            _logger = logger;
            _emailService = emailService;
            _smsService = smsService;
        }

        public async Task<bool> InitiatePasswordResetAsync(string email, string mobileNumber)
        {
            try
            {
                var otp = GenerateOtp();

                if (!string.IsNullOrEmpty(email))
                {
                    await _emailService.SendEmailAsync(email, "Password Reset OTP", $"Your OTP is: {otp}");
                }

                if (!string.IsNullOrEmpty(mobileNumber))
                {
                    await _smsService.SendSmsAsync(mobileNumber, $"Your OTP is: {otp}");
                }

                _logger.LogInformation("Password reset OTP sent successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset OTP.");
                return false;
            }
        }

        public async Task<bool> VerifyOtpAndResetPasswordAsync(string providedOtp, string actualOtp, string newPassword)
        {
            if (providedOtp == actualOtp)
            {
                // Logic to reset the password goes here
                _logger.LogInformation("Password reset successful.");
                return true;
            }

            _logger.LogWarning("Password reset failed: OTP verification failed.");
            return false;
        }

        private string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}