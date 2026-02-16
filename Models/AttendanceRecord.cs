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
