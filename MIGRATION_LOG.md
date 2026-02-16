# Migration Log - Hemodialysis Scheduler

> **Purpose**: Track every change, bug fix, decision, and pending item across sessions.
> **Rule**: Update this file at the END of every Cursor session.

---

## How to Use This Log
1. **Start of session**: Read the latest entries to restore context
2. **During session**: Note decisions and trade-offs
3. **End of session**: Add entry with what was done, what's pending, what broke

---

## Session Log

### 2026-02-13 | UX Polish, Bed Save Fix, Session Progress Fix & Code Quality

**What was done:**

**Bug Fixes:**
- [x] Fixed bed assignment not saving — `autoSaveData()` was missing `BedNumber` and `SlotID` fields
- [x] Fixed backend `PartialUpdateAsync` rejecting `BedNumber`/`SlotID` — added to `allowedFields` whitelist
- [x] Fixed `ExpressionChangedAfterItHasBeenCheckedError` crash — wrapped `bedAssignmentMode` change in `setTimeout()` during `loadExistingSession()`
- [x] Fixed "LAST" badge showing for ALL active patients — `isLastSession()` returned `true` when `reservedPatients` had no data (0 remaining ≤ 1 = true). Now uses `hasData` flag to only show when data is reliable
- [x] Added immediate bed save on selection in edit mode (`saveBedAssignment()` method)

**UX Improvements (Low Priority Polish):**
- [x] Replaced ALL native `confirm()` dialogs (22+) with Material `ConfirmDialogComponent` across 10 files
- [x] Replaced ALL native `prompt()` dialogs (6+) with Material `InputDialogComponent` (with text/textarea/select modes)
- [x] Replaced `alert()` calls with `showToast()` or Material Dialogs
- [x] Discharge flow now uses dropdown selector for reasons (instead of free-text prompt)
- [x] Late patient flow uses select dialog with slot options
- [x] Missed appointment flow uses select dialog for reasons + textarea for notes

**Code Quality:**
- [x] Created `Logger` utility (`core/utils/logger.ts`) — suppresses `console.log/info/debug` in production, keeps `warn/error`
- [x] Added `disableConsoleInProduction()` to `main.ts` bootstrap
- [x] Replaced hardcoded `maxBeds = 10` fallback with `15` (matches hospital ward) + added `_logger.LogWarning()` when fallback is used
- [x] Added `HDFrequency` to backend `allowedFields` for partial updates
- [x] Migrated deprecated Sass `@import` to `@use` syntax in `styles.scss`

**Accessibility:**
- [x] Added 54+ ARIA attributes across 3 main templates (schedule-grid, patient-list, hd-session-schedule)
- [x] `aria-label` on all icon-only buttons
- [x] `role="status"` + `aria-live="polite"` on loading spinners
- [x] `role="alert"` on error messages
- [x] `role="region"` on major page sections

**New files created:**
- `Frontend/.../shared/dialogs/confirm-dialog.component.ts` — Reusable Material confirmation dialog
- `Frontend/.../shared/dialogs/input-dialog.component.ts` — Reusable Material input dialog (text/textarea/select)
- `Frontend/.../core/utils/logger.ts` — Environment-aware logging utility

**Files modified (Frontend):**
- `src/main.ts` — Added `disableConsoleInProduction()` call
- `src/styles.scss` — Migrated `@import` → `@use`
- `.../hd-session-schedule/hd-session-schedule.component.ts` — Bed save fix, dialog imports, `applyBedSelection()`, `saveBedAssignment()`, Material dialogs
- `.../hd-session-schedule/hd-session-schedule.component.html` — ARIA labels
- `.../schedule-grid/schedule-grid.ts` — Material dialogs replace `confirm()`
- `.../schedule-grid/schedule-grid.html` — ARIA labels
- `.../patients/patient-list/patient-list.ts` — Material dialogs, fixed `isLastSession()` + `getSessionInfo()`, ARIA labels
- `.../patients/patient-list/patient-list.html` — Session progress text fix, ARIA labels
- `.../schedule/dialysis-workflow/dialysis-workflow.component.ts` — Material dialogs
- `.../schedule/vital-monitoring/vital-monitoring.component.ts` — Material dialog
- `.../dashboard/nurse-dashboard/nurse-dashboard.ts` — Material dialog
- `.../dashboard/doctor-dashboard/doctor-dashboard.ts` — Material dialog
- `.../components/user-management/user-management.component.ts` — Material dialogs
- `.../components/staff-management/staff-management.component.ts` — Material dialog
- `.../admin/feature-suggestions/feature-suggestions.component.ts` — Material input dialog

**Files modified (Backend):**
- `Backend/Repositories/HDScheduleRepository.cs` — Added `SlotID`, `BedNumber`, `HDFrequency` to `allowedFields`
- `Backend/Controllers/HDScheduleController.cs` — Replaced hardcoded `maxBeds=10` with `15` + warning log
- `Backend/Services/BedAssignmentService.cs` — Replaced hardcoded `maxBeds=10` with `15` + warning log (2 places)

**Decisions made:**
- `confirm()`/`prompt()` replaced globally — each dialog gets contextual icon, color, and button label
- Console logs suppressed at bootstrap level in production (not removed from source — still visible in dev)
- `isLastSession()` now requires positive proof (hasData flag) — no more false "LAST" badges
- Bed assignment auto-saves immediately on click (no need to click "Save Progress" separately)

**Known issues:**
- `toISOString()` still used in a few places (notably `autoSaveData` for `HDStartDate`) — potential date shift in IST timezone (MEDIUM priority fix pending)
- Memory leaks from unsubscribed observables in multiple components (MEDIUM priority fix pending)
- Race condition on concurrent bed assignment (no DB transaction/lock) — rare but possible

**Pending / Next steps:**
- Fix remaining `toISOString()` date handling (HIGH priority)
- Add `takeUntil` pattern for observable cleanup in major components
- Add database transaction for bed assignment to prevent race conditions
- Consider adding bed transfer functionality (move patient mid-session)

---

### 2026-02-12 | Unassigned Patient Assignment, Manual Bed Fix & Patient Info Dialog

**What was done:**
- [x] Enhanced "Assign Bed" button for unassigned patients in schedule grid — now shows confirmation dialog with instructions, then navigates to HD session edit form
- [x] Fixed manual bed selection not working in edit mode — `bedNumber` control was disabled and `loadOccupiedBeds()` was not called
- [x] Added bed change confirmation popup — when selecting a different bed, a confirm dialog shows current vs new bed
- [x] Enhanced empty bed click (`onQuickAssign`) — now shows unassigned patient count and scrolls to unassigned section
- [x] Enhanced `PatientInfoDialogComponent` — added MRN, age, gender, contact, HD frequency, dry weight, dialyser type, prescribed duration, guardian
- [x] Integrated patient info dialog into ALL patient list tabs (Pre Schedule, Completed, Discharged) via name column templates

**Files modified:**
- `Frontend/.../schedule-grid/schedule-grid.ts` — Enhanced `assignBedToUnassignedPatient()`, `onQuickAssign()`
- `Frontend/.../hd-session-schedule/hd-session-schedule.component.ts` — Fixed `loadExistingSession()` (enabled bed control, set manual mode, load occupied beds), enhanced `selectBed()` with confirmation
- `Frontend/.../hd-session-schedule/hd-session-schedule.component.html` — Edit mode bed display, bed map visibility
- `Frontend/.../patients/patient-info-dialog/patient-info-dialog.component.ts` — Expanded data model and UI
- `Frontend/.../patients/patient-list/patient-list.ts` — Pass more data to patient info dialog
- `Frontend/.../patients/patient-list/patient-list.html` — Added name templates with info icon across all tabs

---

### 2026-02-11 | Bed Assignment & Availability Fix

**What was done:**
- [x] Added bed assignment section to patient registration form (auto-assign + manual pick)
- [x] Added full ward bed map to HD session schedule form (shows available + occupied beds with patient names)
- [x] Fixed bed availability query to include completed/history sessions (`GetAllBySlotAndDateForBedCheckAsync`)
- [x] Fixed timezone bug: dates now sent as `YYYY-MM-DD` instead of `toISOString()` (was shifting dates by -1 day in IST)
- [x] Fixed bed map using HD Start Date instead of actual session date in edit mode
- [x] Added `SelectedBedNumber` to `CreatePatientRequest` model
- [x] First auto-generated session uses bed selected in patient form
- [x] Removed `excludeScheduleId` from HD session form bed loading (only truly available beds shown)

**Files modified:**
- `Frontend/.../patient-form/patient-form.ts` - Added ScheduleService, bed loading, selection, auto-assign
- `Frontend/.../patient-form/patient-form.html` - Added bed assignment UI section
- `Frontend/.../hd-session-schedule/hd-session-schedule.component.ts` - Ward bed map, actualSessionDate, allBeds
- `Frontend/.../hd-session-schedule/hd-session-schedule.component.html` - Full ward bed map with legend
- `Frontend/.../hd-session-schedule/hd-session-schedule.component.scss` - Bed styling (available/occupied/selected)
- `Frontend/.../core/services/schedule.service.ts` - Fixed date serialization (YYYY-MM-DD)
- `Backend/Controllers/HDScheduleController.cs` - Uses bed-check query, simplified bed status logic
- `Backend/Controllers/PatientsController.cs` - Uses SelectedBedNumber for first session
- `Backend/Repositories/HDScheduleRepository.cs` - Added `GetAllBySlotAndDateForBedCheckAsync`
- `Backend/Repositories/IHDScheduleRepository.cs` - Added interface method
- `Backend/Models/HDSchedule.cs` - Added `SelectedBedNumber` to `CreatePatientRequest`

**Decisions made:**
- Bed availability uses ALL sessions (including history) to prevent re-assigning occupied beds
- Auto-assign uses smart spacing (odd beds first) for infection control
- Occupied beds shown in red with patient name (not hidden) for ward visibility
- `completed` status beds are treated as occupied in the bed map

**Known issues:**
- Treatment Date field in HD session form shows HD Start Date, not session date (by design, not a bug)
- Some patients may have sessions without bed numbers (historical data before bed assignment was added)

**Pending / Next steps:**
- Review patient history page for accuracy
- Consider adding bed transfer functionality
- Review and update equipment tracking workflow

---

### 2026-02-09 to 2026-02-10 | Major Bug Fixes & HD Cycle Rework

**What was done:**
- [x] Fixed `last_insert_rowid()` → `SCOPE_IDENTITY()` (SQLite vs SQL Server)
- [x] Fixed patient discharge flow (equipment counts, cancel future sessions)
- [x] Fixed HD Cycle calculation ("Every 3 days" was mapping to weekdays, now uses intervals)
- [x] Fixed duplicate session generation (check before creating)
- [x] Fixed false duplicate warning on "Complete & Submit"
- [x] Fixed discharged patients appearing in schedule grid
- [x] Fixed patient history to show only HD cycle dates (missed vs completed)
- [x] Removed `[AllowAnonymous]` from sensitive endpoints
- [x] Fixed "Active Patients" query to filter correctly
- [x] Disabled auto-discharge (manual only per hospital requirement)
- [x] Auto-assign bed on session activation
- [x] Database cleanup (removed orphaned/duplicate sessions)

**Decisions made:**
- Manual discharge only (no auto-discharge after X hours)
- Patient history shows expected HD cycle dates with missed/completed status
- "Every X days" HD cycles use interval math from start date, not weekday mapping

---

## Quick Reference: Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Backend port 5000 locked | `netstat -ano \| Select-String ":5000"` then `taskkill /PID <pid> /F` |
| Backend build fails (file lock) | Kill the running HDScheduler.API process first |
| Date shifts by 1 day | Use `YYYY-MM-DD` format, never `toISOString()` |
| `last_insert_rowid` error | Replace with `SCOPE_IDENTITY()` (Azure SQL, not SQLite) |
| `QUOTED_IDENTIFIER` error | Use `sqlcmd -I` flag |
| Missing DB columns | Run manual ALTER TABLE via sqlcmd |
| Angular compilation stuck | Check terminal for errors, may need `Ctrl+C` and restart `npm start` |
| `ExpressionChangedAfterItHasBeenChecked` | Wrap state changes in `setTimeout(() => { ... }, 0)` + `cdr.detectChanges()` |
| Bed changes not saving | Ensure `BedNumber`/`SlotID` in both frontend `autoSaveData()` AND backend `allowedFields` |
| "LAST" badge on every patient | `isLastSession()` must check `hasData` flag — don't show when no pre-scheduled data exists |
| New field not saving via auto-save | Add field to `autoSaveData()` in TS AND `allowedFields` in `HDScheduleRepository.cs` |
| Need a confirmation dialog | Use `ConfirmDialogComponent` from `shared/dialogs/` (not native `confirm()`) |
| Need user input dialog | Use `InputDialogComponent` from `shared/dialogs/` (text/textarea/select modes) |

---

## Database Changes Applied Manually

| Date | Change | SQL |
|------|--------|-----|
| 2026-02-09 | Added IsAutoGenerated column | `ALTER TABLE HDSchedule ADD IsAutoGenerated BIT DEFAULT 0` |
| 2026-02-09 | Added Notes column | `ALTER TABLE HDSchedule ADD Notes NVARCHAR(500)` |
| 2026-02-09 | Added ParentScheduleID column | `ALTER TABLE HDSchedule ADD ParentScheduleID INT NULL` |
| 2026-02-10 | Cleaned duplicate sessions | `DELETE FROM HDSchedule WHERE ...` (see session notes) |
| 2026-02-10 | Cancelled future sessions for discharged patients | `UPDATE HDSchedule SET SessionStatus='Cancelled'...` |
