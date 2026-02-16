# EventEase - Event Management Application

## Overview
EventEase is a Blazor-based web application for managing corporate and social events. It allows users to browse events, view detailed information, and register for events.

## Project Structure

```
EventEase/
├── Components/
│   └── EventCard.razor          # Reusable event card component with data binding
├── Layouts/
│   └── MainLayout.razor         # Main layout with navigation bar
├── Models/
│   └── Event.cs                 # Event data model
├── Pages/
│   ├── Index.razor              # Home page (Route: /)
│   ├── Events.razor             # Events list page (Route: /events)
│   ├── EventDetails.razor       # Event details page (Route: /event-details/{EventId})
│   └── MyRegistrations.razor    # User registrations page (Route: /my-registrations)
├── Services/
│   └── EventService.cs          # Service for event data management
├── wwwroot/
│   ├── index.html               # HTML host page
│   └── css/app.css              # Application styles
├── App.razor                    # Root app component with routing
├── Program.cs                   # Application entry point
├── _Imports.razor               # Global using statements
└── EventEase.csproj             # Project file
```

## Routing Configuration

### Available Routes

| Route | Component | Purpose |
|-------|-----------|---------|
| `/` | `Index.razor` | Home page with introduction and featured events |
| `/events` | `Events.razor` | Browse all available events |
| `/event-details/{EventId}` | `EventDetails.razor` | View detailed information about a specific event |
| `/my-registrations` | `MyRegistrations.razor` | View user's registered events |

### Navigation Flow

```
Home (/events, /my-registrations)
  ↓
Events List (/events)
  ↓
Event Details (/event-details/{id})
  ↓
Registration (via button on event details)
```

## Key Features

### 1. Event Card Component (`EventCard.razor`)
- **Data Binding**: Uses property binding to display event details dynamically
- **Fields**: 
  - Event Name (@Event.Name)
  - Date (@Event.Date - formatted as "dddd, MMMM dd, yyyy - h:mm tt")
  - Location (@Event.Location)
  - Category (@Event.Category)
  - Capacity (@Event.RegisteredCount / @Event.Capacity)
- **Conditional Rendering**: Shows "Available" or "Full" status
- **Event Callbacks**: 
  - `OnViewDetails` - Navigate to event details
  - `OnRegister` - Register for the event

### 2. Event Model
```csharp
public class Event
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; }
    public string Description { get; set; }
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }
    public string Category { get; set; }
}
```

### 3. Event Service (`EventService.cs`)
Provides:
- `GetAllEventsAsync()` - Retrieve all events
- `GetEventByIdAsync(int id)` - Get specific event details
- `RegisterForEventAsync(int eventId)` - Register user for an event

**Mock Data**: Contains 5 sample events with real-world data

### 4. Navigation (`MainLayout.razor`)
- Navigation bar with links:
  - 🏠 Home
  - 📋 Events
  - ✅ My Registrations

## Data Binding Examples

### Property Binding
```razor
<h3>@Event.Name</h3>
<span>@Event.Date.ToString("dddd, MMMM dd, yyyy")</span>
```

### Conditional Rendering
```razor
@if (Event.Capacity > Event.RegisteredCount)
{
    <span>Available</span>
}
else
{
    <span>Full</span>
}
```

### Event Callbacks
```razor
<button @onclick="@(() => OnViewDetails?.Invoke(Event.Id))">
    View Details
</button>
```

### Two-Way Binding (in forms)
```razor
<input @bind="eventName" />
```

## Styling

The application uses a custom CSS file (`wwwroot/css/app.css`) with:
- Responsive design
- Event card styling with hover effects
- Navigation bar styling
- Form styling
- Alert messages (success/error)
- Button styles

Color Scheme:
- Primary: #0066cc (Blue)
- Secondary: #2c3e50 (Dark gray)
- Success: #28a745 (Green)
- Error: #d32f2f (Red)

## Running the Application

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or Visual Studio for Mac

### Build and Run
```bash
dotnet build
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`

## Component Usage Example

```razor
@page "/events"
@inject EventService EventService

@foreach (var @event in events)
{
    <EventCard Event="@event" 
               OnViewDetails="@HandleViewDetails" 
               OnRegister="@HandleRegister" />
}

@code {
    private List<Event> events;

    protected override async Task OnInitializedAsync()
    {
        events = await EventService.GetAllEventsAsync();
    }

    private void HandleViewDetails(int eventId)
    {
        NavigationManager.NavigateTo($"/event-details/{eventId}");
    }
}
```

## Future Enhancements

1. User authentication and authorization
2. Database integration (SQL Server/PostgreSQL)
3. Advanced search and filtering
4. Event creation and management
5. Email notifications
6. User profile management
7. Event ratings and reviews
8. Payment processing for paid events

## Best Practices Implemented

✅ **Component Reusability** - EventCard component can be used in multiple pages
✅ **Separation of Concerns** - Models, Services, Pages, and Components are separate
✅ **Data Binding** - Proper Blazor binding syntax for dynamic content
✅ **Routing** - Clean URL patterns with parameters
✅ **Navigation** - Consistent navigation between pages
✅ **Styling** - Organized CSS for maintainability
✅ **Error Handling** - User feedback for registration success/failure
✅ **Async Operations** - Proper async/await patterns for service calls

## License
MIT License - Educational project for Coursera

## Author
EventEase Development Team
