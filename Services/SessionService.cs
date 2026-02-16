using EventEase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventEase.Services
{
    /// <summary>
    /// Service for managing user sessions
    /// </summary>
    public class SessionService
    {
        // In-memory session storage (will be persisted in browser localStorage)
        private SessionState _currentSession = new SessionState();

        // Events for notifying UI of state changes
        public event Action OnSessionChanged;
        public event Action OnUserLoggedIn;
        public event Action OnUserLoggedOut;

        /// <summary>
        /// Creates a new user session from registration data
        /// </summary>
        public Task<SessionUser> CreateSessionAsync(UserRegistration registration)
        {
            try
            {
                if (registration == null)
                {
                    System.Diagnostics.Debug.WriteLine("Cannot create session: registration is null");
                    return Task.FromResult<SessionUser>(null);
                }

                // Validate registration data
                if (!registration.IsValid())
                {
                    System.Diagnostics.Debug.WriteLine("Cannot create session: registration invalid");
                    return Task.FromResult<SessionUser>(null);
                }

                // Create user from registration
                var user = SessionUser.FromRegistration(registration);

                // Create session state
                _currentSession = new SessionState
                {
                    CurrentUser = user,
                    IsAuthenticated = true,
                    SessionStartTime = DateTime.UtcNow,
                    SessionExpiryTime = DateTime.UtcNow.AddMinutes(SessionState.SESSION_TIMEOUT_MINUTES)
                };

                System.Diagnostics.Debug.WriteLine($"✅ Session created for user: {user.FullName}");

                // Notify subscribers
                OnUserLoggedIn?.Invoke();
                OnSessionChanged?.Invoke();

                return Task.FromResult(user);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error creating session: {ex.Message}");
                return Task.FromResult<SessionUser>(null);
            }
        }

        /// <summary>
        /// Gets the currently logged-in user
        /// </summary>
        public Task<SessionUser> GetCurrentUserAsync()
        {
            try
            {
                // Check if session is valid
                if (!IsValidSession())
                {
                    System.Diagnostics.Debug.WriteLine("Session invalid or expired");
                    ClearSession();
                    return Task.FromResult<SessionUser>(null);
                }

                // Update last activity
                UpdateLastActivityTime();

                return Task.FromResult(_currentSession.CurrentUser);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting current user: {ex.Message}");
                return Task.FromResult<SessionUser>(null);
            }
        }

        /// <summary>
        /// Tracks event registration for the current user
        /// </summary>
        public Task<bool> TrackEventRegistrationAsync(int eventId)
        {
            try
            {
                if (_currentSession?.CurrentUser == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No active session for registration tracking");
                    return Task.FromResult(false);
                }

                // Prevent duplicate registrations
                if (_currentSession.CurrentUser.RegisteredEventIds.Contains(eventId))
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User already registered for event {eventId}");
                    return Task.FromResult(false);
                }

                // Check capacity (basic check)
                if (_currentSession.CurrentUser.RegisteredEventIds.Count >= 10)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ User has reached registration limit");
                    return Task.FromResult(false);
                }

                // Add registration
                _currentSession.CurrentUser.RegisteredEventIds.Add(eventId);
                UpdateLastActivityTime();

                System.Diagnostics.Debug.WriteLine($"✅ Registered user for event {eventId}");

                OnSessionChanged?.Invoke();

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error tracking registration: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Gets all events registered by the current user
        /// </summary>
        public Task<List<int>> GetUserRegistrationsAsync()
        {
            try
            {
                if (_currentSession?.CurrentUser == null)
                {
                    System.Diagnostics.Debug.WriteLine("No active session");
                    return Task.FromResult(new List<int>());
                }

                return Task.FromResult(new List<int>(_currentSession.CurrentUser.RegisteredEventIds));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting registrations: {ex.Message}");
                return Task.FromResult(new List<int>());
            }
        }

        /// <summary>
        /// Checks if user is registered for specific event
        /// </summary>
        public Task<bool> IsUserRegisteredAsync(int eventId)
        {
            if (_currentSession?.CurrentUser == null)
                return Task.FromResult(false);

            return Task.FromResult(_currentSession.CurrentUser.RegisteredEventIds.Contains(eventId));
        }

        /// <summary>
        /// Checks if current session is valid
        /// </summary>
        public Task<bool> IsSessionValidAsync()
        {
            return Task.FromResult(IsValidSession());
        }

        /// <summary>
        /// Gets session expiry time
        /// </summary>
        public Task<DateTime> GetSessionExpiryAsync()
        {
            if (_currentSession?.IsAuthenticated == true)
                return Task.FromResult(_currentSession.SessionExpiryTime);

            return Task.FromResult(DateTime.MinValue);
        }

        /// <summary>
        /// Gets remaining session time
        /// </summary>
        public Task<TimeSpan> GetRemainingSessionTimeAsync()
        {
            if (!IsValidSession())
                return Task.FromResult(TimeSpan.Zero);

            return Task.FromResult(_currentSession.GetRemainingTime());
        }

        /// <summary>
        /// Clears the current user session
        /// </summary>
        public Task ClearSessionAsync()
        {
            return Task.Run(() => ClearSession());
        }

        // ============================================
        // Private Helper Methods
        // ============================================

        /// <summary>
        /// Validates if session is active and not expired
        /// </summary>
        private bool IsValidSession()
        {
            if (_currentSession?.IsAuthenticated != true)
                return false;

            if (_currentSession.CurrentUser == null)
                return false;

            // Check timeout
            if (_currentSession.IsExpired)
            {
                System.Diagnostics.Debug.WriteLine("⏰ Session expired");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Updates last activity time and extends session
        /// </summary>
        private void UpdateLastActivityTime()
        {
            if (_currentSession?.CurrentUser == null)
                return;

            _currentSession.CurrentUser.LastActivityTime = DateTime.UtcNow;
            // Extend session expiry time with each activity
            _currentSession.SessionExpiryTime = DateTime.UtcNow
                .AddMinutes(SessionState.SESSION_TIMEOUT_MINUTES);
        }

        /// <summary>
        /// Clears session state
        /// </summary>
        private void ClearSession()
        {
            var wasAuthenticated = _currentSession?.IsAuthenticated == true;

            _currentSession = new SessionState
            {
                IsAuthenticated = false,
                CurrentUser = null
            };

            if (wasAuthenticated)
            {
                System.Diagnostics.Debug.WriteLine("🔓 Session cleared");
                OnUserLoggedOut?.Invoke();
            }

            OnSessionChanged?.Invoke();
        }
    }
}
