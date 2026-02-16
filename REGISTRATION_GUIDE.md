# EventEase - Registration Form Implementation Guide

**Version:** 1.0  
**Status:** Ready for Implementation  
**Estimated Duration:** 3-5 days

---

## Table of Contents
1. [Quick Start](#quick-start)
2. [Step-by-Step Implementation](#step-by-step-implementation)
3. [Code Templates](#code-templates)
4. [Validation Rules](#validation-rules)
5. [Styling Guide](#styling-guide)
6. [Testing Checklist](#testing-checklist)
7. [Troubleshooting](#troubleshooting)

---

## Quick Start

### Prerequisites
- EventEase application running locally
- Visual Studio or VS Code with C# support
- Understanding of Blazor components and EditForm

### Files to Create/Modify
```
Create:
├── Models/UserRegistration.cs (NEW)
├── Components/RegistrationForm.razor (NEW)

Modify:
├── Pages/EventDetails.razor
├── Services/EventService.cs
└── wwwroot/css/app.css
```

---

## Step-by-Step Implementation

### Step 1: Create UserRegistration Model

**File:** `Models/UserRegistration.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    /// <summary>
    /// User registration information model
    /// </summary>
    public class UserRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, MinimumLength = 2, 
            ErrorMessage = "First name must be between 2 and 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, MinimumLength = 2, 
            ErrorMessage = "Last name must be between 2 and 50 characters")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10,15}$", 
            ErrorMessage = "Phone number must be between 10 and 15 digits")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(100, MinimumLength = 2, 
            ErrorMessage = "Company name must be between 2 and 100 characters")]
        public string Company { get; set; }

        [StringLength(500, ErrorMessage = "Job title cannot exceed 500 characters")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "You must accept the terms and conditions")]
        [Range(typeof(bool), "true", "true", 
            ErrorMessage = "You must accept the terms and conditions")]
        public bool AcceptTerms { get; set; }

        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Computed property
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}".Trim();

        // Navigation property (for future database integration)
        public int? EventId { get; set; }

        /// <summary>
        /// Validates the registration data
        /// </summary>
        public bool IsValid()
        {
            var context = new ValidationContext(this);
            var results = new List<ValidationResult>();
            return Validator.TryValidateObject(this, context, results, true);
        }

        /// <summary>
        /// Gets validation errors
        /// </summary>
        public List<string> GetValidationErrors()
        {
            var context = new ValidationContext(this);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(this, context, results, true);
            return results.Select(r => r.ErrorMessage).ToList();
        }
    }
}
```

**Integration Note:** Add `using System.ComponentModel.DataAnnotations;` at top of file.

---

### Step 2: Create RegistrationForm Component

**File:** `Components/RegistrationForm.razor`

```razor
@using System.ComponentModel.DataAnnotations
@using EventEase.Models
@namespace EventEase.Components

<div class="registration-form-container">
    <div class="registration-header">
        <h3>📋 Event Registration</h3>
        <p class="subtitle">Please fill in your information to register for this event</p>
    </div>

    <EditForm Model="@registration" OnValidSubmit="@HandleValidSubmit" class="registration-form">
        <DataAnnotationsValidator />
        
        <!-- Personal Information Section -->
        <fieldset>
            <legend>Personal Information</legend>
            
            <div class="form-row">
                <div class="form-group">
                    <label for="firstName">First Name *</label>
                    <InputText 
                        id="firstName" 
                        class="form-control" 
                        @bind-Value="registration.FirstName"
                        placeholder="Enter your first name" />
                    <ValidationMessage For="@(() => registration.FirstName)" class="error-message" />
                </div>

                <div class="form-group">
                    <label for="lastName">Last Name *</label>
                    <InputText 
                        id="lastName" 
                        class="form-control" 
                        @bind-Value="registration.LastName"
                        placeholder="Enter your last name" />
                    <ValidationMessage For="@(() => registration.LastName)" class="error-message" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="email">Email Address *</label>
                    <InputText 
                        id="email" 
                        type="email" 
                        class="form-control" 
                        @bind-Value="registration.Email"
                        placeholder="Enter your email address" />
                    <ValidationMessage For="@(() => registration.Email)" class="error-message" />
                </div>

                <div class="form-group">
                    <label for="phone">Phone Number *</label>
                    <InputText 
                        id="phone" 
                        type="tel" 
                        class="form-control" 
                        @bind-Value="registration.Phone"
                        placeholder="10-15 digits (e.g., 1234567890)" />
                    <ValidationMessage For="@(() => registration.Phone)" class="error-message" />
                </div>
            </div>
        </fieldset>

        <!-- Professional Information Section -->
        <fieldset>
            <legend>Professional Information</legend>
            
            <div class="form-row">
                <div class="form-group">
                    <label for="company">Company Name *</label>
                    <InputText 
                        id="company" 
                        class="form-control" 
                        @bind-Value="registration.Company"
                        placeholder="Enter your company name" />
                    <ValidationMessage For="@(() => registration.Company)" class="error-message" />
                </div>

                <div class="form-group">
                    <label for="jobTitle">Job Title (Optional)</label>
                    <InputText 
                        id="jobTitle" 
                        class="form-control" 
                        @bind-Value="registration.JobTitle"
                        placeholder="Enter your job title" />
                    <ValidationMessage For="@(() => registration.JobTitle)" class="error-message" />
                </div>
            </div>
        </fieldset>

        <!-- Terms & Conditions Section -->
        <fieldset>
            <legend>Agreement</legend>
            
            <div class="form-group checkbox-group">
                <div class="checkbox-wrapper">
                    <InputCheckbox 
                        id="terms" 
                        @bind-Value="registration.AcceptTerms"
                        class="checkbox-input" />
                    <label for="terms" class="checkbox-label">
                        I accept the <a href="#terms" target="_blank">terms and conditions</a> *
                    </label>
                </div>
                <ValidationMessage For="@(() => registration.AcceptTerms)" class="error-message" />
            </div>
        </fieldset>

        <!-- Action Buttons -->
        <div class="form-actions">
            <button type="submit" class="btn btn-primary btn-lg" disabled="@isSubmitting">
                @if (isSubmitting)
                {
                    <span>⏳ Processing...</span>
                }
                else
                {
                    <span>✅ Complete Registration</span>
                }
            </button>
            <button type="button" class="btn btn-secondary" @onclick="HandleCancel">
                Cancel
            </button>
        </div>

        <!-- Error Summary -->
        @if (showErrorSummary && !registration.IsValid())
        {
            <div class="error-summary">
                <h4>⚠️ Please correct the following errors:</h4>
                <ul>
                    @foreach (var error in registration.GetValidationErrors())
                    {
                        <li>@error</li>
                    }
                </ul>
            </div>
        }
    </EditForm>
</div>

@code {
    [Parameter]
    public EventCallback<UserRegistration> OnRegistrationComplete { get; set; }

    [Parameter]
    public EventCallback OnCancel { get; set; }

    private UserRegistration registration = new();
    private bool isSubmitting = false;
    private bool showErrorSummary = false;

    /// <summary>
    /// Handles form submission when validation passes
    /// </summary>
    private async Task HandleValidSubmit()
    {
        try
        {
            if (!registration.IsValid())
            {
                showErrorSummary = true;
                return;
            }

            isSubmitting = true;
            registration.RegistrationDate = DateTime.UtcNow;

            // Invoke callback with validated registration data
            await OnRegistrationComplete.InvokeAsync(registration);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Registration error: {ex.Message}");
            showErrorSummary = true;
        }
        finally
        {
            isSubmitting = false;
        }
    }

    /// <summary>
    /// Handles cancel button click
    /// </summary>
    private async Task HandleCancel()
    {
        // Reset form
        registration = new();
        showErrorSummary = false;

        // Invoke cancel callback
        await OnCancel.InvokeAsync();
    }

    /// <summary>
    /// Resets the form
    /// </summary>
    public void ResetForm()
    {
        registration = new();
        showErrorSummary = false;
        StateHasChanged();
    }

    /// <summary>
    /// Pre-fills form with data
    /// </summary>
    public void PreFill(UserRegistration data)
    {
        registration = data ?? new();
        StateHasChanged();
    }
}
```

---

### Step 3: Add CSS Styling

**File:** `wwwroot/css/app.css` (Add to end)

```css
/* ========== Registration Form Styles ========== */

.registration-form-container {
    background: white;
    padding: 30px;
    border-radius: 8px;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
    max-width: 600px;
    margin: 20px auto;
}

.registration-header {
    text-align: center;
    margin-bottom: 30px;
    border-bottom: 2px solid #0066cc;
    padding-bottom: 20px;
}

.registration-header h3 {
    color: #2c3e50;
    font-size: 24px;
    margin: 0 0 10px 0;
}

.registration-header .subtitle {
    color: #666;
    font-size: 14px;
    margin: 0;
}

.registration-form {
    display: flex;
    flex-direction: column;
    gap: 25px;
}

/* Fieldset Styling */
fieldset {
    border: 1px solid #ddd;
    border-radius: 6px;
    padding: 20px;
    margin: 0;
}

legend {
    font-weight: 600;
    color: #2c3e50;
    font-size: 16px;
    padding: 0 10px;
}

/* Form Row (Two columns) */
.form-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 20px;
    margin-bottom: 15px;
}

@media (max-width: 600px) {
    .form-row {
        grid-template-columns: 1fr;
    }
}

/* Form Group */
.form-group {
    display: flex;
    flex-direction: column;
}

.form-group label {
    font-weight: 600;
    color: #333;
    margin-bottom: 8px;
    font-size: 14px;
}

/* Input Fields */
.form-control {
    padding: 12px 15px;
    border: 2px solid #e0e0e0;
    border-radius: 6px;
    font-size: 14px;
    font-family: inherit;
    transition: all 0.3s ease;
    background-color: #fafafa;
}

.form-control:focus {
    outline: none;
    border-color: #0066cc;
    background-color: white;
    box-shadow: 0 0 0 3px rgba(0, 102, 204, 0.1);
}

.form-control::placeholder {
    color: #999;
}

/* Checkbox Styling */
.checkbox-group {
    padding: 15px;
    background-color: #f9f9f9;
    border-radius: 6px;
}

.checkbox-wrapper {
    display: flex;
    align-items: flex-start;
    gap: 12px;
}

.checkbox-input {
    margin-top: 5px;
    cursor: pointer;
    width: 20px;
    height: 20px;
}

.checkbox-label {
    font-weight: 400;
    color: #333;
    cursor: pointer;
    flex: 1;
}

.checkbox-label a {
    color: #0066cc;
    text-decoration: none;
}

.checkbox-label a:hover {
    text-decoration: underline;
}

/* Validation Messages */
.error-message {
    color: #d32f2f;
    font-size: 13px;
    margin-top: 5px;
    font-weight: 500;
}

.error-summary {
    background-color: #fff3cd;
    border: 1px solid #ffc107;
    border-radius: 6px;
    padding: 15px;
    margin-top: 20px;
}

.error-summary h4 {
    color: #856404;
    margin: 0 0 10px 0;
    font-size: 14px;
}

.error-summary ul {
    margin: 0;
    padding-left: 20px;
    color: #856404;
}

.error-summary li {
    margin-bottom: 5px;
    font-size: 14px;
}

/* Form Actions */
.form-actions {
    display: flex;
    gap: 12px;
    justify-content: flex-end;
    padding-top: 20px;
    border-top: 1px solid #ddd;
}

/* Button Styles */
.btn-lg {
    padding: 14px 30px;
    font-size: 16px;
    font-weight: 600;
}

.btn-secondary {
    background-color: #999;
    color: white;
    border: none;
}

.btn-secondary:hover:not(:disabled) {
    background-color: #777;
}

.btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

/* Valid/Invalid States */
.form-control.invalid {
    border-color: #d32f2f;
    background-color: #ffebee;
}

.form-control.valid {
    border-color: #4caf50;
}

/* Loading State */
.form-control:disabled {
    background-color: #f5f5f5;
    color: #999;
    cursor: not-allowed;
}

/* Responsive Design */
@media (max-width: 768px) {
    .registration-form-container {
        padding: 20px;
        margin: 10px;
    }

    .registration-form {
        gap: 15px;
    }

    fieldset {
        padding: 15px;
    }

    .form-actions {
        flex-direction: column;
    }

    .btn-lg {
        width: 100%;
    }
}
```

---

### Step 4: Update EventDetails.razor

Modify `Pages/EventDetails.razor` to integrate the registration form:

```razor
@page "/event-details/{EventId:int}"
@using EventEase.Models
@using EventEase.Services
@namespace EventEase.Pages
@inject EventService EventService
@inject NavigationManager NavigationManager

<PageTitle>Event Details - EventEase</PageTitle>

@if (isLoading)
{
    <div class="page-header">
        <h2>Loading...</h2>
    </div>
    <div class="loading-progress">
        <span>Loading event details...</span>
    </div>
}
else if (eventData == null)
{
    <!-- 404 Error Page -->
    <div style="margin-bottom: 20px;">
        <button class="btn btn-primary" @onclick="GoBack" style="background-color: #666;">
            ← Back to Events
        </button>
    </div>

    <div style="background-color: white; padding: 30px; border-radius: 8px; text-align: center;">
        <h2 style="color: #d32f2f;">404 - Event Not Found</h2>
        <p>The event you're looking for doesn't exist.</p>
        <button class="btn btn-primary" @onclick="GoBack">← Return to Events</button>
    </div>
}
else if (!IsValidEvent(eventData))
{
    <!-- Invalid Data Page -->
    <div style="background-color: #fff3cd; border: 1px solid #ffc107; padding: 30px;">
        <h2 style="color: #856404;">⚠️ Invalid Event Data</h2>
        <p>The event data appears to be corrupted.</p>
        <button class="btn btn-primary" @onclick="GoBack">← Return</button>
    </div>
}
else
{
    <div style="margin-bottom: 20px;">
        <button class="btn btn-primary" @onclick="GoBack" style="background-color: #666;">
            ← Back to Events
        </button>
    </div>

    <div style="background-color: white; padding: 30px; border-radius: 8px;">
        <h2>@eventData.Name</h2>
        
        <!-- Event Details Grid -->
        <div style="background-color: #f9f9f9; padding: 20px; border-radius: 8px; margin: 20px 0;">
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px;">
                <div>
                    <h4 style="color: #2c3e50;">📅 Date & Time</h4>
                    <p>@eventData.Date.ToString("dddd, MMMM dd, yyyy") at @eventData.Date.ToString("h:mm tt")</p>
                </div>
                <div>
                    <h4 style="color: #2c3e50;">📍 Location</h4>
                    <p>@eventData.Location</p>
                </div>
                <div>
                    <h4 style="color: #2c3e50;">🏷️ Category</h4>
                    <p>@eventData.Category</p>
                </div>
                <div>
                    <h4 style="color: #2c3e50;">👥 Capacity</h4>
                    <p>@eventData.RegisteredCount / @eventData.Capacity (@CalculateCapacityPercentage()% Full)</p>
                </div>
            </div>
        </div>

        <h3 style="color: #2c3e50; margin-top: 30px;">Description</h3>
        <p style="line-height: 1.8; color: #555;">@eventData.Description</p>

        <!-- Availability Status -->
        <div style="background-color: #e3f2fd; padding: 15px; border-radius: 8px; border-left: 4px solid #0066cc; margin: 20px 0;">
            @if (eventData.Capacity > eventData.RegisteredCount)
            {
                <strong style="color: #0066cc;">✅ Spaces Available</strong>
                <p style="margin-top: 5px;">@(eventData.Capacity - eventData.RegisteredCount) seats remaining</p>
            }
            else
            {
                <strong style="color: #d32f2f;">❌ Event Full</strong>
                <p style="margin-top: 5px;">This event has reached maximum capacity</p>
            }
        </div>

        <!-- Registration Section -->
        @if (!showRegistrationForm && eventData.Capacity > eventData.RegisteredCount)
        {
            <div style="margin-top: 30px; display: flex; gap: 10px;">
                <button class="btn btn-primary" @onclick="ShowRegistrationForm">
                    ✅ Register for This Event
                </button>
                <button class="btn" style="background-color: #666; color: white;" @onclick="GoBack">
                    Cancel
                </button>
            </div>
        }
        else if (showRegistrationForm)
        {
            <RegistrationForm 
                OnRegistrationComplete="@HandleRegistrationComplete"
                OnCancel="@HideRegistrationForm" />
        }
        else
        {
            <div style="margin-top: 30px;">
                <button class="btn" disabled style="background-color: #ccc; color: #999;">
                    Event Full - Cannot Register
                </button>
            </div>
        }

        <!-- Success/Error Messages -->
        @if (!string.IsNullOrEmpty(successMessage))
        {
            <div class="success-message" style="margin-top: 20px;">
                ✅ @successMessage
            </div>
        }

        @if (!string.IsNullOrEmpty(errorMessage))
        {
            <div class="error-message" style="margin-top: 20px; padding: 15px; background-color: #ffebee; border: 1px solid #ef5350; border-radius: 6px;">
                ❌ @errorMessage
            </div>
        }
    </div>
}

@code {
    [Parameter]
    public int EventId { get; set; }

    private Event? eventData;
    private bool isLoading = true;
    private bool showRegistrationForm = false;
    private string successMessage = string.Empty;
    private string errorMessage = string.Empty;
    private RegistrationForm registrationFormComponent;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            isLoading = true;
            if (EventId <= 0)
            {
                eventData = null;
                isLoading = false;
                return;
            }

            eventData = await EventService.GetEventByIdAsync(EventId);
            isLoading = false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading event: {ex.Message}");
            eventData = null;
            isLoading = false;
        }
    }

    private bool IsValidEvent(Event evt)
    {
        if (evt == null) return false;
        if (string.IsNullOrWhiteSpace(evt.Name)) return false;
        if (string.IsNullOrWhiteSpace(evt.Location)) return false;
        if (evt.Id <= 0) return false;
        if (evt.Capacity <= 0) return false;
        if (evt.RegisteredCount < 0) return false;
        if (evt.RegisteredCount > evt.Capacity) return false;
        return true;
    }

    private string CalculateCapacityPercentage()
    {
        if (eventData == null || eventData.Capacity <= 0) return "0";
        var percentage = ((double)eventData.RegisteredCount / eventData.Capacity * 100);
        return Math.Min(percentage, 100).ToString("F0");
    }

    private void ShowRegistrationForm()
    {
        showRegistrationForm = true;
    }

    private void HideRegistrationForm()
    {
        showRegistrationForm = false;
        registrationFormComponent?.ResetForm();
    }

    private async Task HandleRegistrationComplete(UserRegistration registration)
    {
        try
        {
            // Register user for event
            var success = await EventService.RegisterForEventAsync(EventId, registration);
            
            if (success)
            {
                successMessage = $"Welcome {registration.FullName}! You're registered for this event.";
                errorMessage = string.Empty;
                showRegistrationForm = false;
                
                // Refresh event data
                eventData = await EventService.GetEventByIdAsync(EventId);
                StateHasChanged();
            }
            else
            {
                errorMessage = "Registration failed. The event may be full or you may already be registered.";
                successMessage = string.Empty;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Registration error: {ex.Message}");
            errorMessage = "An error occurred during registration. Please try again.";
            successMessage = string.Empty;
        }
    }

    private void GoBack()
    {
        NavigationManager.NavigateTo("/events");
    }
}
```

---

## Validation Rules

### Client-Side Validation (Automatic with EditForm)

| Field | Type | Min | Max | Pattern | Required |
|-------|------|-----|-----|---------|----------|
| First Name | String | 2 | 50 | - | Yes |
| Last Name | String | 2 | 50 | - | Yes |
| Email | Email | - | 100 | RFC 5322 | Yes |
| Phone | String | 10 | 15 | `\d{10,15}` | Yes |
| Company | String | 2 | 100 | - | Yes |
| Job Title | String | - | 500 | - | No |
| Terms | Boolean | - | - | true | Yes |

### Server-Side Validation

Will be implemented in Phase 2.2 with backend validation in EventService.

---

## Styling Guide

### Color Scheme
- **Primary:** `#0066cc` (Blue)
- **Success:** `#4caf50` (Green)
- **Error:** `#d32f2f` (Red)
- **Warning:** `#ffc107` (Amber)
- **Text:** `#333` (Dark Gray)
- **Border:** `#ddd` (Light Gray)

### Responsive Breakpoints
- **Desktop:** > 768px
- **Tablet:** 600px - 768px
- **Mobile:** < 600px

---

## Testing Checklist

### Unit Tests
- [ ] Valid form submission
- [ ] Required field validation
- [ ] Email format validation
- [ ] Phone number format validation
- [ ] Terms acceptance validation
- [ ] Error message display
- [ ] Form reset

### Integration Tests
- [ ] Form integration with EventDetails
- [ ] Registration triggers event update
- [ ] Success message displays
- [ ] Error handling works
- [ ] Navigation after registration

### E2E Tests (Manual)
- [ ] Fill form with valid data → Submit → Success
- [ ] Leave required field blank → Error message
- [ ] Enter invalid email → Error message
- [ ] Enter phone < 10 digits → Error message
- [ ] Uncheck terms → Submit disabled → Error
- [ ] Cancel button clears form
- [ ] Register for full event → Shows error

### Browser Testing
- [ ] Chrome/Edge (Desktop)
- [ ] Firefox (Desktop)
- [ ] Safari (Desktop)
- [ ] Chrome (Mobile)
- [ ] Safari (Mobile)

### Accessibility Testing
- [ ] Keyboard navigation (Tab, Enter, Space)
- [ ] Screen reader friendly
- [ ] Error messages announced
- [ ] Labels associated with inputs
- [ ] Focus states visible

---

## Troubleshooting

### Form Not Validating
**Problem:** Form submits with invalid data  
**Solution:**
- Ensure `<DataAnnotationsValidator />` is in EditForm
- Check `IsValid()` method is called
- Verify validation attributes on model

### Error Messages Not Showing
**Problem:** Validation errors don't display  
**Solution:**
- Add `<ValidationMessage>` components
- Check `For="@(() => property)"` syntax
- Verify CSS error-message class is styled

### Form Not Resetting
**Problem:** Form values persist after submission  
**Solution:**
- Call `ResetForm()` method
- Clear model with `registration = new()`
- Call `StateHasChanged()`

### Styling Issues
**Problem:** Form looks broken or unstyled  
**Solution:**
- Verify CSS is loaded (check Network tab)
- Hard refresh page (Ctrl+Shift+R)
- Check CSS class names match HTML
- Inspect element with DevTools

---

## Next Steps

After implementing the Registration Form:
1. Test all scenarios from Testing Checklist
2. Get user feedback on UX
3. Refine error messages if needed
4. Proceed to Phase 2.2: Session Management

---

**Ready to implement?**  
Start with **Step 1: Create UserRegistration Model**
