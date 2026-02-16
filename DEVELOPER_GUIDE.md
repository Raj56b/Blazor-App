# EventEase - Developer Guide & Code Examples

## Component Communication Pattern

### Parent to Child: Property Binding
**Parent Component (Events.razor)**
```razor
@foreach (var @event in events)
{
    <EventCard Event="@event" 
               OnViewDetails="@HandleViewDetails" 
               OnRegister="@HandleRegister" />
}

@code {
    private List<Event> events;

    private void HandleViewDetails(int eventId)
    {
        NavigationManager.NavigateTo($"/event-details/{eventId}");
    }
}
```

**Child Component (EventCard.razor)**
```razor
@code {
    [Parameter]
    public Event Event { get; set; } = new();

    [Parameter]
    public EventCallback<int> OnViewDetails { get; set; }

    [Parameter]
    public EventCallback<int> OnRegister { get; set; }
}
```

## Data Binding Patterns

### 1. One-Way Binding (String Interpolation)
```razor
<!-- Display property value -->
<h3>@Event.Name</h3>
<p>@Event.Location</p>

<!-- Display method result -->
<span>@Event.Date.ToString("yyyy-MM-dd")</span>

<!-- Display object property in expression -->
<div>Registered: @Event.RegisteredCount</div>
```

### 2. Conditional Binding
```razor
<!-- Simple if statement -->
@if (Event.Capacity > Event.RegisteredCount)
{
    <span style="color: green;">Available</span>
}

<!-- If-else -->
@if (@event != null)
{
    <h2>@event.Name</h2>
}
else
{
    <p>Loading...</p>
}

<!-- Ternary operator -->
<div class="status">
    @(@event?.RegisteredCount > 0 ? "Has registrations" : "No registrations")
</div>

<!-- Switch expression -->
@switch (event.Category)
{
    case "Technology":
        <span>Tech Event</span>
        break;
    case "Corporate":
        <span>Corporate Event</span>
        break;
    default:
        <span>General Event</span>
        break;
}
```

### 3. Collection Binding
```razor
<!-- Foreach loop -->
@foreach (var @event in events)
{
    <div>@event.Name</div>
}

<!-- With index -->
@foreach (var @event in events.Select((e, i) => new { Index = i, Event = e }))
{
    <div>@(@event.Index + 1). @event.Event.Name</div>
}

<!-- Where clause -->
@foreach (var @event in events.Where(e => e.Capacity > e.RegisteredCount))
{
    <EventCard Event="@event" />
}

<!-- Order by -->
@foreach (var @event in events.OrderBy(e => e.Date))
{
    <div>@event.Name - @event.Date.ToShortDateString()</div>
}
```

### 4. Event Binding
```razor
<!-- Simple click -->
<button @onclick="HandleClick">Click Me</button>

<!-- Click with lambda -->
<button @onclick="@((e) => HandleClickWithEvent(e))">Click Me</button>

<!-- Click with parameter -->
<button @onclick="@((e) => HandleClickWithId(event.Id))">Details</button>

<!-- Using arrow function with Invoke -->
<button @onclick="@(() => OnViewDetails?.Invoke(Event.Id))">
    View Details
</button>

<!-- Async click handler -->
<button @onclick="RegisterAsync">Register</button>

@code {
    private async Task RegisterAsync()
    {
        await EventService.RegisterForEventAsync(eventId);
        await RefreshEvents();
    }
}
```

### 5. Forms & Input Binding
```razor
<!-- Text input with two-way binding -->
<input @bind="eventName" />
<input @bind="@eventName" />
<input @bind:get="eventName" @bind:set="@((value) => eventName = value)" />

<!-- Input with event on change -->
<input @bind="eventName" @onchange="HandleChange" />

<!-- DateTime input -->
<input type="date" @bind="eventDate" />

<!-- Select dropdown -->
<select @bind="selectedCategory">
    <option value="Technology">Technology</option>
    <option value="Corporate">Corporate</option>
</select>

<!-- Textarea -->
<textarea @bind="description"></textarea>

<!-- Checkbox -->
<input type="checkbox" @bind="agreeToTerms" />

<!-- Radio buttons -->
<input type="radio" name="status" value="available" @bind="selectedStatus" />
<input type="radio" name="status" value="full" @bind="selectedStatus" />
```

## Service Integration Pattern

### Async Service Call
```razor
@page "/events"
@inject EventService EventService

@if (events == null)
{
    <p>Loading...</p>
}
else
{
    @foreach (var @event in events)
    {
        <EventCard Event="@event" />
    }
}

@code {
    private List<Event>? events;

    protected override async Task OnInitializedAsync()
    {
        // Called after component initialized
        events = await EventService.GetAllEventsAsync();
    }
}
```

### Service Registration (Program.cs)
```csharp
builder.Services.AddScoped<EventService>();
// or
builder.Services.AddScoped(sp => new EventService());
```

### Dependency Injection
```razor
@inject EventService EventService
@inject NavigationManager NavigationManager
@inject HttpClient HttpClient

@code {
    // Services automatically available
    private async Task DoSomething()
    {
        var events = await EventService.GetAllEventsAsync();
    }
}
```

## Routing Patterns

### Basic Route
```razor
@page "/"
@page "/home"
<!-- Component matches both / and /home -->
```

### Route with Parameter
```razor
@page "/event-details/{EventId:int}"

@code {
    [Parameter]
    public int EventId { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        // Called when route parameters change
        @event = await EventService.GetEventByIdAsync(EventId);
    }
}
```

### Route with Optional Parameter
```razor
@page "/events"
@page "/events/{category}"

@code {
    [Parameter]
    public string? Category { get; set; }
}
```

### Programmatic Navigation
```csharp
// Navigate to page
NavigationManager.NavigateTo("/events");

// Navigate with parameter
NavigationManager.NavigateTo($"/event-details/{eventId}");

// Navigate with query string
NavigationManager.NavigateTo($"/events?category={category}&page=1");

// Navigate and replace history
NavigationManager.NavigateTo("/home", replace: true);
```

### NavLink Component
```razor
<!-- Auto-active state -->
<NavLink href="/" Match="NavLinkMatch.All">Home</NavLink>
<NavLink href="/events" Match="NavLinkMatch.Prefix">Events</NavLink>

<!-- Active class applied automatically -->
<!-- In CSS -->
.nav-link.active { color: blue; font-weight: bold; }
```

## State Management Patterns

### Component State
```razor
@code {
    private List<Event> events = new();
    private bool isLoading = false;
    private string errorMessage = string.Empty;

    private async Task LoadEvents()
    {
        try
        {
            isLoading = true;
            events = await EventService.GetAllEventsAsync();
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
        finally
        {
            isLoading = false;
        }
    }
}
```

### State Update & Re-render
```csharp
protected override async Task OnInitializedAsync()
{
    // StateHasChanged() called automatically after event handlers
    data = await LoadDataAsync();
}

private async Task UpdateData()
{
    data = await LoadDataAsync();
    // StateHasChanged() called automatically
}

private void ManualStateChange()
{
    // Only call StateHasChanged() when updating state outside event handlers
    data = new List<Event>();
    StateHasChanged();
}
```

## Event Handler Patterns

### Click Handlers
```razor
<!-- No parameter -->
<button @onclick="OnButtonClicked">Click Me</button>

<!-- With event argument -->
<button @onclick="OnButtonClicked">Click Me</button>

<!-- With parameter using lambda -->
<button @onclick="@((e) => OnItemClicked(item.Id))">Click Item</button>

<!-- Async handler -->
<button @onclick="OnRegisterAsync">Register</button>

@code {
    private void OnButtonClicked()
    {
        // Handle click
    }

    private void OnItemClicked(int itemId)
    {
        // Handle item click
    }

    private async Task OnRegisterAsync()
    {
        await EventService.RegisterForEventAsync(eventId);
    }
}
```

### Change Handlers
```razor
<input @onchange="OnTextChanged" />
<select @onchange="OnCategoryChanged">
    <option value="Technology">Technology</option>
    <option value="Corporate">Corporate</option>
</select>

@code {
    private void OnTextChanged(ChangeEventArgs e)
    {
        var newValue = e.Value?.ToString();
    }

    private void OnCategoryChanged(ChangeEventArgs e)
    {
        var selectedCategory = e.Value?.ToString();
    }
}
```

## Lifecycle Hooks

```csharp
@code {
    // Called when component initialized
    protected override void OnInitialized()
    {
        // Synchronous initialization
    }

    // Called when component initialized (async version)
    protected override async Task OnInitializedAsync()
    {
        // Async initialization
        data = await LoadDataAsync();
    }

    // Called when parameters set
    protected override void OnParametersSet()
    {
        // React to parameter changes
    }

    // Called when parameters set (async version)
    protected override async Task OnParametersSetAsync()
    {
        // Async parameter updates
        data = await LoadDataAsync();
    }

    // Called after render
    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            // Only on first render
        }
    }

    // Called after render (async version)
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            // First render initialization
        }
    }

    public void Dispose()
    {
        // Cleanup when component disposed
    }
}
```

## Error Handling Pattern

```razor
@if (isLoading)
{
    <p>Loading events...</p>
}
else if (!string.IsNullOrEmpty(errorMessage))
{
    <div class="error-message">
        <strong>Error:</strong> @errorMessage
        <button @onclick="RetryLoad">Retry</button>
    </div>
}
else if (events == null || events.Count == 0)
{
    <p>No events found.</p>
}
else
{
    @foreach (var @event in events)
    {
        <EventCard Event="@event" />
    }
}

@code {
    private List<Event>? events;
    private bool isLoading = true;
    private string errorMessage = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            isLoading = true;
            errorMessage = string.Empty;
            events = await EventService.GetAllEventsAsync();
        }
        catch (HttpRequestException ex)
        {
            errorMessage = "Failed to load events. Please check your connection.";
        }
        catch (Exception ex)
        {
            errorMessage = "An unexpected error occurred.";
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task RetryLoad()
    {
        await OnInitializedAsync();
    }
}
```

## Validation Pattern

```razor
<form @onsubmit="HandleSubmit">
    <div class="form-group">
        <label for="eventName">Event Name:</label>
        <input id="eventName" @bind="formData.Name" required />
        @if (!string.IsNullOrEmpty(validationErrors.GetValueOrDefault("Name")))
        {
            <span class="error">@validationErrors["Name"]</span>
        }
    </div>

    <button type="submit">Submit</button>
</form>

@code {
    private EventFormData formData = new();
    private Dictionary<string, string> validationErrors = new();

    private void HandleSubmit()
    {
        validationErrors.Clear();

        // Validate
        if (string.IsNullOrWhiteSpace(formData.Name))
            validationErrors["Name"] = "Event name is required";

        if (formData.Date <= DateTime.Now)
            validationErrors["Date"] = "Date must be in the future";

        // Submit if valid
        if (validationErrors.Count == 0)
        {
            // Save event
        }
    }

    private class EventFormData
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now.AddDays(1);
        public string Location { get; set; } = string.Empty;
    }
}
```

## Common Patterns Summary

| Pattern | Use Case | Example |
|---------|----------|---------|
| `@Event.Name` | Display property | Show event title |
| `@if (@event != null)` | Null check | Check before rendering |
| `@foreach (var e in events)` | Iterate collection | List events |
| `@onclick="Method"` | Click handler | Button actions |
| `@bind="property"` | Two-way binding | Form inputs |
| `@inject Service` | Dependency inject | Service access |
| `@page "/route"` | Define route | Page routing |
| `[Parameter]` | Receive parameter | Component props |
| `[Parameter] EventCallback` | Send callback | Component output |
| `StateHasChanged()` | Trigger render | Manual updates |

## Tips & Best Practices

✅ Always null-check before accessing properties
✅ Use `?.` operator for safe navigation
✅ Use `async/await` for async operations
✅ Call `StateHasChanged()` only when needed
✅ Use parameter binding for type safety
✅ Implement error handling and user feedback
✅ Use dependency injection for services
✅ Keep components focused and reusable
✅ Document component parameters
✅ Use meaningful variable and method names
