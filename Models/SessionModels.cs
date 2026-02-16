using System;
using System.Collections.Generic;

namespace EventEase.Models
{
    /// <summary>
    /// Represents a user session
    /// </summary>
    public class SessionUser
    {
        /// <summary>
        /// Unique session identifier
        /// </summary>
        public string SessionId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// User's email address
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User's full name
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// User's company
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// User's job title (optional)
        /// </summary>
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Phone number for contact
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// When user logged in
        /// </summary>
        public DateTime LoginTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Last activity timestamp
        /// </summary>
        public DateTime LastActivityTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Events registered by this user
        /// </summary>
        public List<int> RegisteredEventIds { get; set; } = new();

        /// <summary>
        /// Is this session currently active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Session creation from UserRegistration
        /// </summary>
        public static SessionUser FromRegistration(UserRegistration registration)
        {
            return new SessionUser
            {
                Email = registration.Email,
                FullName = registration.FullName,
                Company = registration.Company,
                JobTitle = registration.JobTitle,
                Phone = registration.Phone,
                SessionId = Guid.NewGuid().ToString(),
                LoginTime = DateTime.UtcNow,
                LastActivityTime = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Represents the current session state
    /// </summary>
    public class SessionState
    {
        /// <summary>
        /// Currently logged-in user
        /// </summary>
        public SessionUser CurrentUser { get; set; }

        /// <summary>
        /// Is user authenticated
        /// </summary>
        public bool IsAuthenticated { get; set; }

        /// <summary>
        /// Session start time
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// Session expiry time
        /// </summary>
        public DateTime SessionExpiryTime { get; set; }

        /// <summary>
        /// Session timeout in minutes (default: 30 minutes)
        /// </summary>
        public const int SESSION_TIMEOUT_MINUTES = 30;

        /// <summary>
        /// Check if session is expired
        /// </summary>
        public bool IsExpired => DateTime.UtcNow > SessionExpiryTime;

        /// <summary>
        /// Get remaining session time
        /// </summary>
        public TimeSpan GetRemainingTime() 
            => SessionExpiryTime - DateTime.UtcNow;
    }
}
