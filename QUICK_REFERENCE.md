# EventEase - Quick Reference Guide

## Routing Map

```
┌─────────────────────────────────────────────────────────┐
│                   EventEase Application                 │
│                   Main Navigation Layout                │
│  🏠 Home | 📋 Events | ✅ My Registrations              │
└─────────────────────────────────────────────────────────┘
                           │
        ┌──────────────────┼──────────────────┬────────────┐
        │                  │                  │            │
        ▼                  ▼                  ▼            ▼
   / (Index)        /events               /my-            /event-
   Home Page      Events List         registrations    details/{id}
                                                      Event Details
                      │                    │              │
                      └────────┬───────────┘              │
                               │                          │
                               └──────────────┬───────────┘
                                              │
                                    Register for Event
                                    (Updates EventService)
```

## Data Binding Patterns Used

### 1. String Interpolation (Property Binding)
```razor
<!-- Display event name -->
<h3>@Event.Name</h3>

<!-- Display formatted date -->
<span>@Event.Date.ToString("dddd, MMMM dd, yyyy - h:mm tt")</span>

<!-- Display location -->
<p>@Event.Location</p>
```

### 2. Conditional Rendering
```razor
@if (Event.Capacity > Event.RegisteredCount)
{
    <span style="color: green;">✅ Available</span>
}
else
{
    <span style="color: red;">❌ Event Full</span>
}
```

### 3. Collection Iteration
```razor
@foreach (var @event in events)
{
    <EventCard Event="@event" 
               OnViewDetails="@HandleViewDetails" 
               OnRegister="@HandleRegister" />
}
```

### 4. Event Callbacks
```razor
<!-- In EventCard.razor -->
<button @onclick="@(() => OnViewDetails?.Invoke(Event.Id))">
    View Details
</button>

<!-- In Parent Component -->
<EventCard OnViewDetails="@HandleViewDetails" />

@code {
    private void HandleViewDetails(int eventId)
    {
        NavigationManager.NavigateTo($"/event-details/{eventId}");
    }
}
```

### 5. Parameter Binding
```razor
<!-- In EventDetails.razor -->
@page "/event-details/{EventId:int}"

@code {
    [Parameter]
    public int EventId { get; set; }
}
```

### 6. Null-Coalescing in Templates
```razor
@if (@event != null)
{
    <h2>@event.Name</h2>
}
else
{
    <p>Loading...</p>
}
```

## Component Data Flow

### EventCard Component
```
Parent (Events.razor)
        │
        ├─ Event: @Model
        │   └─ @event object passed to EventCard
        │
        ├─ OnViewDetails callback
        │   └─ EventId passed back to parent
        │
        └─ OnRegister callback
            └─ EventId passed back to parent
```

### Page Lifecycle
```
OnInitializedAsync()
        │
        ├─ Call EventService.GetAllEventsAsync()
        │
        ├─ Set events list
        │
        └─ StateHasChanged() if needed
```

## Key Data Models

### Event Object Structure
```csharp
@{
    var eventObject = new {
        Id = 1,                           // int
        Name = "Tech Conference",         // string
        Date = DateTime.Now.AddDays(5),  // DateTime
        Location = "Singapore",           // string
        Description = "...",              // string
        Capacity = 500,                   // int
        RegisteredCount = 324,            // int
        Category = "Technology"           // string
    };
}
```

## Service Method Signatures

```csharp
// Get all events
Task<List<Event>> GetAllEventsAsync()

// Get specific event by ID
Task<Event?> GetEventByIdAsync(int id)

// Register user for an event
Task<bool> RegisterForEventAsync(int eventId)
```

## Navigation Methods

### Using NavigationManager
```csharp
@inject NavigationManager NavigationManager

// Navigate to page
NavigationManager.NavigateTo("/events");

// Navigate with parameter
NavigationManager.NavigateTo($"/event-details/{eventId}");

// Navigate with query string
NavigationManager.NavigateTo($"/events?category={category}");
```

### Using NavLink Component
```razor
<NavLink href="/">Home</NavLink>
<NavLink href="/events">Events</NavLink>
<NavLink href="/my-registrations">My Registrations</NavLink>
```

## State Management

### Component State
```csharp
@code {
    private List<Event> events;           // Private state
    private string successMessage = "";   // Message state
    
    protected override async Task OnInitializedAsync()
    {
        events = await EventService.GetAllEventsAsync();
        // StateHasChanged() is called automatically
    }
    
    private async Task UpdateState()
    {
        events = await EventService.GetAllEventsAsync();
        StateHasChanged();  // Trigger re-render
    }
}
```

## Event Handling

### Button Click with Parameter
```razor
<button @onclick="@((e) => HandleClick(eventId))">Click</button>

@code {
    private void HandleClick(int id) { }
}
```

### Button Click with Method Reference
```razor
<button @onclick="HandleClick">Click</button>

@code {
    private void HandleClick() { }
}
```

### Asynchronous Click Handler
```razor
<button @onclick="RegisterAsync">Register</button>

@code {
    private async Task RegisterAsync()
    {
        await EventService.RegisterForEventAsync(eventId);
        StateHasChanged();
    }
}
```

## Best Practices

✅ Always use `@` prefix for code blocks in Razor
✅ Use `?.Invoke()` for optional event callbacks
✅ Call `StateHasChanged()` after updating state outside of event handlers
✅ Use async/await for service calls
✅ Nullcheck before accessing object properties
✅ Use proper formatting for DateTime display
✅ Provide meaningful error messages to users
✅ Use EventCallback<T> for component communication

## Testing the Application

### Test Scenarios

1. **Home Page**
   - Navigate to `/`
   - Verify featured events are displayed
   - Click "View All Events" button

2. **Events List**
   - Navigate to `/events`
   - Verify all 5 mock events are displayed
   - Verify event card shows Name, Date, Location, Category, Capacity

3. **Event Details**
   - Click "View Details" on an event
   - Verify full event information is displayed
   - Verify "Register Now" button appears for available events

4. **Registration**
   - Click "Register Now" on an available event
   - Verify success message appears
   - Verify capacity count increases by 1
   - Verify button changes to "Event Full" when capacity reached

5. **Navigation**
   - Test all navbar links
   - Test back buttons
   - Verify URL changes match route definitions

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Component not rendering | Check @page directive, verify route parameter names |
| Data not displaying | Verify EventService is registered in Program.cs, check @inject statements |
| Navigation not working | Verify NavigationManager.NavigateTo() paths match @page routes |
| Styling not applied | Check css file is linked in index.html, clear browser cache |
| Click handlers not firing | Verify @onclick syntax, check component state is correct |
