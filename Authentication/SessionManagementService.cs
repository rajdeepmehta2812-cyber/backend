using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

namespace App.Authentication
{
    public class SessionManagementService
    {
        private readonly ILogger<SessionManagementService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionManagementService(
            ILogger<SessionManagementService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public void StartSession()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetString("SessionStartTime", DateTime.UtcNow.ToString());
                _logger.LogInformation("Session started.");
            }
        }

        public void EndSession()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.Clear();
                _logger.LogInformation("Session ended.");
            }
        }

        public void CheckSessionTimeout(TimeSpan timeoutDuration)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                var sessionStartTimeString = session.GetString("SessionStartTime");
                if (DateTime.TryParse(sessionStartTimeString, out var sessionStartTime))
                {
                    if (DateTime.UtcNow - sessionStartTime > timeoutDuration)
                    {
                        EndSession();
                        _logger.LogInformation("Session timed out.");
                    }
                }
            }
        }
    }
}