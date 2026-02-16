using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        // Cache for performance optimization
        private static List<Event>? _eventCache;
        private static DateTime _cacheTime = DateTime.MinValue;
        private const int CACHE_DURATION_SECONDS = 300; // 5 minute cache

        private static List<Event> GetMockEvents()
        {
            return new()
            {
                new Event
                {
                    Id = 1,
                    Name = "Annual Tech Conference 2026",
                    Date = new DateTime(2026, 3, 15, 9, 0, 0),
                    Location = "Singapore Convention Centre",
                    Description = "Join us for the biggest tech conference of the year featuring keynote speeches, workshops, and networking opportunities.",
                    Capacity = 500,
                    RegisteredCount = 324,
                    Category = "Technology"
                },
                new Event
                {
                    Id = 2,
                    Name = "Corporate Team Building",
                    Date = new DateTime(2026, 2, 28, 14, 0, 0),
                    Location = "Marina Bay Sands Resort",
                    Description = "An exciting day of team-building activities and networking for corporate teams.",
                    Capacity = 150,
                    RegisteredCount = 89,
                    Category = "Corporate"
                },
                new Event
                {
                    Id = 3,
                    Name = "Digital Marketing Summit",
                    Date = new DateTime(2026, 4, 10, 10, 0, 0),
                    Location = "Orchard Road Business Hub",
                    Description = "Learn the latest digital marketing strategies and trends from industry experts.",
                    Capacity = 300,
                    RegisteredCount = 156,
                    Category = "Marketing"
                },
                new Event
                {
                    Id = 4,
                    Name = "Startup Networking Mixer",
                    Date = new DateTime(2026, 3, 1, 18, 0, 0),
                    Location = "Robertson Quay",
                    Description = "Connect with fellow entrepreneurs, investors, and startup enthusiasts.",
                    Capacity = 200,
                    RegisteredCount = 127,
                    Category = "Networking"
                },
                new Event
                {
                    Id = 5,
                    Name = "Professional Development Workshop",
                    Date = new DateTime(2026, 2, 22, 9, 30, 0),
                    Location = "CBD Executive Training Centre",
                    Description = "Enhance your professional skills with hands-on workshops led by industry leaders.",
                    Capacity = 100,
                    RegisteredCount = 78,
                    Category = "Professional"
                }
            };
        }

        /// <summary>
        /// Gets all events with caching for performance optimization
        /// </summary>
        public Task<List<Event>> GetAllEventsAsync()
        {
            try
            {
                // Check if cache is valid
                if (_eventCache != null && (DateTime.UtcNow - _cacheTime).TotalSeconds < CACHE_DURATION_SECONDS)
                {
                    return Task.FromResult(new List<Event>(_eventCache)); // Return copy to prevent external modifications
                }

                // Refresh cache
                _eventCache = GetMockEvents();
                _cacheTime = DateTime.UtcNow;
                
                return Task.FromResult(new List<Event>(_eventCache));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllEventsAsync: {ex.Message}");
                return Task.FromResult(new List<Event>());
            }
        }

        /// <summary>
        /// Gets a specific event by ID with validation
        /// </summary>
        public Task<Event?> GetEventByIdAsync(int id)
        {
            try
            {
                // Validate input
                if (id <= 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid event ID: {id}");
                    return Task.FromResult<Event?>(null);
                }

                // Get from cache or load
                var events = GetMockEvents();
                var evt = events.FirstOrDefault(e => e.Id == id);
                
                if (evt != null && !IsValidEvent(evt))
                {
                    System.Diagnostics.Debug.WriteLine($"Event {id} failed validation");
                    return Task.FromResult<Event?>(null);
                }

                return Task.FromResult(evt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetEventByIdAsync: {ex.Message}");
                return Task.FromResult<Event?>(null);
            }
        }

        /// <summary>
        /// Registers user for an event with safety checks
        /// </summary>
        public Task<bool> RegisterForEventAsync(int eventId)
        {
            try
            {
                // Validate input
                if (eventId <= 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Invalid event ID for registration: {eventId}");
                    return Task.FromResult(false);
                }

                var events = GetMockEvents();
                var evt = events.FirstOrDefault(e => e.Id == eventId);
                
                if (evt == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Event {eventId} not found");
                    return Task.FromResult(false);
                }

                // Safety check: ensure RegisteredCount doesn't exceed Capacity
                if (evt.RegisteredCount >= evt.Capacity)
                {
                    System.Diagnostics.Debug.WriteLine($"Event {eventId} is at capacity");
                    return Task.FromResult(false);
                }

                // Prevent overflow
                if (evt.RegisteredCount >= int.MaxValue)
                {
                    System.Diagnostics.Debug.WriteLine($"Event {eventId} registration count at maximum");
                    return Task.FromResult(false);
                }

                evt.RegisteredCount++;
                
                // Validate after increment
                if (!IsValidEvent(evt))
                {
                    evt.RegisteredCount--; // Rollback
                    System.Diagnostics.Debug.WriteLine($"Event validation failed after registration");
                    return Task.FromResult(false);
                }

                // Invalidate cache on data change
                _eventCache = null;

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in RegisterForEventAsync: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Validates event data integrity
        /// </summary>
        private bool IsValidEvent(Event evt)
        {
            if (evt == null) return false;
            if (string.IsNullOrWhiteSpace(evt.Name)) return false;
            if (string.IsNullOrWhiteSpace(evt.Location)) return false;
            if (string.IsNullOrWhiteSpace(evt.Category)) return false;
            if (string.IsNullOrWhiteSpace(evt.Description)) return false;
            if (evt.Id <= 0) return false;
            if (evt.Capacity <= 0) return false;
            if (evt.RegisteredCount < 0) return false;
            if (evt.RegisteredCount > evt.Capacity) return false;
            if (evt.Date == default) return false;

            return true;
        }
    }
}
