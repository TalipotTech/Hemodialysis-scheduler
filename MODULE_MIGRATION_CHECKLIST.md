# Module Migration Checklist

> **Purpose**: Track feature-level work systematically. Copy a template block for each new module/feature.
> **Rule**: Update status as you work. One module at a time to reduce risk.

---

## Status Legend
- `[ ]` Not started
- `[~]` In progress
- `[x]` Done
- `[!]` Blocked / Has issues
- `[-]` Skipped / Not needed

---

## Active Modules

_(No modules currently in progress)_

---

## Upcoming Modules (Prioritized)

### MODULE: Fix toISOString() Date Handling
**Priority**: HIGH | **Started**: ___ | **Status**: NOT STARTED

| Step | Task | Status |
|------|------|--------|
| 1. Understand | Grep all `toISOString()` calls in frontend | [ ] |
| 2. Plan | Identify which ones cause date shift in IST timezone | [ ] |
| 3. Frontend | Replace with `YYYY-MM-DD` string formatting | [ ] |
| 4. Frontend | Update `autoSaveData()` HDStartDate handling | [ ] |
| 5. Test | Verify dates don't shift on save | [ ] |

**Risks/Dependencies:** Affects patient session dates — must test thoroughly

### MODULE: Observable Memory Leak Cleanup
**Priority**: MEDIUM | **Started**: ___ | **Status**: NOT STARTED

| Step | Task | Status |
|------|------|--------|
| 1. Understand | Identify components with unsubscribed observables | [ ] |
| 2. Frontend | Add `takeUntil` + `destroy$` Subject to hd-session-schedule | [ ] |
| 3. Frontend | Add `takeUntil` + `destroy$` Subject to patient-list | [ ] |
| 4. Frontend | Add `takeUntil` + `destroy$` Subject to schedule-grid | [ ] |
| 5. Test | Verify no regressions | [ ] |

**Notes:** Focus on `valueChanges.subscribe()` and repeated HTTP calls

### MODULE: [Template - Copy This]
**Priority**: ___ | **Started**: ___ | **Status**: NOT STARTED

| Step | Task | Status |
|------|------|--------|
| 1. Understand | Read existing code for this module | [ ] |
| 2. Plan | List all files that need changes | [ ] |
| 3. Backend Model | Add/modify models | [ ] |
| 4. Backend Repo | Add/modify repository queries | [ ] |
| 5. Backend Controller | Add/modify API endpoints | [ ] |
| 6. Backend Service | Add/modify business logic | [ ] |
| 7. Frontend Model | Update TypeScript models/interfaces | [ ] |
| 8. Frontend Service | Update Angular services | [ ] |
| 9. Frontend Component | Update component TS logic | [ ] |
| 10. Frontend Template | Update HTML template | [ ] |
| 11. Frontend Style | Update SCSS styles | [ ] |
| 12. Build | `dotnet build` passes (0 errors) | [ ] |
| 13. Build | Angular compiles (0 NG errors) | [ ] |
| 14. Test | Manual testing with real data | [ ] |
| 15. Log | Update MIGRATION_LOG.md | [ ] |

**Files to modify:**
- Backend: _list files_
- Frontend: _list files_

**Risks/Dependencies:**
- _note any risks_

**Notes:**
- _decisions, trade-offs_

---

## Completed Modules Archive

### MODULE: UX Polish & Code Quality
**Priority**: LOW | **Completed**: 2026-02-13

Summary: Replaced all native `confirm()`/`prompt()` dialogs (28+) with Material `ConfirmDialogComponent` and `InputDialogComponent` across 10 files. Added production console log suppression via `disableConsoleInProduction()`. Fixed hardcoded `maxBeds=10` fallback. Migrated Sass `@import` to `@use`. Added 54+ ARIA accessibility attributes. Created reusable shared dialog components.

### MODULE: Bed Assignment Save & Session Progress Fix
**Priority**: HIGH | **Completed**: 2026-02-13

Summary: Fixed bed assignment not saving (missing `BedNumber`/`SlotID` in `autoSaveData()` and backend `allowedFields`). Fixed `ExpressionChangedAfterItHasBeenCheckedError` by wrapping change detection in `setTimeout`. Added immediate bed save on selection. Fixed "LAST" badge showing for all patients by adding `hasData` flag to `isLastSession()`.

### MODULE: Unassigned Patient & Manual Bed Fix
**Priority**: HIGH | **Completed**: 2026-02-12

Summary: Enhanced "Assign Bed" flow for unassigned patients in schedule grid. Fixed manual bed selection in edit mode (was disabled + occupied beds not loaded). Added bed change confirmation popup. Enhanced empty bed click to show unassigned patients. Expanded `PatientInfoDialogComponent` with more patient details and integrated across all patient list tabs.

### MODULE: Bed Assignment System
**Priority**: HIGH | **Completed**: 2026-02-11

Summary: Added bed assignment section to patient registration (auto-assign + manual pick). Full ward bed map in HD session form. Fixed bed availability to include history sessions. Fixed timezone bug. Occupied beds shown in red with patient names.

### MODULE: Patient History Rework
**Priority**: HIGH | **Completed**: 2026-02-10

Summary: Rewrote patient history to show only HD cycle dates (expected sessions). Each date shows completed or missed status. Backend generates virtual "Missed" entries for expected dates without sessions.

### MODULE: HD Cycle Calculation Fix
**Priority**: HIGH | **Completed**: 2026-02-10

Summary: Fixed "Every X days" cycles to use interval math from HD start date instead of mapping to fixed weekdays. Affected `RecurringSessionService.cs` and `HDCycleService.cs`.

### MODULE: Discharge Flow Fix
**Priority**: HIGH | **Completed**: 2026-02-09

Summary: Fixed discharge to cancel future pre-scheduled sessions, update equipment counts, and use `SCOPE_IDENTITY()` instead of `last_insert_rowid()`.

### MODULE: Security Hardening
**Priority**: CRITICAL | **Completed**: 2026-02-09

Summary: Removed `[AllowAnonymous]` from patient, schedule, and activity endpoints. All sensitive endpoints now require JWT auth.

---

## Module Ideas Backlog

| Module | Priority | Effort | Notes |
|--------|----------|--------|-------|
| Fix toISOString() date handling | HIGH | 0.5 day | Dates shift in IST timezone — affects session dates |
| Observable memory leak cleanup | MEDIUM | 1 day | Add takeUntil pattern to major components |
| Bed assignment race condition fix | MEDIUM | 0.5 day | Add DB transaction/lock for concurrent bed assignment |
| Bed Transfer (move patient mid-session) | Medium | 2 days | |
| Equipment Purchase Tracking | Medium | 1 day | |
| Shift Handover Report | Medium | 2 days | |
| Patient Vitals Trend Charts | Low | 3 days | |
| SMS/Email Notifications | Low | 3 days | |
| Audit Trail / Activity Log | Medium | 2 days | |
| Export to PDF/Excel | Low | 1 day | |
| Multi-unit Support | Low | 5 days | |
