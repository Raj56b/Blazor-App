# 🎨 EventEase - Visual Guide & Architecture Diagrams

## 📊 Application Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     EVENTEASE APPLICATION                    │
│                    Blazor WebAssembly SPA                    │
└─────────────────────────────────────────────────────────────┘
                              │
                  ┌───────────┴───────────┐
                  │                       │
            ┌─────▼──────┐        ┌──────▼──────┐
            │   Browser  │        │ .NET Service│
            │   Render   │        │    Layer    │
            └─────┬──────┘        └──────┬──────┘
                  │                      │
        ┌─────────┴──────────┐           │
        │                    │           │
   ┌────▼────────┐  ┌───────▼────────┐  │
   │ Components  │  │ Pages/Routing  │  │
   └─────────────┘  └────────────────┘  │
        │                    │           │
        └─────────┬──────────┘           │
                  │                      │
          ┌───────▼─────────────────────▼────┐
          │      Layout & Navigation Bar      │
          │    (MainLayout.razor)             │
          └───────┬─────────────┬──────┬──────┘
                  │             │      │
        ┌─────────▼──┐  ┌──────▼───┐  │
        │   Home      │  │  Events  │  │
        │  (Index)    │  │  List    │  │
        └─────────────┘  └────┬─────┘  │
                              │        │
                       ┌──────▼──┐     │
                       │ Event   │     │
                       │ Card    │     │
                       │Component│     │
                       └─────────┘     │
                                      │
                    ┌─────────────────▼──────┐
                    │   Event Details        │
                    │   (EventDetails.razor) │
                    └────────────────────────┘
                                      │
                    ┌─────────────────▼──────┐
                    │   My Registrations     │
                    │   (MyRegistrations)    │
                    └────────────────────────┘
```

## 🔄 Data Flow Diagram

```
┌──────────────────────────────────────────────────────────┐
│                  USER INTERACTION                        │
└──────────────────┬───────────────────────────────────────┘
                   │
        ┌──────────▼──────────┐
        │  Navigate to /events │
        │  or click link       │
        └──────────┬───────────┘
                   │
        ┌──────────▼──────────────────┐
        │  Events.razor loads         │
        │  @page "/events"            │
        └──────────┬───────────────────┘
                   │
        ┌──────────▼──────────────────┐
        │  OnInitializedAsync() runs  │
        │  Calls EventService         │
        └──────────┬───────────────────┘
                   │
        ┌──────────▼──────────────────────────┐
        │  EventService.GetAllEventsAsync()   │
        │  Returns List<Event> mock data      │
        └──────────┬───────────────────────────┘
                   │
        ┌──────────▼──────────────────┐
        │  events = await result      │
        │  Component state updated    │
        └──────────┬───────────────────┘
                   │
        ┌──────────▼──────────────────────┐
        │  @foreach (var @event in       │
        │  events) render EventCard      │
        │  Data binding occurs here      │
        └──────────┬───────────────────────┘
                   │
        ┌──────────▼──────────────────┐
        │  EventCard displays:        │
        │  @Event.Name                │
        │  @Event.Date (formatted)    │
        │  @Event.Location            │
        │  @Event.Category            │
        │  @Event.RegisteredCount/@   │
        │  Event.Capacity             │
        └──────────┬───────────────────┘
                   │
        ┌──────────▼──────────────────┐
        │  User clicks button         │
        │  (View Details/Register)    │
        └──────────┬───────────────────┘
                   │
        ├─────────┬┴────────┬─────────┤
        │         │         │         │
    ┌───▼──┐  ┌──▼──┐  ┌──▼──┐  ┌───▼──┐
    │View  │  │Regi│  │Back  │  │Home  │
    │Detai│  │ster│  │      │  │      │
    └──┬──┘  └──┬──┘  └──┬───┘  └──────┘
       │         │        │
    ┌──▼─────────▼───┐    │
    │Navigate to     │    │
    │/event-details/ │    │
    │{id} or /       │    │
    └────────────────┘    │
                          │
                     ┌────▼──────┐
                     │ Page Unload│
                     │Component   │
                     │Cleanup     │
                     └─────────────┘
```

## 🗺️ Routing & Navigation Tree

```
EVENTEASE APPLICATION
├── / (Index.razor - Home)
│   │
│   ├─ 🏠 Home (NavLink)
│   ├─ 📋 Events (NavLink) → /events
│   ├─ ✅ My Registrations (NavLink) → /my-registrations
│   │
│   └─ Links in Content
│       ├─ "View All Events" button → /events
│       ├─ Featured Events → /event-details/{id}
│       └─ Quick Links to Events
│
├── /events (Events.razor - Browse)
│   │
│   ├─ 🏠 Home (NavLink) → /
│   ├─ 📋 Events (NavLink - Active)
│   ├─ ✅ My Registrations (NavLink) → /my-registrations
│   │
│   └─ Content
│       ├─ EventCard Component × 5
│       │   ├─ "View Details" → /event-details/{id}
│       │   └─ "Register Now" → RegisterForEventAsync()
│       │
│       └─ Messages (Success/Error)
│
├── /event-details/{EventId:int} (EventDetails.razor)
│   │
│   ├─ 🏠 Home (NavLink) → /
│   ├─ 📋 Events (NavLink) → /events
│   ├─ ✅ My Registrations (NavLink) → /my-registrations
│   │
│   ├─ Buttons
│   │   ├─ ← Back to Events (Manual Nav) → /events
│   │   ├─ ✅ Register for Event → RegisterForEventAsync()
│   │   └─ Cancel → /events
│   │
│   └─ Full Event Details
│       ├─ Event.Name
│       ├─ Event.Date (formatted)
│       ├─ Event.Location
│       ├─ Event.Category
│       ├─ Event.Description
│       └─ Event.Capacity & Status
│
└── /my-registrations (MyRegistrations.razor)
    │
    ├─ 🏠 Home (NavLink) → /
    ├─ 📋 Events (NavLink) → /events
    ├─ ✅ My Registrations (NavLink - Active)
    │
    └─ Content
        ├─ List of Events
        │   ├─ Event Name & Date
        │   ├─ "View Full Details" → /event-details/{id}
        │   └─ × Number of events
        │
        ├─ Empty State (if no registrations)
        │   └─ "Browse Events" button → /events
        │
        └─ "Browse More Events" button → /events
```

## 🧩 Component Structure

```
┌─────────────────────────────────────────────┐
│           App.razor (Root)                  │
│     SPA Configuration & Routing             │
└────────────────┬────────────────────────────┘
                 │
     ┌───────────▼──────────────┐
     │  MainLayout.razor        │
     │  Navigation Bar          │
     │  Page Container (@Body)  │
     └───────────┬──────────────┘
                 │
      ┌──────────┴──────────┬────────────────┬──────────────┐
      │                     │                │              │
 ┌────▼────────┐  ┌────────▼──────┐  ┌─────▼──────┐  ┌───▼────────┐
 │ Index.razor │  │ Events.razor  │  │EventDetails│  │MyRegistr...│
 │(Route: /)   │  │(Route:/events)│  │(Route:...) │  │(Route:...) │
 └─────────────┘  └────────┬──────┘  └────────────┘  └────────────┘
                           │
                  ┌────────▼─────────┐
                  │ EventCard.razor  │
                  │ (Used in         │
                  │  Events.razor &  │
                  │  MyRegistrations)│
                  └──────────────────┘
```

## 📊 Data Model Structure

```
┌──────────────────────────────────────┐
│        Event.cs (Model)              │
│    Properties:                       │
├──────────────────────────────────────┤
│ ✓ Id: int                           │
│ ✓ Name: string                      │
│ ✓ Date: DateTime                    │
│ ✓ Location: string                  │
│ ✓ Description: string               │
│ ✓ Capacity: int                     │
│ ✓ RegisteredCount: int              │
│ ✓ Category: string                  │
└──────────────────────────────────────┘
         │
         │ Used By
         │
  ┌──────▼────────────────────────────┐
  │   EventService.cs                 │
  │   (Services Layer)                │
  ├──────────────────────────────────┤
  │ Methods:                         │
  │ • GetAllEventsAsync()            │
  │   Returns: Task<List<Event>>     │
  │                                  │
  │ • GetEventByIdAsync(id)          │
  │   Returns: Task<Event?>          │
  │   Parameter: int id              │
  │                                  │
  │ • RegisterForEventAsync(eventId) │
  │   Returns: Task<bool>            │
  │   Parameter: int eventId         │
  │                                  │
  │ Mock Data: 5 Events              │
  └──────────────────────────────────┘
         │
         │ Consumed By
         │
    ┌────┴──────────────────────┐
    │ All Pages & Components    │
    ├───────────────────────────┤
    │ • Events.razor            │
    │ • EventDetails.razor      │
    │ • MyRegistrations.razor   │
    │ • EventCard.razor         │
    └───────────────────────────┘
```

## 🎯 Data Binding Flow

```
DATA SOURCE (EventService)
    │
    └─ Mock Events (5 items)
         │
         ├─ Event #1 {id:1, name:"..."}
         ├─ Event #2 {id:2, name:"..."}
         ├─ Event #3 {id:3, name:"..."}
         ├─ Event #4 {id:4, name:"..."}
         └─ Event #5 {id:5, name:"..."}
                │
                │ GetAllEventsAsync()
                │
         ┌──────▼────────────────┐
         │ Events.razor          │
         │ List<Event> events    │
         └──────┬─────────────────┘
                │
    ┌───────────▼──────────────┐
    │ @foreach loop            │
    │ for each event           │
    └───────────┬──────────────┘
                │
    ┌───────────▼──────────────┐
    │ EventCard Component      │
    │ Event property binding   │
    └───────────┬──────────────┘
                │
        ┌───────┴──────────┬────────────┬──────────────┐
        │                  │            │              │
   ┌────▼─────┐  ┌────────▼──┐  ┌─────▼───┐  ┌──────▼───┐
   │ @Event.  │  │@Event.Date│  │@Event.  │  │@Event.   │
   │Name      │  │ToString() │  │Location │  │Category  │
   │          │  │           │  │         │  │          │
   │Display   │  │Display    │  │Display  │  │Display   │
   │Rendering│  │Formatted  │  │         │  │          │
   └──────────┘  └────────────┘  └─────────┘  └──────────┘
```

## 🔐 Service Layer Pattern

```
┌─────────────────────────────────────────┐
│  Application (Pages/Components)         │
└──────────────┬──────────────────────────┘
               │
               │ @inject EventService
               │ Dependency Injection
               │
┌──────────────▼──────────────────────────┐
│  EventService.cs                        │
│  (Abstraction Layer)                    │
├──────────────────────────────────────────┤
│  Private Data:                          │
│  └─ mockEvents: List<Event>            │
│     (5 hardcoded events)                │
│                                         │
│  Public Methods:                        │
│  ├─ GetAllEventsAsync()                │
│  ├─ GetEventByIdAsync(id)              │
│  └─ RegisterForEventAsync(eventId)     │
└──────────┬───────────────────────────────┘
           │
           │ Ready for upgrade to:
           │
           ├─ Database (Entity Framework)
           ├─ API (Http Client)
           └─ Other data sources
```

## 🎨 Component Parameter Flow

```
                Parent Component
                  (Events.razor)
                       │
          ┌────────────┴────────────┐
          │                         │
          │ Parameter Binding       │ Event Callback
          │                         │
          ▼                         ▼
    ┌──────────────────────────────────────┐
    │  <EventCard                          │
    │    Event="@event"        (IN)        │
    │    OnViewDetails="..."   (OUT)       │
    │    OnRegister="..."      (OUT)       │
    │  />                                  │
    └──────────────────────────────────────┘
          │                         │
          │ Received via           │ Invoked via
          │ [Parameter]            │ [Parameter]
          │                        │ EventCallback
          ▼                        ▼
    ┌──────────────────────────────────────┐
    │  Child Component                     │
    │  (EventCard.razor)                   │
    │                                      │
    │  @Event.Name                         │
    │  @Event.Date                         │
    │  etc.                                │
    │                                      │
    │  @onclick="OnViewDetails?.Invoke()"  │
    │  @onclick="OnRegister?.Invoke()"     │
    └──────────────────────────────────────┘
          │                         │
          │ Display content         │ Event bubbles back
          │                         │ to parent
          ▼                         ▼
         UI                    Parent Handler
                          (NavigateTo/Register)
```

## 🌀 Component Lifecycle

```
Creation
   ↓
┌──────────────────────────┐
│ Component Initialized    │
└──────────────────┬───────┘
                   ↓
         OnInitializedAsync()
                   ↓
    ┌─────────────────────────┐
    │ Load data from service  │
    │ Set component state     │
    └─────────────┬───────────┘
                  ↓
     ┌─────────────────────────┐
     │ Component Renders       │
     │ Data Binding Occurs     │
     └────────────┬────────────┘
                  ↓
      ┌────────────────────────┐
      │ User Interaction       │
      │ Click, Change, etc     │
      └──────────┬─────────────┘
                 ↓
  ┌──────────────────────────────┐
  │ Event Handler Executes       │
  │ Update state or navigate     │
  │ StateHasChanged() if needed  │
  └──────────┬───────────────────┘
             ↓
  ┌──────────────────────────────┐
  │ Component Re-Renders         │
  │ Update binding               │
  │ Display changes              │
  └──────────┬───────────────────┘
             ↓
        ┌────────────────┐
        │ Component      │
        │ Disposed       │
        │ (Optional)     │
        └────────────────┘
```

## 📈 State Management Flow

```
User Interface
    │ User Action
    └─► Event Handler
            │
            ├─► Service Call (async)
            │   │
            │   └─► Data Update
            │
            └─► Update Component State
                │
                ├─► Automatic: StateHasChanged()
                │   (called for event handlers)
                │
                └─► Manual: StateHasChanged()
                    (only when needed outside handlers)
                        │
                        └─► Component Re-render
                            │
                            └─► Data Binding
                                │
                                └─► Display Update
                                    │
                                    └─► User Sees Changes
```

## 🎯 Error Handling Flow

```
┌──────────────────────────────────────┐
│  Service Call (GetEventsAsync)       │
└────────────┬───────────────────────────┘
             │
    ┌────────┴─────────┐
    │                  │
    ▼ Success          ▼ Failure
    │                  │
 ┌──┴─────┐      ┌────┴──────┐
 │Data    │      │Exception  │
 │returns │      │caught     │
 └──┬─────┘      └────┬──────┘
    │                 │
    ▼                 ▼
Set state        Set error message
isLoading=false  errorMessage="..."
                 isLoading=false
    │                 │
    └─────────┬───────┘
              ▼
       StateHasChanged()
              │
       ┌──────▼──────────┐
       │ Component renders│
       │ with new state  │
       └─────────────────┘
              │
       ┌──────▼──────────────────┐
       │@if (error!=null)        │
       │  show error message     │
       │else                     │
       │  show data              │
       └─────────────────────────┘
```

## 📱 Responsive Design Structure

```
┌────────────────────────────────────┐
│        Responsive Layout           │
├────────────────────────────────────┤
│  Desktop (1200px+)                 │
│  ┌─────────────────────────┐      │
│  │ Navigation Bar          │      │
│  ├─────────────────────────┤      │
│  │ Content Grid (responsive)       │
│  │ ┌──────┐  ┌──────┐              │
│  │ │Card1 │  │Card2 │              │
│  │ ├──────┤  ├──────┤              │
│  │ │Card3 │  │Card4 │              │
│  │ └──────┘  └──────┘              │
│  └─────────────────────────┘      │
│                                    │
│  Tablet (768px - 1199px)          │
│  ┌─────────────────────────┐      │
│  │ Navigation Bar          │      │
│  ├─────────────────────────┤      │
│  │ Content Grid (2 columns)        │
│  │ ┌──────────┐              │
│  │ │Card1     │              │
│  │ ├──────────┤              │
│  │ │Card2     │              │
│  │ └──────────┘              │
│  └─────────────────────────┘      │
│                                    │
│  Mobile (<768px)                   │
│  ┌─────────────────────────┐      │
│  │ Navigation Bar          │      │
│  ├─────────────────────────┤      │
│  │ Content Grid (1 column) │      │
│  │ ┌──────────────────┐    │      │
│  │ │Card1             │    │      │
│  │ ├──────────────────┤    │      │
│  │ │Card2             │    │      │
│  │ ├──────────────────┤    │      │
│  │ │Card3             │    │      │
│  │ └──────────────────┘    │      │
│  └─────────────────────────┘      │
└────────────────────────────────────┘
```

---

## 🎓 Key Takeaways

1. **Component Reusability**: EventCard is used in multiple pages
2. **Data Binding**: Property binding displays dynamic content
3. **Routing**: Type-safe parameter routing
4. **Service Layer**: Abstraction for data management
5. **State Management**: Proper component state handling
6. **User Feedback**: Loading, error, and success states
7. **Navigation**: Seamless page-to-page transitions

---

This visual guide helps understand the architecture and data flow of the EventEase application!
