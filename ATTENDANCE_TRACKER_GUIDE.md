# EventEase - Attendance Tracker Implementation Guide

**Version:** 1.0  
**Status:** Ready for Implementation  
**Estimated Duration:** 3-4 days

---

## Quick Overview

This guide implements event attendance tracking to:
- ✅ Record check-ins for registered attendees
- ✅ Track actual vs registered participants
- ✅ Display attendance statistics (check-in rate, no-shows)
- ✅ Generate attendance reports
- ✅ Provide real-time attendance dashboard

---

## Architecture Overview

```
┌──────────────────────────────────────────────────────┐
│              Attendance Tracking System               │
├──────────────────────────────────────────────────────┤
│                                                      │
│  AttendanceService (Business Logic)                  │
│  ├─ RecordCheckInAsync(eventId, userId)             │
│  ├─ GetEventAttendanceAsync(eventId)                 │
│  ├─ GetAttendanceStatsAsync(eventId)                 │
│  ├─ GenerateReportAsync(eventId)                     │
│  └─ VerifyCheckInAsync(eventId, email)               │
│                                                      │
│  AttendanceRecord (Data Model)                       │
│  ├─ EventId                                          │
│  ├─ UserEmail                                        │
│  ├─ CheckInTime                                      │
│  ├─ IsNoShow                                         │
│  └─ Duration (hours attended)                        │
│                                                      │
│  AttendanceTracker (UI Component)                    │
│  ├─ Quick check-in form                              │
│  ├─ Attendance summary cards                         │
│  ├─ Real-time counter                                │
│  └─ Statistics display                               │
│                                                      │
│  AttendanceDashboard (Page)                          │
│  ├─ Event overview with stats                        │
│  ├─ Attendance list                                  │
│  ├─ No-show tracking                                 │
│  └─ Download report button                           │
│                                                      │
└──────────────────────────────────────────────────────┘
```

---

## Step 1: Create Attendance Models

**File:** `Models/AttendanceRecord.cs`

```csharp
using System;
using System.Collections.Generic;

namespace EventEase.Models
{
    /// <summary>
    /// Represents an individual attendance record for an event
    /// </summary>
    public class AttendanceRecord
    {
        /// <summary>
        /// Unique record ID
        /// </summary>
        public string RecordId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// ID of the event being attended
        /// </summary>
        public int EventId { get; set; }

        /// <summary>
        /// Email of the attendee (for identification)
        /// </summary>
        public string UserEmail { get; set; }

        /// <summary>
        /// Full name of the attendee
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Company of the attendee
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// When the attendee checked in
        /// </summary>
        public DateTime CheckInTime { get; set; }

        /// <summary>
        /// When the attendee checked out (optional)
        /// </summary>
        public DateTime? CheckOutTime { get; set; }

        /// <summary>
        /// Is this an attendee who registered but didn't show up
        /// </summary>
        public bool IsNoShow { get; set; }

        /// <summary>
        /// Duration of attendance in hours
        /// </summary>
        public double GetDurationHours()
        {
            if (CheckOutTime == null)
                return 0;

            return (CheckOutTime.Value - CheckInTime).TotalHours;
        }

        /// <summary>
        /// Formatted check-in time
        /// </summary>
        public string GetFormattedCheckInTime()
            => CheckInTime.ToString("h:mm tt");

        /// <summary>
        /// Get attendance status
        /// </summary>
        public string GetStatus()
        {
            if (IsNoShow)
                return "No Show";
            return CheckOutTime.HasValue ? "Checked Out" : "Checked In";
        }
    }

    /// <summary>
    /// Attendance statistics for an event
    /// </summary>
    public class AttendanceStats
    {
        /// <summary>
        /// Total registered participants
        /// </summary>
        public int TotalRegistered { get; set; }

        /// <summary>
        /// Total who checked in
        /// </summary>
        public int TotalCheckedIn { get; set; }

        /// <summary>
        /// Total no-shows
        /// </summary>
        public int NoShowCount { get; set; }

        /// <summary>
        /// Check-in rate percentage
        /// </summary>
        public double CheckInRate
        {
            get
            {
                if (TotalRegistered == 0)
                    return 0;
                return (TotalCheckedIn / (double)TotalRegistered) * 100;
            }
        }

        /// <summary>
        /// No-show rate percentage
        /// </summary>
        public double NoShowRate
        {
            get
            {
                if (TotalRegistered == 0)
                    return 0;
                return (NoShowCount / (double)TotalRegistered) * 100;
            }
        }

        /// <summary>
        /// Average attendance duration
        /// </summary>
        public double AverageDurationHours { get; set; }

        /// <summary>
        /// Get formatted check-in rate
        /// </summary>
        public string GetFormattedCheckInRate()
            => $"{CheckInRate:F1}%";

        /// <summary>
        /// Get formatted no-show rate
        /// </summary>
        public string GetFormattedNoShowRate()
            => $"{NoShowRate:F1}%";
    }

    /// <summary>
    /// Attendance report for an event
    /// </summary>
    public class AttendanceReport
    {
        /// <summary>
        /// Report generation date
        /// </summary>
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Event details
        /// </summary>
        public int EventId { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }

        /// <summary>
        /// Statistics
        /// </summary>
        public AttendanceStats Stats { get; set; }

        /// <summary>
        /// Individual attendance records
        /// </summary>
        public List<AttendanceRecord> Records { get; set; } = new();

        /// <summary>
        /// Generate CSV export
        /// </summary>
        public string ToCSV()
        {
            var csv = $"Attendance Report - {EventName}\n";
            csv += $"Generated: {GeneratedAt:yyyy-MM-dd HH:mm:ss}\n";
            csv += $"Check-in Rate: {Stats.GetFormattedCheckInRate()}\n";
            csv += $"No-Show Rate: {Stats.GetFormattedNoShowRate()}\n\n";
            csv += "Email,Name,Company,Check-in Time,Status\n";

            foreach (var record in Records)
            {
                csv += $"{record.UserEmail},{record.UserName},{record.Company}," +
                       $"{record.GetFormattedCheckInTime()},{record.GetStatus()}\n";
            }

            return csv;
        }
    }
}
```

---

## Step 2: Create AttendanceService

**File:** `Services/AttendanceService.cs`

```csharp
using EventEase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventEase.Services
{
    /// <summary>
    /// Service for managing event attendance
    /// </summary>
    public class AttendanceService
    {
        // In-memory storage of attendance records
        private Dictionary<int, List<AttendanceRecord>> _attendanceRecords 
            = new Dictionary<int, List<AttendanceRecord>>();

        // Events for notifying UI of state changes
        public event Action OnAttendanceChanged;

        // Inject event service to validate event existence
        private readonly EventService _eventService;

        public AttendanceService(EventService eventService)
        {
            _eventService = eventService ?? throw new ArgumentNullException(nameof(eventService));
            InitializeSampleData();
        }

        /// <summary>
        /// Record a check-in for an attendee
        /// </summary>
        public Task<bool> RecordCheckInAsync(int eventId, string email, string name, string company)
        {
            try
            {
                // Validate inputs
                if (eventId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Invalid event ID");
                    return Task.FromResult(false);
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    System.Diagnostics.Debug.WriteLine("❌ Email is required");
                    return Task.FromResult(false);
                }

                // Check if event exists
                var eventExists = _eventService.GetAllEventsAsync().Result
                    .Any(e => e.Id == eventId);

                if (!eventExists)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Event {eventId} not found");
                    return Task.FromResult(false);
                }

                // Initialize event attendance list if needed
                if (!_attendanceRecords.ContainsKey(eventId))
                {
                    _attendanceRecords[eventId] = new List<AttendanceRecord>();
                }

                // Check if already checked in
                var existingRecord = _attendanceRecords[eventId]
                    .FirstOrDefault(r => r.UserEmail == email && !r.CheckOutTime.HasValue);

                if (existingRecord != null)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ User {email} already checked in");
                    return Task.FromResult(false);
                }

                // Create new attendance record
                var record = new AttendanceRecord
                {
                    EventId = eventId,
                    UserEmail = email,
                    UserName = name ?? "Unknown",
                    Company = company ?? "Unknown",
                    CheckInTime = DateTime.UtcNow,
                    IsNoShow = false
                };

                _attendanceRecords[eventId].Add(record);

                System.Diagnostics.Debug.WriteLine($"✅ Check-in recorded for {email} at event {eventId}");

                OnAttendanceChanged?.Invoke();

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error recording check-in: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Record a check-out for an attendee
        /// </summary>
        public Task<bool> RecordCheckOutAsync(int eventId, string email)
        {
            try
            {
                if (eventId <= 0 || string.IsNullOrWhiteSpace(email))
                    return Task.FromResult(false);

                if (!_attendanceRecords.ContainsKey(eventId))
                    return Task.FromResult(false);

                var record = _attendanceRecords[eventId]
                    .FirstOrDefault(r => r.UserEmail == email && !r.CheckOutTime.HasValue);

                if (record == null)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ No active check-in found for {email}");
                    return Task.FromResult(false);
                }

                record.CheckOutTime = DateTime.UtcNow;

                System.Diagnostics.Debug.WriteLine($"✅ Check-out recorded for {email}");

                OnAttendanceChanged?.Invoke();

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error recording check-out: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Get all attendance records for an event
        /// </summary>
        public Task<List<AttendanceRecord>> GetEventAttendanceAsync(int eventId)
        {
            try
            {
                if (!_attendanceRecords.ContainsKey(eventId))
                    return Task.FromResult(new List<AttendanceRecord>());

                return Task.FromResult(new List<AttendanceRecord>(_attendanceRecords[eventId]));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting attendance: {ex.Message}");
                return Task.FromResult(new List<AttendanceRecord>());
            }
        }

        /// <summary>
        /// Get attendance statistics for an event
        /// </summary>
        public async Task<AttendanceStats> GetAttendanceStatsAsync(int eventId)
        {
            try
            {
                var records = await GetEventAttendanceAsync(eventId);
                var eventData = await _eventService.GetEventByIdAsync(eventId);

                if (eventData == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Event {eventId} not found");
                    return null;
                }

                var checkedInCount = records.Count(r => !r.IsNoShow);
                var noShowCount = records.Count(r => r.IsNoShow);
                var avgDuration = records
                    .Where(r => r.CheckOutTime.HasValue)
                    .Average(r => r.GetDurationHours());

                return new AttendanceStats
                {
                    TotalRegistered = eventData.RegisteredCount,
                    TotalCheckedIn = checkedInCount,
                    NoShowCount = noShowCount,
                    AverageDurationHours = double.IsNaN(avgDuration) ? 0 : avgDuration
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error calculating stats: {ex.Message}");
                return new AttendanceStats();
            }
        }

        /// <summary>
        /// Generate attendance report
        /// </summary>
        public async Task<AttendanceReport> GenerateReportAsync(int eventId)
        {
            try
            {
                var records = await GetEventAttendanceAsync(eventId);
                var stats = await GetAttendanceStatsAsync(eventId);
                var eventData = await _eventService.GetEventByIdAsync(eventId);

                if (eventData == null)
                    return null;

                return new AttendanceReport
                {
                    EventId = eventId,
                    EventName = eventData.Name,
                    EventDate = eventData.Date,
                    Stats = stats,
                    Records = records.OrderByDescending(r => r.CheckInTime).ToList()
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating report: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Mark attendee as no-show
        /// </summary>
        public Task<bool> MarkAsNoShowAsync(int eventId, string email)
        {
            try
            {
                if (!_attendanceRecords.ContainsKey(eventId))
                {
                    _attendanceRecords[eventId] = new List<AttendanceRecord>();
                }

                // Add no-show record
                var record = new AttendanceRecord
                {
                    EventId = eventId,
                    UserEmail = email,
                    UserName = email,
                    IsNoShow = true,
                    CheckInTime = DateTime.UtcNow
                };

                _attendanceRecords[eventId].Add(record);

                System.Diagnostics.Debug.WriteLine($"✅ Marked {email} as no-show for event {eventId}");

                OnAttendanceChanged?.Invoke();

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error marking no-show: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Get attendance summary for all events
        /// </summary>
        public async Task<List<(int EventId, int CheckedIn, int Registered, double CheckInRate)>> 
            GetAttendanceSummaryAsync()
        {
            try
            {
                var summary = new List<(int, int, int, double)>();
                var allEvents = await _eventService.GetAllEventsAsync();

                foreach (var evt in allEvents)
                {
                    var stats = await GetAttendanceStatsAsync(evt.Id);
                    summary.Add((evt.Id, stats.TotalCheckedIn, stats.TotalRegistered, stats.CheckInRate));
                }

                return summary.OrderByDescending(s => s.CheckInRate).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting summary: {ex.Message}");
                return new List<(int, int, int, double)>();
            }
        }

        // ============================================
        // Sample Data Initialization
        // ============================================

        private void InitializeSampleData()
        {
            // Add sample check-ins for first event
            _attendanceRecords[1] = new List<AttendanceRecord>
            {
                new AttendanceRecord
                {
                    EventId = 1,
                    UserEmail = "john@techcorp.com",
                    UserName = "John Smith",
                    Company = "TechCorp",
                    CheckInTime = DateTime.UtcNow.AddHours(-2),
                    CheckOutTime = DateTime.UtcNow.AddHours(-1),
                    IsNoShow = false
                },
                new AttendanceRecord
                {
                    EventId = 1,
                    UserEmail = "jane@innovate.com",
                    UserName = "Jane Doe",
                    Company = "Innovate Solutions",
                    CheckInTime = DateTime.UtcNow.AddMinutes(-45),
                    IsNoShow = false
                },
                new AttendanceRecord
                {
                    EventId = 1,
                    UserEmail = "bob@enterprise.sg",
                    UserName = "Bob Johnson",
                    Company = "Enterprise Ltd",
                    IsNoShow = true
                }
            };
        }
    }
}
```

---

## Step 3: Create Attendance Tracker Component

**File:** `Components/AttendanceTracker.razor`

```razor
@using EventEase.Models
@using EventEase.Services
@namespace EventEase.Components
@inject AttendanceService AttendanceService

<div class="attendance-tracker-container">
    <div class="tracker-header">
        <h3>📋 Event Check-In</h3>
        <span class="check-in-badge">@checkedInCount / @registeredCount Checked In</span>
    </div>

    @if (isLoading)
    {
        <div class="loading-spinner">
            <p>Loading attendance data...</p>
        </div>
    }
    else
    {
        <div class="check-in-form">
            <div class="form-group">
                <label>Email Address *</label>
                <input type="email" 
                       @bind="checkinEmail" 
                       placeholder="Enter your email"
                       class="form-control" />
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label>Full Name *</label>
                    <input type="text" 
                           @bind="checkinName" 
                           placeholder="Enter your name"
                           class="form-control" />
                </div>

                <div class="form-group">
                    <label>Company *</label>
                    <input type="text" 
                           @bind="checkinCompany" 
                           placeholder="Enter your company"
                           class="form-control" />
                </div>
            </div>

            @if (!string.IsNullOrEmpty(errorMessage))
            {
                <div class="alert alert-error">
                    ❌ @errorMessage
                </div>
            }

            @if (!string.IsNullOrEmpty(successMessage))
            {
                <div class="alert alert-success">
                    ✅ @successMessage
                </div>
            }

            <button @onclick="HandleCheckIn" 
                    class="btn btn-primary"
                    disabled="@isSubmitting">
                @if (isSubmitting)
                {
                    <span>Processing...</span>
                }
                else
                {
                    <span>✓ Check In</span>
                }
            </button>
        </div>

        <div class="attendance-stats">
            <div class="stat-card">
                <div class="stat-value">@checkedInCount</div>
                <div class="stat-label">Checked In</div>
            </div>

            <div class="stat-card">
                <div class="stat-value">@registeredCount</div>
                <div class="stat-label">Registered</div>
            </div>

            <div class="stat-card">
                <div class="stat-value">@checkInRate.ToString("F1")%</div>
                <div class="stat-label">Check-in Rate</div>
            </div>

            <div class="stat-card">
                <div class="stat-value">@noShowCount</div>
                <div class="stat-label">No-shows</div>
            </div>
        </div>

        <div class="recent-checkins">
            <h4>Recent Check-ins</h4>
            @if (attendanceRecords.Count == 0)
            {
                <p class="no-data">No check-ins yet</p>
            }
            else
            {
                <div class="checkin-list">
                    @foreach (var record in attendanceRecords.Take(5))
                    {
                        <div class="checkin-item">
                            <div class="checkin-info">
                                <span class="checkin-name">@record.UserName</span>
                                <span class="checkin-email">@record.UserEmail</span>
                            </div>
                            <div class="checkin-time">
                                @record.GetFormattedCheckInTime()
                            </div>
                        </div>
                    }
                </div>
            }
        </div>
    }
</div>

@code {
    [Parameter]
    public int EventId { get; set; }

    [Inject]
    public EventService EventService { get; set; }

    // Form fields
    private string checkinEmail = "";
    private string checkinName = "";
    private string checkinCompany = "";

    // UI state
    private bool isLoading = true;
    private bool isSubmitting = false;
    private string errorMessage = "";
    private string successMessage = "";

    // Data
    private List<AttendanceRecord> attendanceRecords = new();
    private int checkedInCount = 0;
    private int registeredCount = 0;
    private int noShowCount = 0;
    private double checkInRate = 0;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await LoadAttendanceData();
            AttendanceService.OnAttendanceChanged += OnAttendanceChanged;
            isLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing: {ex.Message}");
            isLoading = false;
        }
    }

    private async Task LoadAttendanceData()
    {
        attendanceRecords = await AttendanceService.GetEventAttendanceAsync(EventId);
        var stats = await AttendanceService.GetAttendanceStatsAsync(EventId);

        if (stats != null)
        {
            checkedInCount = stats.TotalCheckedIn;
            registeredCount = stats.TotalRegistered;
            noShowCount = stats.NoShowCount;
            checkInRate = stats.CheckInRate;
        }
    }

    private async Task HandleCheckIn()
    {
        errorMessage = "";
        successMessage = "";

        // Validation
        if (string.IsNullOrWhiteSpace(checkinEmail))
        {
            errorMessage = "Email is required";
            return;
        }

        if (!checkinEmail.Contains("@"))
        {
            errorMessage = "Please enter a valid email";
            return;
        }

        if (string.IsNullOrWhiteSpace(checkinName))
        {
            errorMessage = "Name is required";
            return;
        }

        if (string.IsNullOrWhiteSpace(checkinCompany))
        {
            errorMessage = "Company is required";
            return;
        }

        isSubmitting = true;

        try
        {
            var success = await AttendanceService.RecordCheckInAsync(
                EventId, 
                checkinEmail, 
                checkinName, 
                checkinCompany
            );

            if (success)
            {
                successMessage = $"✅ Welcome {checkinName}! You have been checked in.";
                checkinEmail = "";
                checkinName = "";
                checkinCompany = "";
                
                await LoadAttendanceData();
                StateHasChanged();
            }
            else
            {
                errorMessage = "Check-in failed. You may already be checked in.";
            }
        }
        catch (Exception ex)
        {
            errorMessage = $"An error occurred: {ex.Message}";
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private async void OnAttendanceChanged()
    {
        await LoadAttendanceData();
        StateHasChanged();
    }

    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        if (AttendanceService != null)
        {
            AttendanceService.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }
}
```

---

## Step 4: Update Program.cs

Add AttendanceService registration:

```csharp
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<AttendanceService>();  // Add this line
```

---

## Step 5: Add CSS Styles

**Add to `wwwroot/css/app.css`:**

```css
/* ========== Attendance Tracker Styles ========== */

.attendance-tracker-container {
    background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
    border-radius: 8px;
    padding: 25px;
    margin: 20px 0;
}

.tracker-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
    padding-bottom: 15px;
    border-bottom: 2px solid rgba(0, 0, 0, 0.1);
}

.tracker-header h3 {
    margin: 0;
    color: #2c3e50;
}

.check-in-badge {
    background: #0066cc;
    color: white;
    padding: 8px 16px;
    border-radius: 20px;
    font-weight: 600;
}

/* Check-in Form */
.check-in-form {
    background: white;
    padding: 20px;
    border-radius: 6px;
    margin-bottom: 20px;
}

.form-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 15px;
}

.form-group {
    display: flex;
    flex-direction: column;
    gap: 5px;
}

.form-group label {
    font-weight: 600;
    color: #333;
    font-size: 14px;
}

.form-group input {
    padding: 10px 12px;
    border: 1px solid #ddd;
    border-radius: 4px;
    font-size: 14px;
    transition: border-color 0.3s;
}

.form-group input:focus {
    outline: none;
    border-color: #0066cc;
    box-shadow: 0 0 0 3px rgba(0, 102, 204, 0.1);
}

/* Alerts */
.alert {
    padding: 12px 16px;
    border-radius: 4px;
    margin: 15px 0;
    font-weight: 600;
}

.alert-error {
    background: #ffebee;
    color: #c62828;
    border-left: 4px solid #c62828;
}

.alert-success {
    background: #e8f5e9;
    color: #2e7d32;
    border-left: 4px solid #2e7d32;
}

/* Stats Grid */
.attendance-stats {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 15px;
    margin: 20px 0;
}

.stat-card {
    background: white;
    padding: 20px;
    border-radius: 6px;
    text-align: center;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
    transition: transform 0.3s;
}

.stat-card:hover {
    transform: translateY(-2px);
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15);
}

.stat-value {
    font-size: 32px;
    font-weight: bold;
    color: #0066cc;
    margin-bottom: 8px;
}

.stat-label {
    color: #666;
    font-size: 12px;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 0.5px;
}

/* Recent Check-ins */
.recent-checkins {
    background: white;
    padding: 20px;
    border-radius: 6px;
}

.recent-checkins h4 {
    margin: 0 0 15px 0;
    color: #2c3e50;
}

.checkin-list {
    display: flex;
    flex-direction: column;
    gap: 10px;
}

.checkin-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 12px;
    background: #f5f5f5;
    border-radius: 4px;
    border-left: 4px solid #4caf50;
}

.checkin-info {
    display: flex;
    flex-direction: column;
    gap: 3px;
}

.checkin-name {
    font-weight: 600;
    color: #333;
}

.checkin-email {
    font-size: 12px;
    color: #999;
}

.checkin-time {
    color: #0066cc;
    font-weight: 600;
}

.no-data {
    text-align: center;
    color: #999;
    padding: 20px;
    font-style: italic;
}

/* Loading Spinner */
.loading-spinner {
    text-align: center;
    padding: 40px;
    color: #666;
}

/* Responsive Design */
@media (max-width: 768px) {
    .tracker-header {
        flex-direction: column;
        gap: 10px;
        align-items: flex-start;
    }

    .form-row {
        grid-template-columns: 1fr;
    }

    .attendance-stats {
        grid-template-columns: repeat(2, 1fr);
    }

    .checkin-item {
        flex-direction: column;
        align-items: flex-start;
        gap: 8px;
    }
}
```

---

## Step 6: Create Attendance Dashboard Page

**File:** `Pages/AttendanceDashboard.razor`

```razor
@page "/attendance-dashboard/{eventid:int}"
@using EventEase.Models
@using EventEase.Services
@inject EventService EventService
@inject AttendanceService AttendanceService
@inject NavigationManager NavigationManager

<div class="page-container">
    <h2>📊 Attendance Dashboard</h2>

    @if (isLoading)
    {
        <div class="loading">Loading dashboard...</div>
    }
    else if (eventNotFound)
    {
        <div class="alert alert-error">
            <h3>Event Not Found</h3>
            <p>The event you're looking for doesn't exist.</p>
            <button class="btn btn-primary" @onclick="NavigateBack">← Back to Events</button>
        </div>
    }
    else
    {
        <div class="dashboard-header">
            <div>
                <h3>@eventData.Name</h3>
                <p>@eventData.Date.ToString("dddd, MMMM dd, yyyy - h:mm tt")</p>
            </div>
            <button class="btn btn-primary" @onclick="DownloadReport">
                📥 Download Report
            </button>
        </div>

        <AttendanceTracker EventId="@eventid" />

        <div class="attendance-records">
            <h3>📋 Attendance Records</h3>
            
            @if (attendanceRecords.Count == 0)
            {
                <p class="no-data">No attendance records yet</p>
            }
            else
            {
                <div class="table-responsive">
                    <table class="attendance-table">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Email</th>
                                <th>Company</th>
                                <th>Check-in Time</th>
                                <th>Status</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach (var record in attendanceRecords)
                            {
                                <tr class="@(record.IsNoShow ? "no-show" : "checked-in")">
                                    <td>@record.UserName</td>
                                    <td>@record.UserEmail</td>
                                    <td>@record.Company</td>
                                    <td>@(record.IsNoShow ? "N/A" : record.GetFormattedCheckInTime())</td>
                                    <td>
                                        <span class="status-badge">@record.GetStatus()</span>
                                    </td>
                                </tr>
                            }
                        </tbody>
                    </table>
                </div>
            }
        </div>
    }
</div>

@code {
    [Parameter]
    public int eventid { get; set; }

    private bool isLoading = true;
    private bool eventNotFound = false;
    private Event eventData;
    private List<AttendanceRecord> attendanceRecords = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            eventData = await EventService.GetEventByIdAsync(eventid);
            
            if (eventData == null)
            {
                eventNotFound = true;
                isLoading = false;
                return;
            }

            attendanceRecords = await AttendanceService.GetEventAttendanceAsync(eventid);
            isLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            isLoading = false;
        }
    }

    private async Task DownloadReport()
    {
        var report = await AttendanceService.GenerateReportAsync(eventid);
        if (report != null)
        {
            var csv = report.ToCSV();
            System.Diagnostics.Debug.WriteLine("Report generated:\n" + csv);
            // In production, use JavaScript interop to download file
        }
    }

    private void NavigateBack()
    {
        NavigationManager.NavigateTo("/events");
    }
}
```

---

## Integration Checklist

- [ ] Create Models/AttendanceRecord.cs
- [ ] Create Services/AttendanceService.cs
- [ ] Create Components/AttendanceTracker.razor
- [ ] Create Pages/AttendanceDashboard.razor
- [ ] Update Program.cs with AttendanceService registration
- [ ] Add CSS styles to wwwroot/css/app.css
- [ ] Add route link in MainLayout.razor
- [ ] Test check-in functionality
- [ ] Test attendance statistics
- [ ] Test report generation

---

## Testing Scenarios

### Scenario 1: Check-in
1. Go to attendance dashboard
2. Enter email, name, company
3. Click "Check In"
4. Verify checked-in count increases
5. Verify success message shows

### Scenario 2: Duplicate Prevention
1. Try checking in with same email
2. Should show error message
3. Count should not increase

### Scenario 3: Statistics
1. Check-in multiple attendees
2. Verify count updates
3. Verify check-in rate calculates correctly

### Scenario 4: Report Generation
1. Click "Download Report"
2. Verify CSV generates correctly
3. Verify all attendees included

---

## Summary

Files to create:
✅ Models/AttendanceRecord.cs  
✅ Services/AttendanceService.cs  
✅ Components/AttendanceTracker.razor  
✅ Pages/AttendanceDashboard.razor  

Files to update:
✅ Program.cs (DI registration)
✅ wwwroot/css/app.css (styling)
✅ Layouts/MainLayout.razor (navigation link)

After implementation, you'll have complete attendance tracking with real-time statistics!
