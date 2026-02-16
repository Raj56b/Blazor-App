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
        public async Task<bool> RecordCheckInAsync(int eventId, string email, string name, string company)
        {
            try
            {
                // Validate inputs
                if (eventId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Invalid event ID");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    System.Diagnostics.Debug.WriteLine("❌ Email is required");
                    return false;
                }

                // Check if event exists
                var allEvents = await _eventService.GetAllEventsAsync();
                var eventExists = allEvents.Any(e => e.Id == eventId);

                if (!eventExists)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Event {eventId} not found");
                    return false;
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
                    return false;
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

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error recording check-in: {ex.Message}");
                return false;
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
        public async Task<List<(int EventId, int CheckedIn, int Registered, double Rate)>> 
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

                return summary.OrderByDescending(s => s.Item4).ToList();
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
