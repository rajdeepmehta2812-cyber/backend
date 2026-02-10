using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace App.Authentication
{
    public class MultiFactorAuthenticationService
    {
        private readonly ILogger<MultiFactorAuthenticationService> _logger;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public MultiFactorAuthenticationService(
            ILogger<MultiFactorAuthenticationService> logger,
            IEmailService emailService,
            ISmsService smsService)
        {
            _logger = logger;
            _emailService = emailService;
            _smsService = smsService;
        }

        public async Task<bool> SendOtpAsync(string email, string mobileNumber)
        {
            try
            {
                var emailOtp = GenerateOtp();
                var smsOtp = GenerateOtp();

                await _emailService.SendEmailAsync(email, "Your OTP", $"Your OTP is: {emailOtp}");
                await _smsService.SendSmsAsync(mobileNumber, $"Your OTP is: {smsOtp}");

                _logger.LogInformation("OTP sent successfully to email and mobile.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send OTP.");
                return false;
            }
        }

        private string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<bool> VerifyOtpAsync(string emailOtp, string smsOtp, string providedEmailOtp, string providedSmsOtp)
        {
            if (emailOtp == providedEmailOtp && smsOtp == providedSmsOtp)
            {
                _logger.LogInformation("OTP verification successful.");
                return true;
            }

            _logger.LogWarning("OTP verification failed.");
            return false;
        }
    }
}