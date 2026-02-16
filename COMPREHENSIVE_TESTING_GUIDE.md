# EventEase - Comprehensive Testing Guide

**Version:** 1.0  
**Status:** Ready for Testing  
**Test Date:** 2026-02-16

---

## Overview

This guide covers comprehensive testing of all EventEase features:
1. **Registration Form** - Error handling, validation, graceful failures
2. **Session Management** - State persistence, continuity, timeout
3. **Attendance Tracking** - Check-ins, statistics, reporting
4. **Overall Performance** - Responsiveness, reliability, load times

---

## Part 1: Registration Form Testing

### Test 1.1: Valid Registration
**Purpose:** Verify successful registration with all valid data

**Steps:**
1. Navigate to `/events` page
2. Click "Register Now" on any event
3. Enter valid data:
   - First Name: John
   - Last Name: Smith
   - Email: john@example.com
   - Phone: +1 (555) 123-4567
   - Company: TechCorp
   - Job Title: Software Engineer

**Expected Results:**
- ✅ Form submits successfully
- ✅ Success message displays: "Thank you John! Your registration..."
- ✅ Form clears after 1.5 seconds
- ✅ Session is created with user info
- ✅ User appears in logged-in section

**Actual Result:** _______________

---

### Test 1.2: Missing Required Fields
**Purpose:** Verify form rejects incomplete data

**Steps:**
1. Go to registration form
2. Leave "First Name" empty
3. Try to submit form
4. Leave "Email" empty
5. Try to submit form
6. Leave "Phone" empty
7. Try to submit form

**Expected Results:**
- ✅ Form validation shows error: "First name is required"
- ✅ Form validation shows error: "Email is required"
- ✅ Form validation shows error: "Phone is required"
- ✅ Form does NOT submit when any required field is missing
- ✅ Error messages disappear when field is filled

**Actual Result:** _______________

---

### Test 1.3: Invalid Email Format
**Purpose:** Verify email validation

**Steps:**
1. Go to registration form
2. Enter invalid email: "notanemail"
3. Try to submit
4. Enter another invalid email: "test@"
5. Try to submit
6. Enter valid email: "john@company.com"
7. Try to submit

**Expected Results:**
- ✅ Error: "Please enter a valid email address" for "notanemail"
- ✅ Error: "Please enter a valid email address" for "test@"
- ✅ Valid email "john@company.com" is accepted
- ✅ Form submits when email is valid

**Actual Result:** _______________

---

### Test 1.4: Invalid Phone Format
**Purpose:** Verify phone number validation

**Steps:**
1. Go to registration form
2. Enter short phone: "123"
3. Try to submit
4. Enter phone with only letters: "ABC-DEF-GHIJ"
5. Try to submit
6. Enter valid phone: "555-123-4567"
7. Try to submit

**Expected Results:**
- ✅ Error: "Please enter a valid phone number (at least 7 digits)" for "123"
- ✅ Error message for "ABC-DEF-GHIJ"
- ✅ Valid phone "555-123-4567" is accepted
- ✅ Form submits successfully

**Actual Result:** _______________

---

### Test 1.5: Submit Button Disabled During Processing
**Purpose:** Verify form prevents double-submission

**Steps:**
1. Go to registration form
2. Enter all valid data
3. Click "Complete Registration" button
4. Immediately try to click button again (before it finishes)

**Expected Results:**
- ✅ Submit button is disabled during processing
- ✅ Button shows "Processing Registration..." text
- ✅ Button cannot be clicked again during submission
- ✅ Button is re-enabled after submission completes

**Actual Result:** _______________

---

### Test 1.6: Error Recovery
**Purpose:** Verify form can be used again after error

**Steps:**
1. Enter invalid email: "invalid"
2. See error message
3. Correct the email to valid: "john@company.com"
4. Submit form
5. Error message should disappear
6. Form should submit successfully

**Expected Results:**
- ✅ Error message clears when valid data entered
- ✅ Form submits successfully
- ✅ Success message displays
- ✅ Form is ready for new registration

**Actual Result:** _______________

---

## Part 2: Session Management Testing

### Test 2.1: Session Creation After Registration
**Purpose:** Verify session is created when user registers

**Steps:**
1. Open DevTools > Console (F12)
2. Register a new user with valid data
3. Observe SessionInfo component
4. Check console for session messages

**Expected Results:**
- ✅ Console shows "✅ Session created for user: John Smith"
- ✅ SessionInfo updates to "Welcome, John Smith"
- ✅ User email displays correctly
- ✅ Company name displays correctly
- ✅ Events registered count shows 1
- ✅ Session started time displays

**Actual Result:** _______________

---

### Test 2.2: Session Persistence Across Pages
**Purpose:** Verify user session persists when navigating

**Steps:**
1. Register a new user: "Jane Doe"
2. Navigate to `/events`
3. Observe SessionInfo
4. Navigate to `/`
5. Observe SessionInfo
6. Navigate to `/my-registrations`
7. Observe SessionInfo
8. Navigate back to `/events`

**Expected Results:**
- ✅ Session persists across all page navigations
- ✅ User name "Jane Doe" remains displayed
- ✅ Events registered count remains the same
- ✅ Session info never disappears on navigation
- ✅ No flashing or reload of session data

**Actual Result:** _______________

---

### Test 2.3: Multiple Event Registration in Session
**Purpose:** Verify session tracks multiple event registrations

**Steps:**
1. Register user: "Bob Johnson"
2. Check events registered: should show 1
3. Register for a second event
4. Check events registered: should show 2
5. Register for a third event
6. Check events registered: should show 3

**Expected Results:**
- ✅ Event count increases with each registration
- ✅ Session updates show "1 / X Events Registered"
- ✅ Session.UserRegistrations contains all event IDs
- ✅ Duplicate registrations are prevented
- ✅ Error shown if trying to register twice for same event

**Actual Result:** _______________

---

### Test 2.4: Logout Functionality
**Purpose:** Verify logout clears session completely

**Steps:**
1. Register a user: "Alice Smith"
2. Verify SessionInfo shows user details
3. Click "Logout" button
4. Observe SessionInfo changes
5. Navigate to `/events`
6. Observe SessionInfo
7. Try navigating back and forth

**Expected Results:**
- ✅ Session clears immediately after logout
- ✅ SessionInfo shows "Not logged in"
- ✅ Session persists as logged-out state across navigation
- ✅ User can register again after logout
- ✅ New session is created with new user data

**Actual Result:** _______________

---

### Test 2.5: Session Timeout (30 minutes)
**Purpose:** Verify session expires after inactivity

**Steps:**
1. Register a user
2. Check console for session creation time
3. Open DevTools > Application > Local Storage (if using persistence)
4. Note the SessionExpiryTime
5. Wait 30+ minutes without any activity (or simulate with code)
6. Try to access user session
7. Session should be expired

**Expected Results:**
- ✅ Console shows "⏰ Session expired" after 30 minutes
- ✅ SessionInfo automatically reverts to "Not logged in"
- ✅ User can create new session by registering again
- ✅ Session extends automatically with each page interaction

**Actual Result:** _______________

---

### Test 2.6: View My Registrations Button
**Purpose:** Verify session info button navigation

**Steps:**
1. Register a user and register for 2 events
2. Click "View My Registrations" button in SessionInfo
3. Observe navigation
4. Check if events display correctly

**Expected Results:**
- ✅ Button navigates to `/my-registrations` page
- ✅ Registered events display with correct names
- ✅ Session info remains visible during navigation
- ✅ Back button returns to previous page

**Actual Result:** _______________

---

## Part 3: Attendance Tracker Testing

### Test 3.1: Check-In with Valid Data
**Purpose:** Verify successful event check-in

**Steps:**
1. Navigate to `/attendance-dashboard/1`
2. Fill in check-in form:
   - Email: attendee1@company.com
   - Name: Attendee One
   - Company: CompanyA
3. Click "Check In" button
4. Observe statistics update

**Expected Results:**
- ✅ Success message: "Welcome Attendee One! You have been checked in."
- ✅ Form clears after successful check-in
- ✅ "Checked In" count increases
- ✅ Check-in rate percentage updates
- ✅ New attendee appears in "Recent Check-ins" list
- ✅ Check-in time is formatted (h:mm tt format)

**Actual Result:** _______________

---

### Test 3.2: Duplicate Check-In Prevention
**Purpose:** Verify same person cannot check-in twice

**Steps:**
1. Check in attendee: "john@company.com"
2. Verify success message
3. Try to check in same email again
4. Same name and company

**Expected Results:**
- ✅ First check-in succeeds
- ✅ Second check-in shows error: "Check-in failed. You may already be checked in."
- ✅ Checked In count does NOT increase on second attempt
- ✅ Form clears to allow new check-in attempt

**Actual Result:** _______________

---

### Test 3.3: Missing Check-In Fields
**Purpose:** Verify form validation for check-in

**Steps:**
1. Try to check in without email
2. Try to check in with invalid email (no @)
3. Try to check in without name
4. Try to check in without company

**Expected Results:**
- ✅ Error: "Email is required"
- ✅ Error: "Please enter a valid email"
- ✅ Error: "Name is required"
- ✅ Error: "Company is required"
- ✅ Form does NOT submit without required fields

**Actual Result:** _______________

---

### Test 3.4: Statistics Calculation
**Purpose:** Verify attendance statistics are calculated correctly

**Steps:**
1. Navigate to `/attendance-dashboard/1`
2. Note initial statistics:
   - Checked In: X
   - Registered: Y
   - Check-in Rate: Z%
3. Check in 3 new attendees
4. Observe statistics update

**Expected Results:**
- ✅ "Checked In" count increases by 3
- ✅ Check-in rate recalculates correctly: (Checked In / Registered) * 100
- ✅ No-shows count is accurate
- ✅ All calculations are real-time (no page refresh needed)

**Example:**
- Registered: 100, Checked In: 50 → Check-in rate: 50.0%
- Registered: 100, Checked In: 75 → Check-in rate: 75.0%

**Actual Result:** _______________

---

### Test 3.5: Recent Check-ins List
**Purpose:** Verify recent check-ins display correctly

**Steps:**
1. Check in 5+ attendees with timestamps
2. Observe "Recent Check-ins" section
3. Verify list shows latest check-ins first
4. Check formatting of names, emails, times

**Expected Results:**
- ✅ Shows maximum 5 most recent check-ins
- ✅ Most recent check-in appears first
- ✅ Name displays clearly
- ✅ Email displays clearly
- ✅ Check-in time formatted as h:mm tt (e.g., 2:30 PM)
- ✅ No-show attendees do NOT appear in recent list

**Actual Result:** _______________

---

### Test 3.6: Real-time Statistics Update
**Purpose:** Verify statistics update without page refresh

**Steps:**
1. Open attendance dashboard
2. Note initial check-in count: X
3. Open a second browser tab/window showing same dashboard
4. Check in an attendee in first tab
5. Observe if second tab updates automatically

**Expected Results:**
- ✅ Statistics update in real-time
- ✅ Check-in count increases immediately
- ✅ Rate recalculates immediately
- ✅ Recent check-ins list updates immediately
- ✅ No page refresh required

**Actual Result:** _______________

---

### Test 3.7: Check-in Form Error Handling
**Purpose:** Verify error recovery in check-in form

**Steps:**
1. Try to check in with invalid email: "noemail"
2. See error message
3. Correct email to valid: "valid@company.com"
4. Error message should disappear
5. Successfully check in

**Expected Results:**
- ✅ Error message clears when user corrects field
- ✅ Form accepts corrected data
- ✅ Check-in succeeds
- ✅ Form ready for next check-in

**Actual Result:** _______________

---

### Test 3.8: Report Generation
**Purpose:** Verify attendance report can be generated

**Steps:**
1. Check in several attendees
2. Click "Download Report" button
3. Check browser console (F12 > Console)
4. Verify report data

**Expected Results:**
- ✅ Report generated successfully
- ✅ Console shows CSV data with headers
- ✅ Report includes event name and date
- ✅ Report includes check-in rate and no-show rate
- ✅ All attendee records included
- ✅ CSV format is readable

**Actual Result:** _______________

---

## Part 4: Overall Performance Testing

### Test 4.1: Initial Page Load Time
**Purpose:** Verify app loads quickly

**Steps:**
1. Open DevTools > Network tab
2. Clear cache: Ctrl+Shift+Delete
3. Reload application: Ctrl+R
4. Time how long until page is interactive

**Expected Results:**
- ✅ Home page loads in < 3 seconds
- ✅ Event list loads in < 2 seconds
- ✅ Navigation is responsive (< 1 second)
- ✅ Forms are interactive immediately
- ✅ No JavaScript errors in console

**Actual Load Time:** ___ seconds

---

### Test 4.2: Form Response Time
**Purpose:** Verify forms respond quickly to user input

**Steps:**
1. Open registration form
2. Rapidly type in all fields (simulate fast typing)
3. Click submit button
4. Measure time until form processes

**Expected Results:**
- ✅ Form accepts input without lag
- ✅ Validation errors appear within 100ms
- ✅ Form submission completes within 1-2 seconds
- ✅ No stuttering or delays when typing
- ✅ No frozen UI during form submission

**Actual Result:** _______________

---

### Test 4.3: Navigation Responsiveness
**Purpose:** Verify page transitions are smooth

**Steps:**
1. Navigate from `/` to `/events`
2. Navigate from `/events` to `/event-details/1`
3. Navigate from `/event-details/1` to `/my-registrations`
4. Navigate back to `/`
5. Measure transition times

**Expected Results:**
- ✅ Page transitions occur within 500ms
- ✅ No blank/loading screens
- ✅ Smooth transitions between pages
- ✅ Back button works instantly
- ✅ Navigation bar updates correctly

**Actual Result:** _______________

---

### Test 4.4: Session State Updates
**Purpose:** Verify session updates are fast

**Steps:**
1. Register new user
2. Time until SessionInfo displays
3. Register for event
4. Time until event count updates
5. Logout
6. Time until SessionInfo changes to "Not logged in"

**Expected Results:**
- ✅ Session display updates within 200ms
- ✅ Event count updates within 200ms
- ✅ Logout is instant (< 200ms)
- ✅ No loading states required
- ✅ All updates are responsive

**Actual Result:** _______________

---

### Test 4.5: Browser Console - No Errors
**Purpose:** Verify no JavaScript errors occur

**Steps:**
1. Open DevTools > Console
2. Clear console
3. Perform all main actions:
   - Register
   - Navigate pages
   - Check-in
   - Logout
4. Check for any red error messages

**Expected Results:**
- ✅ No JavaScript errors
- ✅ No uncaught exceptions
- ✅ No warning messages
- ✅ No CORS/network errors
- ✅ Console is clean throughout testing

**Actual Result:** _______________

---

### Test 4.6: Mobile Responsiveness
**Purpose:** Verify app works on mobile devices

**Steps:**
1. Open DevTools > Device Toolbar (Ctrl+Shift+M)
2. Test on iPhone 12 dimensions
3. Test on iPad dimensions
4. Test form submission on mobile view
5. Test navigation on mobile view

**Expected Results:**
- ✅ Forms stack vertically on mobile
- ✅ Text is readable (not too small)
- ✅ Buttons are large enough to tap
- ✅ Stats cards stack on mobile
- ✅ Navigation bar is accessible
- ✅ No horizontal scrolling
- ✅ Attendance tracker is usable on mobile

**Actual Result:** _______________

---

### Test 4.7: Multiple Concurrent Operations
**Purpose:** Verify app handles multiple operations at once

**Steps:**
1. Open 2 browser tabs with same app
2. In Tab 1: Register user "Alice"
3. In Tab 2: Register user "Bob"
4. Both tabs check-in to same event
5. Verify both registrations succeeded

**Expected Results:**
- ✅ Both registrations process successfully
- ✅ Both check-ins record correctly
- ✅ No data corruption
- ✅ Stats update correctly
- ✅ No conflicts between operations

**Actual Result:** _______________

---

### Test 4.8: Long Session Stability
**Purpose:** Verify app remains stable during extended use

**Steps:**
1. Register user
2. Navigate through all pages (5+ times each)
3. Register for multiple events (3+)
4. Check-in multiple times
5. Perform these actions over 10-15 minutes
6. Monitor memory usage and console

**Expected Results:**
- ✅ App remains responsive throughout
- ✅ No memory leaks (console clean)
- ✅ No performance degradation
- ✅ Session persists correctly
- ✅ All features work after extended use
- ✅ No crashes or hangs

**Actual Result:** _______________

---

### Test 4.9: Data Consistency
**Purpose:** Verify data remains consistent throughout operations

**Steps:**
1. Register user and get initial event count
2. Register for events and track count
3. Logout and login with same user
4. Verify event registrations are preserved
5. Check-in and verify in statistics
6. Refresh page and verify stats persist

**Expected Results:**
- ✅ Event registration count matches across sessions
- ✅ Session data persists after logout/login
- ✅ Check-in counts are accurate
- ✅ Statistics calculations are consistent
- ✅ No data loss during operations

**Actual Result:** _______________

---

### Test 4.10: Error Recovery
**Purpose:** Verify app handles errors gracefully

**Steps:**
1. Try to access invalid event: `/event-details/99999`
2. Go back and access valid event
3. Try to register with partially filled form
4. Complete form and register
5. Try to check-in with invalid email
6. Correct and check-in

**Expected Results:**
- ✅ Invalid event shows error page (404)
- ✅ Can navigate away from error page
- ✅ Partial form submission shows errors
- ✅ Can correct errors and resubmit
- ✅ Invalid check-in shows error
- ✅ Can correct and try again
- ✅ App remains stable after errors
- ✅ No crashes from validation failures

**Actual Result:** _______________

---

## Summary of Test Results

### Registration Form
- Test 1.1: ☐ PASS ☐ FAIL
- Test 1.2: ☐ PASS ☐ FAIL
- Test 1.3: ☐ PASS ☐ FAIL
- Test 1.4: ☐ PASS ☐ FAIL
- Test 1.5: ☐ PASS ☐ FAIL
- Test 1.6: ☐ PASS ☐ FAIL

**Overall Registration Status:** ☐ PASS ☐ FAIL

### Session Management
- Test 2.1: ☐ PASS ☐ FAIL
- Test 2.2: ☐ PASS ☐ FAIL
- Test 2.3: ☐ PASS ☐ FAIL
- Test 2.4: ☐ PASS ☐ FAIL
- Test 2.5: ☐ PASS ☐ FAIL
- Test 2.6: ☐ PASS ☐ FAIL

**Overall Session Status:** ☐ PASS ☐ FAIL

### Attendance Tracking
- Test 3.1: ☐ PASS ☐ FAIL
- Test 3.2: ☐ PASS ☐ FAIL
- Test 3.3: ☐ PASS ☐ FAIL
- Test 3.4: ☐ PASS ☐ FAIL
- Test 3.5: ☐ PASS ☐ FAIL
- Test 3.6: ☐ PASS ☐ FAIL
- Test 3.7: ☐ PASS ☐ FAIL
- Test 3.8: ☐ PASS ☐ FAIL

**Overall Attendance Status:** ☐ PASS ☐ FAIL

### Performance
- Test 4.1: ☐ PASS ☐ FAIL
- Test 4.2: ☐ PASS ☐ FAIL
- Test 4.3: ☐ PASS ☐ FAIL
- Test 4.4: ☐ PASS ☐ FAIL
- Test 4.5: ☐ PASS ☐ FAIL
- Test 4.6: ☐ PASS ☐ FAIL
- Test 4.7: ☐ PASS ☐ FAIL
- Test 4.8: ☐ PASS ☐ FAIL
- Test 4.9: ☐ PASS ☐ FAIL
- Test 4.10: ☐ PASS ☐ FAIL

**Overall Performance Status:** ☐ PASS ☐ FAIL

---

## Overall Test Result

**Total Tests Passed:** ____ / 30  
**Total Tests Failed:** ____ / 30  
**Success Rate:** ____%

**OVERALL STATUS:** ☐ PASS ☐ FAIL

---

## Notes and Issues Found

Issue #1:
- Area: ____________
- Description: ____________
- Severity: ☐ Critical ☐ High ☐ Medium ☐ Low
- Resolution: ____________

Issue #2:
- Area: ____________
- Description: ____________
- Severity: ☐ Critical ☐ High ☐ Medium ☐ Low
- Resolution: ____________

---

## Recommendations

1. ________________________
2. ________________________
3. ________________________

---

## Sign-Off

Tester Name: ________________  
Date: ________________  
Status: ☐ APPROVED ☐ REJECTED (requires fixes)

