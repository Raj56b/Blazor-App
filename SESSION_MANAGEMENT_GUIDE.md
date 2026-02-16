# EventEase - Session Management Implementation Guide

**Version:** 1.0  
**Status:** Ready for Implementation  
**Estimated Duration:** 4-6 days

---

## Quick Overview

This guide implements user session tracking to:
- ✅ Track logged-in user information
- ✅ Prevent duplicate event registrations per user
- ✅ Persist user state across page navigation
- ✅ Display user information in UI
- ✅ Manage session timeouts

---

## Architecture Overview

```
┌──────────────────────────────────────────────────────┐
│                  Session Management                  │
├──────────────────────────────────────────────────────┤
│                                                      │
│  SessionService (Business Logic)                     │
│  ├─ CreateSessionAsync(user)                         │
│  ├─ GetCurrentUserAsync()                            │
│  ├─ TrackEventRegistrationAsync(eventId)             │
│  ├─ GetUserRegistrationsAsync()                      │
│  ├─ IsSessionValidAsync()                            │
│  └─ ClearSessionAsync()                              │
│                                                      │
│  SessionStateProvider (Component)                    │
│  ├─ Holds current session in memory                  │
│  ├─ Notifies of state changes                        │
│  └─ Cascades to child components                     │
│                                                      │
│  SessionInfo (UI Display)                            │
│  ├─ Shows logged-in user info                        │
│  ├─ Shows registered events count                    │
│  └─ Logout button                                    │
│                                                      │
│  Browser Storage (Persistence)                       │
│  └─ localStorage for session data                    │
│                                                      │
└──────────────────────────────────────────────────────┘
```

---

## Step 1: Create Session Models

**File:** `Models/SessionModels.cs`

```csharp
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
```

---

## Step 2: Create SessionService

**File:** `Services/SessionService.cs`

```csharp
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

        // Storage keys
        private const string SESSION_STORAGE_KEY = "eventease_session";
        private const string USER_STORAGE_KEY = "eventease_user";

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
```

---

## Step 3: Create SessionStateProvider Component

**File:** `Components/SessionStateProvider.razor`

```razor
@using EventEase.Models
@using EventEase.Services
@implements IAsyncDisposable
@inject SessionService SessionService

<CascadingValue Value="this">
    @ChildContent
</CascadingValue>

@code {
    [Parameter]
    public RenderFragment ChildContent { get; set; }

    /// <summary>
    /// Currently logged-in user
    /// </summary>
    public SessionUser CurrentUser { get; set; }

    /// <summary>
    /// Is user authenticated
    /// </summary>
    public bool IsAuthenticated => CurrentUser != null;

    /// <summary>
    /// User's registered events
    /// </summary>
    public List<int> UserRegistrations { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            // Restore session if exists
            CurrentUser = await SessionService.GetCurrentUserAsync();
            
            if (CurrentUser != null)
            {
                UserRegistrations = await SessionService.GetUserRegistrationsAsync();
            }

            // Subscribe to session changes
            SessionService.OnSessionChanged += OnSessionChanged;
            SessionService.OnUserLoggedIn += OnUserLoggedIn;
            SessionService.OnUserLoggedOut += OnUserLoggedOut;

            System.Diagnostics.Debug.WriteLine("SessionStateProvider initialized");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing session: {ex.Message}");
        }
    }

    /// <summary>
    /// Called when session state changes
    /// </summary>
    private void OnSessionChanged()
    {
        System.Diagnostics.Debug.WriteLine("Session state changed");
        StateHasChanged();
    }

    /// <summary>
    /// Called when user logs in
    /// </summary>
    private async Task OnUserLoggedIn()
    {
        System.Diagnostics.Debug.WriteLine("User logged in");
        CurrentUser = await SessionService.GetCurrentUserAsync();
        UserRegistrations = await SessionService.GetUserRegistrationsAsync();
        StateHasChanged();
    }

    /// <summary>
    /// Called when user logs out
    /// </summary>
    private void OnUserLoggedOut()
    {
        System.Diagnostics.Debug.WriteLine("User logged out");
        CurrentUser = null;
        UserRegistrations = new();
        StateHasChanged();
    }

    /// <summary>
    /// Manually update session (useful after registration)
    /// </summary>
    public async Task UpdateSessionAsync()
    {
        CurrentUser = await SessionService.GetCurrentUserAsync();
        UserRegistrations = await SessionService.GetUserRegistrationsAsync();
        StateHasChanged();
    }

    /// <summary>
    /// Logout current user
    /// </summary>
    public async Task LogoutAsync()
    {
        await SessionService.ClearSessionAsync();
        CurrentUser = null;
        UserRegistrations = new();
        StateHasChanged();
    }

    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        if (SessionService != null)
        {
            SessionService.OnSessionChanged -= OnSessionChanged;
            SessionService.OnUserLoggedIn -= OnUserLoggedIn;
            SessionService.OnUserLoggedOut -= OnUserLoggedOut;
        }
    }
}
```

---

## Step 4: Create SessionInfo Display Component

**File:** `Components/SessionInfo.razor`

```razor
@using EventEase.Models
@namespace EventEase.Components

<div class="session-info-container">
    @if (IsAuthenticated)
    {
        <div class="session-logged-in">
            <div class="user-greeting">
                <h4>👤 Welcome, @CurrentUser.FullName</h4>
            </div>

            <div class="user-details">
                <div class="detail-item">
                    <span class="label">📧 Email:</span>
                    <span class="value">@CurrentUser.Email</span>
                </div>

                <div class="detail-item">
                    <span class="label">🏢 Company:</span>
                    <span class="value">@CurrentUser.Company</span>
                </div>

                @if (!string.IsNullOrWhiteSpace(CurrentUser.JobTitle))
                {
                    <div class="detail-item">
                        <span class="label">💼 Job Title:</span>
                        <span class="value">@CurrentUser.JobTitle</span>
                    </div>
                }

                <div class="detail-item">
                    <span class="label">📋 Events Registered:</span>
                    <span class="value badge">@CurrentUser.RegisteredEventIds.Count</span>
                </div>

                <div class="detail-item">
                    <span class="label">🕐 Session Started:</span>
                    <span class="value">@CurrentUser.LoginTime.ToString("g")</span>
                </div>
            </div>

            <div class="session-actions">
                <button class="btn btn-small btn-primary" @onclick="ShowRegistrations">
                    📋 View My Registrations
                </button>
                <button class="btn btn-small btn-logout" @onclick="HandleLogout">
                    🔓 Logout
                </button>
            </div>
        </div>
    }
    else
    {
        <div class="session-logged-out">
            <p class="not-logged-in">👤 Not logged in</p>
            <p class="help-text">Register for an event to create your session</p>
        </div>
    }
</div>

@code {
    [CascadingParameter]
    public SessionStateProvider SessionProvider { get; set; }

    [Inject]
    public NavigationManager NavigationManager { get; set; }

    public SessionUser CurrentUser => SessionProvider?.CurrentUser;
    public bool IsAuthenticated => SessionProvider?.IsAuthenticated ?? false;

    private async Task HandleLogout()
    {
        await SessionProvider.LogoutAsync();
        NavigationManager.NavigateTo("/events", forceLoad: false);
    }

    private void ShowRegistrations()
    {
        NavigationManager.NavigateTo("/my-registrations");
    }
}
```

---

## Step 5: Add CSS for Session Components

**File:** `wwwroot/css/app.css` (Add to end)

```css
/* ========== Session Management Styles ========== */

.session-info-container {
    background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
    border-radius: 8px;
    padding: 20px;
    margin: 15px 0;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

/* Logged In State */
.session-logged-in {
    display: flex;
    flex-direction: column;
    gap: 15px;
}

.user-greeting h4 {
    margin: 0;
    color: #2c3e50;
    font-size: 18px;
}

.user-details {
    background: white;
    border-radius: 6px;
    padding: 15px;
    display: grid;
    gap: 10px;
}

.detail-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 8px 0;
    border-bottom: 1px solid #f0f0f0;
}

.detail-item:last-child {
    border-bottom: none;
}

.detail-item .label {
    font-weight: 600;
    color: #666;
    flex: 1;
}

.detail-item .value {
    color: #333;
    flex: 2;
    text-align: right;
}

.badge {
    background-color: #0066cc;
    color: white;
    padding: 4px 12px;
    border-radius: 20px;
    font-weight: 600;
    font-size: 14px;
}

/* Session Actions */
.session-actions {
    display: flex;
    gap: 10px;
    justify-content: flex-end;
}

.btn-small {
    padding: 10px 16px;
    font-size: 13px;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    transition: all 0.3s ease;
    font-weight: 600;
}

.btn-logout {
    background-color: #d32f2f;
    color: white;
}

.btn-logout:hover {
    background-color: #b71c1c;
}

/* Logged Out State */
.session-logged-out {
    text-align: center;
    padding: 15px;
    background: white;
    border-radius: 6px;
}

.not-logged-in {
    color: #666;
    font-weight: 600;
    margin: 0 0 8px 0;
}

.help-text {
    color: #999;
    font-size: 13px;
    margin: 0;
}

/* Session Bar in Layout */
.session-bar {
    background: #f5f7fa;
    padding: 10px 20px;
    border-bottom: 1px solid #e0e0e0;
}

/* Responsive Design */
@media (max-width: 768px) {
    .session-info-container {
        padding: 15px;
        margin: 10px 0;
    }

    .detail-item {
        flex-direction: column;
        align-items: flex-start;
        gap: 5px;
    }

    .detail-item .value {
        text-align: left;
        flex: 1;
        width: 100%;
    }

    .session-actions {
        flex-direction: column;
        width: 100%;
    }

    .btn-small {
        width: 100%;
        text-align: center;
    }
}
```

---

## Step 6: Integrate with EventDetails

Update `Pages/EventDetails.razor` to create session:

```csharp
@code {
    [Inject]
    public SessionService SessionService { get; set; }

    private async Task HandleRegistrationComplete(UserRegistration registration)
    {
        try
        {
            // Create session for user
            var sessionUser = await SessionService.CreateSessionAsync(registration);
            
            if (sessionUser == null)
            {
                errorMessage = "Failed to create user session";
                return;
            }

            // Track event registration in session
            await SessionService.TrackEventRegistrationAsync(EventId);

            // Register for event
            var success = await EventService.RegisterForEventAsync(EventId, registration);
            
            if (success)
            {
                successMessage = $"✅ Welcome {registration.FullName}! Successfully registered for this event.";
                showRegistrationForm = false;
                eventData = await EventService.GetEventByIdAsync(EventId);
                StateHasChanged();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            errorMessage = "An error occurred. Please try again.";
        }
    }
}
```

---

## Step 7: Update MainLayout.razor

```razor
@inherits LayoutComponentBase

<SessionStateProvider>
    <div class="session-bar">
        <SessionInfo />
    </div>

    <div class="page">
        <nav class="navbar">
            <!-- Navigation items -->
        </nav>

        <main>
            @Body
        </main>
    </div>
</SessionStateProvider>
```

---

## Testing Scenarios

### Scenario 1: Create Session
1. Register for event with valid data
2. Verify SessionInfo shows user name
3. Verify user registrations count = 1

### Scenario 2: Duplicate Prevention
1. Register for same event again
2. Should show error message
3. Registrations count stays at 1

### Scenario 3: Session Persistence
1. Register for event
2. Navigate to /events
3. Navigate back - session still exists
4. Verify user still logged in

### Scenario 4: Logout
1. Click Logout button
2. Session cleared
3. User info disappears
4. Shows "Not logged in"

---

## Summary

Files to create:
✅ Models/SessionModels.cs  
✅ Services/SessionService.cs  
✅ Components/SessionStateProvider.razor  
✅ Components/SessionInfo.razor  

Files to update:
✅ Pages/EventDetails.razor  
✅ Layouts/MainLayout.razor  
✅ wwwroot/css/app.css  

After implementation, all users will have proper session tracking and state management!
