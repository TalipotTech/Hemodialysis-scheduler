# Hemodialysis Scheduler - Full Project Analysis & Documentation

> **Generated**: February 9, 2026  
> **Branch**: `syncfusion-integration`  
> **Stack**: Angular 20 + .NET 8 (Dapper) + Azure SQL Server  
> **AI Provider**: Google Gemini API

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [Feature Implementation Status](#2-feature-implementation-status)
3. [Application Workflow](#3-application-workflow)
4. [Database Schema & ERD](#4-database-schema--erd)
5. [API Reference Summary](#5-api-reference-summary)
6. [Frontend Architecture](#6-frontend-architecture)
7. [Backend Architecture](#7-backend-architecture)
8. [Authentication & Authorization](#8-authentication--authorization)
9. [AI Integration](#9-ai-integration)
10. [Deployment Architecture](#10-deployment-architecture)
11. [Known Issues & Gaps](#11-known-issues--gaps)
12. [Recommendations](#12-recommendations)

---

## 1. Executive Summary

**DialyzeFlow (HD Scheduler)** is a cloud-based hemodialysis scheduling and treatment management system designed for hospitals and dialysis centers. It manages the complete lifecycle of a hemodialysis session — from patient registration and slot/bed scheduling, through the 3-phase treatment workflow (pre-dialysis, intra-dialysis, post-dialysis), to discharge and historical reporting.

### Technology Stack

| Layer | Technology |
|-------|-----------|
| **Frontend** | Angular 20.1 (Standalone Components), Angular Material 20.x, Syncfusion EJ2 v31.2 |
| **Backend** | .NET 8 Web API, Dapper ORM, BCrypt for password hashing |
| **Database** | Azure SQL Server (with historical SQLite support) |
| **AI** | Google Gemini API (natural language queries, risk assessment, reports) |
| **Auth** | JWT Bearer Tokens, Role-Based Access Control (RBAC) |
| **Hosting** | Azure App Service (API), Azure Static Web Apps (Frontend) |
| **Charts** | Chart.js 4.5 + ng2-charts |
| **PDF** | jsPDF 3.0 + jsPDF-AutoTable |

### User Roles

| Role | Access Level |
|------|-------------|
| **Admin** | Full system access, user/staff management, AI settings, system configuration |
| **HOD** (Head of Department) | Schedule oversight, reports, staff management, analytics |
| **Doctor** | Patient management, session scheduling, treatment workflow |
| **Nurse** | Patient sessions, vital monitoring, medication administration |
| **Technician** | Equipment monitoring, bed/machine management |

---

## 2. Feature Implementation Status

### FULLY IMPLEMENTED & WORKING

| # | Feature | Backend | Frontend | Status |
|---|---------|---------|----------|--------|
| 1 | **User Authentication (JWT)** | AuthController + AuthService | Login page + JWT interceptor + AuthGuard | Working |
| 2 | **Role-Based Dashboards** | N/A (frontend-only) | Admin, HOD, Doctor, Nurse, Technician dashboards | Working |
| 3 | **Patient CRUD** | PatientsController + PatientRepository | PatientList + PatientForm | Working |
| 4 | **Patient Search & Filtering** | Search endpoint + MRN check | Search bar + tab filters (Active/Discharged/Reserved) | Working |
| 5 | **Patient Discharge** | Discharge endpoint | Discharge action in patient list | Working |
| 6 | **HD Session Scheduling** | HDScheduleController + HDScheduleRepository | HdSessionForm + HdSessionSchedule | Working |
| 7 | **Schedule Grid (Daily View)** | ScheduleController (daily endpoint) | ScheduleGrid with bed assignments per slot | Working |
| 8 | **Bed Assignment & Management** | BedAssignmentService | BedAssignment component | Working |
| 9 | **Slot Management (CRUD)** | SystemSettingsController | SystemSettings component | Working |
| 10 | **3-Phase Dialysis Workflow** | HDLogController (pre/intra/post endpoints) | DialysisWorkflow (stepper component) | Working |
| 11 | **Pre-Dialysis Assessment** | Save + Complete pre-dialysis | Pre-dialysis form in workflow | Working |
| 12 | **Intra-Dialytic Monitoring** | CRUD for monitoring records | VitalMonitoring component (real-time vitals) | Working |
| 13 | **Post-Dialysis Assessment** | Save + Complete post-dialysis | Post-dialysis form in workflow | Working |
| 14 | **Post-Dialysis Medications** | Medication CRUD on HDLog | Medication entry in post-dialysis | Working |
| 15 | **Patient History & Trends** | PatientHistoryController + Repository | PatientHistory component with vital trends | Working |
| 16 | **Session Details View** | Session details endpoint | SessionDetails component | Working |
| 17 | **Staff Management (CRUD)** | StaffManagementController | StaffManagement component | Working |
| 18 | **User Management (CRUD)** | UserManagementController | UserManagement component | Working |
| 19 | **Audit Logging** | AuditLogsController + Repository | AuditLogs component with filters | Working |
| 20 | **Equipment Usage Tracking** | EquipmentUsageService | EquipmentUsageAlert shared component | Working |
| 21 | **Recurring Session Generation** | RecurringSessionsController + Service | Auto-generation from patient HD cycle | Working |
| 22 | **Reservation System** | ReservationController | Reservation status in patient list | Working |
| 23 | **Missed Appointment Tracking** | Mark missed endpoints | Missed appointment UI in schedule | Working |
| 24 | **Auto-Discharge (Background)** | SessionCompletionService (hosted service) | N/A (automatic) | Working |
| 25 | **Session History Migration** | SessionHistoryBackgroundService | N/A (automatic) | Working |
| 26 | **Bed Conflict Detection** | Bed conflicts endpoint | BedConflictDashboard (admin) | Working |
| 27 | **Bed Naming Configuration** | ConfigurationController + BedFormatterService | Bed formatter in SystemSettings | Working |
| 28 | **Reports (Standard)** | ReportsController (6 report types) | Reports component with charts | Working |
| 29 | **Role-Based Sidebar Navigation** | N/A | SidebarNav (filters menu by role) | Working |
| 30 | **Theme System** | N/A | ThemeService (localStorage-based) | Working |
| 31 | **Staffing Status per Shift** | StaffingStatusController | ShiftSchedule component | Working |

### AI-POWERED FEATURES (IMPLEMENTED - Requires Gemini API Key)

| # | Feature | Backend | Frontend | Status |
|---|---------|---------|----------|--------|
| 32 | **AI Natural Language Queries** | AIQueryController + GeminiClient | AIChat component | Implemented |
| 33 | **AI Scheduling Recommendations** | AIController (recommend endpoint) | AI suggestions in scheduling | Implemented |
| 34 | **AI Risk Assessment** | RiskAssessmentController + Service | RiskAssessment component | Implemented |
| 35 | **AI Report Generation** | ReportGenerationController | ReportGeneration component | Implemented |
| 36 | **AI Analytics Dashboard** | AnalyticsDashboardController + Service | AnalyticsDashboard component | Implemented |
| 37 | **AI Feature Suggestions** | FeatureSuggestionController + Service | FeatureSuggestions (admin) component | Implemented |
| 38 | **AI Form Autocomplete** | FormAutocompleteController + Service | Form prediction integration | Implemented |
| 39 | **AI Settings Management** | AIController (settings endpoints) | AISettings component | Implemented |
| 40 | **Saved Prompts** | AIQueryController (prompts endpoints) | Saved prompts in AI chat | Implemented |
| 41 | **AI Usage Tracking & Cost** | AIUsageLogs table + analytics | Usage stats in analytics dashboard | Implemented |

### PARTIALLY IMPLEMENTED / IN PROGRESS

| # | Feature | What Exists | What's Missing/Incomplete |
|---|---------|-------------|--------------------------|
| 42 | **Syncfusion Schedule Integration** | Demo components (syncfusion-scheduler, syncfusion-grid, advanced-scheduler) exist on branch | Not yet integrated into the main schedule grid; demo/testing phase |
| 43 | **PDF Export (AI Reports)** | Backend `ExportToPdfAsync` endpoint exists | Frontend PDF export may not be fully wired for all report types |
| 44 | **Subscription/Tier System** | SubscriptionService exists in frontend with full API calls, FeatureGuard implemented | No matching backend controller found — appears to be a planned/mock feature |
| 45 | **Advanced Equipment Purchase Tracking** | DB columns exist (`DialysersPurchased`, `BloodTubingPurchased`), migration applied | Frontend UI for purchasing workflow is minimal |

### NOT IMPLEMENTED / PLANNED

| # | Feature | Evidence | Notes |
|---|---------|----------|-------|
| 46 | **Real-Time Updates (WebSocket/SignalR)** | No SignalR hub found | Schedule grid uses polling/manual refresh instead |
| 47 | **Email/SMS Notifications** | No notification service or integration | No appointment reminders, alerts, or discharge notifications |
| 48 | **Multi-Hospital/Multi-Center Support** | Single-center design throughout | No hospital/center entity or switching |
| 49 | **Patient Portal / Self-Service** | No patient-facing routes or auth | Patients cannot view their own schedules |
| 50 | **Insurance / Billing Integration** | No billing models or endpoints | No financial tracking beyond AI cost management |
| 51 | **Lab Results Integration** | `BloodTestDone` flag exists but no lab data model | No integration with laboratory information systems |
| 52 | **Drug Interaction Checking** | Medications tracked but no interaction logic | No pharmacy/drug database integration |
| 53 | **Data Export (Excel/CSV)** | Syncfusion grid has Excel export capability | Not universally available across all data views |
| 54 | **Print Templates** | Basic PDF generation | No dedicated print layouts for session sheets, prescriptions |
| 55 | **Localization (i18n)** | No i18n setup | Single language (English) |
| 56 | **Mobile App** | Responsive web design exists | No native iOS/Android app |
| 57 | **Automated Testing** | No test files found (no spec.ts, no xunit/nunit) | No unit, integration, or e2e tests |
| 58 | **CI/CD Pipeline** | No GitHub Actions, Azure DevOps, or pipeline files | Manual deployment |
| 59 | **Rate Limiting / API Throttling** | No rate limiting middleware | AI endpoints have cost limits but no request throttling |
| 60 | **Data Backup & Recovery** | Azure SQL managed backups only | No application-level backup/restore |

---

## 3. Application Workflow

### 3.1 Overall System Workflow

```
┌─────────────┐     ┌──────────────┐     ┌──────────────────┐
│   LOGIN      │────►│  DASHBOARD   │────►│  ROLE-BASED VIEW │
│  (JWT Auth)  │     │  (Per Role)  │     │                  │
└─────────────┘     └──────────────┘     └──────────────────┘
                           │
          ┌────────────────┼────────────────┐
          ▼                ▼                ▼
   ┌─────────────┐  ┌───────────┐  ┌──────────────┐
   │  PATIENTS   │  │ SCHEDULE  │  │    ADMIN      │
   │ Management  │  │   Grid    │  │  Settings     │
   └─────────────┘  └───────────┘  └──────────────┘
          │                │
          ▼                ▼
   ┌─────────────┐  ┌───────────────┐
   │ HD SESSION  │  │ BED ASSIGNMENT│
   │  Creation   │  │  & Conflicts  │
   └─────────────┘  └───────────────┘
          │
          ▼
   ┌──────────────────────────────────────────┐
   │         3-PHASE TREATMENT WORKFLOW        │
   │                                            │
   │  ┌──────────┐  ┌──────────┐  ┌─────────┐ │
   │  │   PRE-   │─►│  INTRA-  │─►│  POST-  │ │
   │  │ DIALYSIS │  │ DIALYSIS │  │ DIALYSIS│ │
   │  │Assessment│  │Monitoring│  │  Assess │ │
   │  └──────────┘  └──────────┘  └─────────┘ │
   │                                     │      │
   └─────────────────────────────────────┼──────┘
                                         ▼
                                  ┌─────────────┐
                                  │  DISCHARGE   │
                                  │  & History   │
                                  └─────────────┘
```

### 3.2 Patient Lifecycle

```
1. REGISTRATION
   └─► Admin/Doctor creates patient with demographics + HD prescription
       (MRN, Name, Age, Gender, HD Cycle, Frequency, Dialyser details)

2. SCHEDULING
   └─► Create HD session → Assign to Slot + Bed + Doctor + Nurse
   └─► OR: Auto-generate recurring sessions based on HD Cycle
       (e.g., MWF = Monday/Wednesday/Friday)

3. CHECK-IN (Pre-Dialysis)
   └─► Record: Weight, Blood Pressure, Temperature, Access Status
   └─► Complete pre-dialysis assessment → Locks pre-dialysis data

4. TREATMENT (Intra-Dialysis)
   └─► Periodic vital monitoring every 30-60 minutes
       (BP, Heart Rate, BFR, Venous/Arterial Pressure, UF Rate)
   └─► Record interventions, complications, staff initials

5. COMPLETION (Post-Dialysis)
   └─► Record: Post-weight, Post-BP, Total Fluid Removed
   └─► Administer medications → Record post-dialysis meds
   └─► Complete post-dialysis assessment

6. DISCHARGE
   └─► Manual discharge OR auto-discharge (background service)
   └─► Session moved to history automatically

7. HISTORY & ANALYTICS
   └─► View patient treatment history
   └─► Vital sign trends (charts)
   └─► Treatment statistics
   └─► AI-powered risk assessment
```

### 3.3 Scheduling Workflow

```
         ┌─────────────────────────┐
         │   DAILY SCHEDULE VIEW   │
         │  (Schedule Grid Page)   │
         └────────────┬────────────┘
                      │
        ┌─────────────┼──────────────┐
        ▼             ▼              ▼
  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐
  │  SLOT 1  │  │  SLOT 2  │  │  SLOT 3  │  │  SLOT 4  │
  │ Morning  │  │Afternoon │  │ Evening  │  │  Night   │
  │06:00-10:00│ │11:00-15:00│ │16:00-20:00│ │21:00-01:00│
  └──────────┘  └──────────┘  └──────────┘  └──────────┘
       │
       ▼
  ┌──────────────────────────┐
  │  BEDS (1-10 per slot)    │
  │                          │
  │  Bed 1: [Patient A] ✅   │  ← Scheduled
  │  Bed 2: [Patient B] 🔵   │  ← In Treatment
  │  Bed 3: [Empty]    ⬜    │  ← Available
  │  Bed 4: [Patient C] ✅   │  ← Discharged
  │  ...                     │
  └──────────────────────────┘

Session Status Flow:
  Scheduled → In Treatment → Completed → Discharged → History
```

### 3.4 HD Session Data Flow

```
┌──────────────────┐     ┌──────────────────┐     ┌──────────────────┐
│    HDSchedule     │────►│      HDLog        │────►│  IntraDialytic   │
│  (Session record) │     │ (Treatment data)  │     │    Records       │
│                   │     │                   │     │  (Vital entries) │
│ - PatientID       │     │ - Pre-dialysis    │     │ - BP, HR, Temp   │
│ - SessionDate     │     │ - Post-dialysis   │     │ - BFR, UF Rate   │
│ - Slot + Bed      │     │ - Phase tracking  │     │ - Pressures      │
│ - Prescription    │     │ - Status          │     │ - Interventions  │
│ - Staff assigned  │     │                   │     │                  │
└──────────────────┘     └──────────────────┘     └──────────────────┘
                                   │
                                   ▼
                          ┌──────────────────┐
                          │  PostDialysis    │
                          │  Medications     │
                          │ - Med name/dose  │
                          │ - Route          │
                          │ - Given by/time  │
                          └──────────────────┘
```

---

## 4. Database Schema & ERD

### 4.1 Entity Relationship Diagram

```
                              ┌──────────┐
                              │  Users   │
                              │──────────│
                              │ UserID   │◄──── AuditLogs.UserID
                              │ Username │
                              │ Role     │
                              └──────────┘

                              ┌──────────┐
                              │  Slots   │
                              │──────────│
          ┌──────────────────►│ SlotID   │◄──────────────────┐
          │                   │ SlotName │                    │
          │                   │ Capacity │                    │
          │                   └──────────┘                    │
          │                        ▲                          │
          │                        │                          │
     ┌────┴─────┐           ┌──────┴──────┐          ┌───────┴──────┐
     │  Staff   │           │ HDSchedule  │          │BedAssignments│
     │──────────│           │─────────────│          │──────────────│
     │ StaffID  │◄──────────│ AssignedDoc │          │ AssignmentID │
     │ Name     │◄──────────│ AssignedNrs │          │ PatientID    │
     │ Role     │           │ ScheduleID  │          │ SlotID       │
     │AssignSlot│───────────│ PatientID   │──┐       │ BedNumber    │
     └──────────┘           │ SessionDate │  │       └──────────────┘
                            │ SlotID      │  │              ▲
                            │ BedNumber   │  │              │
                            │ Status      │  │       ┌──────┴──────┐
                            └──────┬──────┘  │       │  Patients   │
                                   │         │       │─────────────│
                    ┌──────────────┤         └──────►│ PatientID   │
                    │              │                  │ MRN         │
                    ▼              ▼                  │ Name        │
              ┌──────────┐  ┌───────────────┐        │ HDCycle     │
              │  HDLogs  │  │IntraDialytic  │        │ IsActive    │
              │──────────│  │  Records      │        └──────┬──────┘
              │ LogID    │  │───────────────│               │
              │ PatientID│  │ RecordID      │               │
              │ScheduleID│  │ ScheduleID    │               ▼
              │ Phase    │  │ BP, HR, BFR   │        ┌──────────────┐
              └────┬─────┘  │ UF, Pressures │        │PatientActivity│
                   │        └───────────────┘        │    Log       │
                   ▼                                  └──────────────┘
           ┌──────────────┐
           │PostDialysis  │       ┌───────────────────┐
           │ Medications  │       │EquipmentUsageAlert│
           │──────────────│       │───────────────────│
           │ MedicationID │       │ AlertID           │
           │ HDLogID      │       │ PatientID         │
           │ MedName/Dose │       │ ScheduleID        │
           └──────────────┘       │ EquipmentType     │
                                  │ Severity          │
                                  └───────────────────┘

     ┌────────────┐    ┌───────────┐    ┌──────────────────┐
     │ AISettings │    │AIUsageLogs│    │AIFeatureSuggestions│
     │────────────│    │───────────│    │──────────────────│
     │ Id         │    │ Id        │    │ Id               │
     │ AIEnabled  │    │ Timestamp │    │ FeatureTitle     │
     │ CostLimits │    │ Provider  │    │ Category         │
     │ ApiKey     │    │ Tokens    │    │ Priority         │
     └────────────┘    │ Cost      │    │ ImpactScore      │
                       └───────────┘    └──────────────────┘
```

### 4.2 Complete Table Summary

| Table | Rows/Columns | Purpose |
|-------|-------------|---------|
| **Users** | 7 columns | System users & authentication |
| **Slots** | 6 columns | Dialysis shift time slots (Morning, Afternoon, Evening, Night) |
| **Staff** | 8 columns | Medical staff (Doctors, Nurses, Technicians, HOD) |
| **Patients** | 25+ columns | Patient demographics + HD prescription |
| **HDSchedule** | 60+ columns | Central table — session scheduling, treatment data, all phases |
| **BedAssignments** | 8 columns | Bed allocation per slot per day |
| **HDLogs** | 35+ columns | Treatment logs with pre/post dialysis data |
| **IntraDialyticRecords** | 20+ columns | Periodic vital sign monitoring during treatment |
| **PostDialysisMedications** | 7 columns | Medications administered post-dialysis |
| **PatientActivityLog** | 10 columns | Activity tracking (late, missed, rescheduled, discharged) |
| **AuditLogs** | 11 columns | System audit trail (all user actions) |
| **EquipmentUsageAlerts** | 10 columns | Dialyser/Blood Tubing reuse alerts |
| **TreatmentAlerts** | 12 columns | Clinical treatment alerts during sessions |
| **PatientHistory** | 30+ columns | Archived completed sessions |
| **AISettings** | 17 columns | AI feature configuration & cost tracking |
| **AIUsageLogs** | 13 columns | AI API call logs with token/cost tracking |
| **AIFeatureSuggestions** | 16 columns | AI-generated feature improvement suggestions |
| **AutocompleteCache** | 8 columns | Cached AI form predictions |
| **SavedPrompts** | 6 columns | User-saved AI query prompts |

### 4.3 Key Relationships

| Parent | Child | Relationship | FK Column |
|--------|-------|-------------|-----------|
| Patients | HDSchedule | 1:N | PatientID |
| Patients | HDLogs | 1:N | PatientID |
| Patients | BedAssignments | 1:N | PatientID |
| Patients | IntraDialyticRecords | 1:N | PatientID |
| Patients | PatientActivityLog | 1:N | PatientID |
| Patients | EquipmentUsageAlerts | 1:N | PatientID |
| Slots | HDSchedule | 1:N | SlotID |
| Slots | BedAssignments | 1:N | SlotID |
| Slots | Staff | 1:N | AssignedSlot |
| Staff | HDSchedule (Doctor) | 1:N | AssignedDoctor |
| Staff | HDSchedule (Nurse) | 1:N | AssignedNurse |
| HDSchedule | HDLogs | 1:1 | ScheduleID |
| HDSchedule | IntraDialyticRecords | 1:N | ScheduleID |
| HDSchedule | PostDialysisMedications | 1:N | ScheduleID |
| HDSchedule | TreatmentAlerts | 1:N | ScheduleID |
| Users | AuditLogs | 1:N | UserID |

---

## 5. API Reference Summary

### 5.1 Controllers & Endpoint Count

| Controller | Endpoints | Auth Required | Description |
|-----------|-----------|---------------|-------------|
| AuthController | 4 | No (login) / Yes | Authentication & token management |
| PatientsController | 10 | Yes | Patient CRUD & search |
| HDScheduleController | 17 | Yes | Session scheduling & management |
| ScheduleController | 7 | Yes | Daily schedule, bed availability, discharge |
| HDLogController | 13 | Yes | Treatment log CRUD & workflow phases |
| PatientHistoryController | 4 | Yes | Patient history & trends |
| PatientActivityController | 6 | Yes | Activity logging (late, reschedule, etc.) |
| RecurringSessionsController | 2 | Yes | Auto-generate recurring sessions |
| ReservationController | 7 | Yes | Reservation management |
| StaffManagementController | 10 | Yes | Staff CRUD & assignment |
| UserManagementController | 7 | Yes (Admin) | User CRUD & password management |
| SystemSettingsController | 5 | Yes (Admin) | Slots, beds, system parameters |
| ConfigurationController | 3 | Yes | Bed naming configuration |
| AuditLogsController | 8 | Yes | Audit log queries & statistics |
| ReportsController | 6 | Yes | Standard reports (volume, occupancy, etc.) |
| StaffingStatusController | 2 | Yes | Shift staffing overview |
| AIController | 5 | Yes | AI settings & recommendations |
| AIQueryController | 5 | Yes | Natural language queries & saved prompts |
| RiskAssessmentController | 4 | Yes | AI-powered risk assessment |
| ReportGenerationController | 6 | Yes | AI-powered report generation |
| AnalyticsDashboardController | 7 | Yes | AI analytics & cost tracking |
| FeatureSuggestionController | 4 | Yes | AI feature suggestions |
| FormAutocompleteController | 3 | Yes | AI form predictions |
| AdminFixController | 1 | Yes (Admin) | Data fix utilities |
| **TOTAL** | **~145 endpoints** | | |

### 5.2 Key API Workflows

#### Create a Patient & Schedule Session
```
POST /api/patients                    → Create patient
POST /api/hdschedule                  → Create HD session
POST /api/schedule/validate-bed-assignment → Validate bed
GET  /api/schedule/daily?date=...     → View daily schedule
```

#### Run a Treatment Session
```
PUT  /api/hdlog/{id}/save-pre-dialysis      → Save pre-dialysis data
POST /api/hdlog/{id}/complete-pre-dialysis  → Lock pre-dialysis
POST /api/hdlog/{id}/intra-dialytic         → Add monitoring record (repeat)
POST /api/hdlog/{id}/start-post-dialysis    → Begin post-dialysis
PUT  /api/hdlog/{id}/save-post-dialysis     → Save post-dialysis data
POST /api/hdlog/{id}/medications            → Add medication
POST /api/hdlog/{id}/complete-post-dialysis → Complete & discharge
```

#### Auto-Generate Recurring Sessions
```
POST /api/recurring-sessions/generate/{patientId}  → Generate future sessions
GET  /api/reservation/patients-status               → View reservation status
POST /api/reservation/activate/{patientId}          → Activate a reserved session
```

---

## 6. Frontend Architecture

### 6.1 Module Structure

```
src/app/
├── core/
│   ├── guards/
│   │   ├── auth.guard.ts           # Role-based route protection
│   │   └── feature.guard.ts        # Subscription feature gating
│   ├── interceptors/
│   │   └── jwt.interceptor.ts      # Adds Bearer token to API requests
│   ├── models/
│   │   ├── patient.model.ts
│   │   ├── schedule.model.ts
│   │   └── user.model.ts
│   └── services/
│       ├── auth.service.ts         # Login, logout, token management
│       ├── patient.service.ts      # Patient API calls
│       ├── schedule.service.ts     # Schedule API calls
│       ├── reservation.service.ts  # Reservation API calls
│       ├── subscription.service.ts # (Planned) Subscription management
│       └── theme.service.ts        # UI theme management
├── features/
│   ├── auth/login/                 # Login page
│   ├── dashboard/                  # 5 role-based dashboards
│   ├── patients/
│   │   ├── patient-list/           # Tabbed patient list
│   │   ├── patient-form/           # Create/Edit patient
│   │   ├── patient-history/        # Session history + trends
│   │   ├── hd-session-form/        # Schedule HD session
│   │   ├── session-details/        # View session details
│   │   ├── post-schedule/          # Post-dialysis entry
│   │   ├── patient-info-dialog/    # Quick patient info popup
│   │   └── vital-monitoring/       # Intra-dialytic monitoring
│   └── schedule/
│       ├── schedule-grid/          # Main schedule grid (daily)
│       ├── hd-session-schedule/    # Create/Edit sessions
│       ├── dialysis-workflow/      # 3-phase treatment stepper
│       ├── bed-assignment/         # Bed assignment UI
│       └── vital-monitoring/       # Vital signs monitoring
├── components/
│   ├── user-management/            # User CRUD (admin)
│   ├── staff-management/           # Staff CRUD (admin)
│   ├── system-settings/            # Slots, beds configuration
│   ├── ai-settings/                # AI configuration
│   ├── ai-chat/                    # Natural language queries
│   ├── risk-assessment/            # AI risk assessment
│   ├── report-generation/          # AI report generation
│   ├── analytics-dashboard/        # AI analytics
│   ├── reports/                    # Standard reports
│   ├── audit-logs/                 # Audit log viewer
│   ├── shift-schedule/             # Shift staffing view
│   └── syncfusion/                 # Syncfusion demo components
└── shared/
    └── components/
        ├── sidebar-nav/            # Role-based navigation
        ├── breadcrumb/             # Breadcrumb navigation
        └── equipment-usage-alert/  # Equipment alert overlay
```

### 6.2 UI Libraries Used

| Library | Usage |
|---------|-------|
| **Angular Material** | Forms, dialogs, tables, tabs, steppers, cards, snackbars, progress bars, icons, tooltips, datepickers |
| **Syncfusion EJ2** | Data grids (with Excel/PDF export), Schedule calendar, dropdowns, buttons, notifications, popups |
| **Chart.js + ng2-charts** | Line charts (vital trends), bar charts (reports), doughnut/pie charts |
| **jsPDF** | PDF generation for reports |

### 6.3 Key Frontend Patterns

- **Standalone Components** (Angular 20 — no NgModules)
- **Lazy Loading** for all feature routes
- **RxJS BehaviorSubjects** for state management (no NgRx)
- **JWT Interceptor** for automatic token attachment
- **AuthGuard** with role-based access
- **Environment-based API URLs** (dev: localhost:5000, prod: Azure)
- **Responsive Design** with mobile-first approach

---

## 7. Backend Architecture

### 7.1 Project Structure

```
Backend/
├── Controllers/        # 24 API controllers (~145 endpoints)
├── Models/             # Entity classes, DTOs, request/response models
├── Repositories/       # 10 repository interfaces + implementations
├── Services/           # 17 services (including 2 background services)
├── Data/
│   ├── DapperContext.cs           # Database connection (Dapper)
│   ├── DatabaseInitializer.cs     # Schema creation & migrations
│   └── SQLServer_Schema.sql       # Full SQL schema
├── Migrations/         # SQL migration files
├── DTOs/               # Data Transfer Objects
└── Program.cs          # App startup, DI, middleware config
```

### 7.2 Architecture Pattern

```
Controller → Service → Repository → Database (Dapper → SQL Server)
     │            │
     │            └──► AI Service → Gemini API
     │
     └──► DTOs (Request/Response validation)
```

- **Dapper ORM**: Raw SQL with parameterized queries (no Entity Framework)
- **Repository Pattern**: Each entity has interface + implementation
- **Service Layer**: Business logic separation from controllers
- **Background Services**: Auto-discharge (SessionCompletionService), History migration (SessionHistoryBackgroundService)

### 7.3 Key Backend Patterns

- **JWT Authentication** with configurable secret/issuer/audience
- **BCrypt** password hashing
- **CORS** configured for Angular dev + Azure production
- **Swagger/OpenAPI** documentation in all environments
- **Scoped DI** for repositories and services
- **Singleton DI** for DapperContext
- **HttpClient factory** for Gemini API client

---

## 8. Authentication & Authorization

### 8.1 Authentication Flow

```
┌─────────┐    POST /api/auth/login     ┌──────────┐
│  Client  │ ──────────────────────────► │  Server  │
│ (Angular)│    {username, password}     │ (.NET)   │
└─────────┘                              └──────────┘
                                              │
                                    BCrypt.Verify(password, hash)
                                              │
                                         ┌────┴────┐
                                         │  Valid? │
                                         └────┬────┘
                                        Yes   │   No
                                         ┌────┴────┐
                                         │JWT Token│──► 401 Unauthorized
                                         └─────────┘
                                              │
                                    {token, role, username, userId}
                                              │
┌─────────┐    Store in localStorage    ◄─────┘
│  Client  │ ─────────────────────────►
│ (Angular)│    Attach to all requests
└─────────┘    via JWT Interceptor
```

### 8.2 Role Permissions Matrix

| Feature | Admin | HOD | Doctor | Nurse | Technician |
|---------|:-----:|:---:|:------:|:-----:|:----------:|
| Dashboard | Admin | HOD | Doctor | Nurse | Tech |
| View Patients | Yes | Yes | Yes | Yes | Yes |
| Create/Edit Patients | Yes | Yes | Yes | No | No |
| Discharge Patients | Yes | Yes | Yes | No | No |
| Schedule Sessions | Yes | Yes | Yes | Yes | No |
| Treatment Workflow | Yes | Yes | Yes | Yes | No |
| Vital Monitoring | Yes | Yes | Yes | Yes | Yes |
| View Reports | Yes | Yes | Yes | No | No |
| Staff Management | Yes | Yes | No | No | No |
| User Management | Yes | No | No | No | No |
| System Settings | Yes | No | No | No | No |
| AI Settings | Yes | No | No | No | No |
| Audit Logs | Yes | Yes | No | No | No |

---

## 9. AI Integration

### 9.1 Architecture

```
┌─────────────┐     ┌──────────────┐     ┌──────────────────┐
│  Frontend    │────►│  Backend     │────►│  Google Gemini   │
│  AI Chat     │     │  AIService   │     │  API             │
│  Components  │     │  GeminiClient│     │  (gemini-pro)    │
└─────────────┘     └──────────────┘     └──────────────────┘
                           │
                    ┌──────┴──────┐
                    │ AISettings  │  ← Cost limits, feature toggles
                    │ AIUsageLogs │  ← Token/cost tracking per request
                    └─────────────┘
```

### 9.2 AI Features

| Feature | Endpoint | What it Does |
|---------|----------|-------------|
| **Natural Language Queries** | `/api/ai-query/natural-query` | Ask questions about schedules, patients in plain English |
| **Scheduling Recommendations** | `/api/ai/schedule/recommend` | AI suggests optimal slot/bed/time for a patient |
| **Risk Assessment** | `/api/risk-assessment/patient/{id}` | Analyze patient risk factors and generate risk score |
| **Report Generation** | `/api/reports/daily`, `/weekly`, etc. | AI-generated daily/weekly/patient/custom reports |
| **Analytics Dashboard** | `/api/analytics/*` | Usage metrics, cost analytics, performance, trends |
| **Feature Suggestions** | `/api/feature-suggestions/analyze` | AI analyzes system and suggests improvements |
| **Form Autocomplete** | `/api/form-autocomplete/predict-session` | Predict form field values based on patient history |
| **Saved Prompts** | `/api/ai-query/saved-prompts` | Save and reuse frequent AI queries |

### 9.3 Cost Management

- **Daily Cost Limit**: Configurable (default $10)
- **Monthly Cost Limit**: Configurable (default $250)
- **Per-Request Logging**: Input/output tokens, cost, processing time
- **Auto-Reset**: Daily and monthly counters reset automatically
- **Admin Control**: Enable/disable individual AI features

---

## 10. Deployment Architecture

### 10.1 Current Production Setup

```
┌──────────────────────────────────────────────────────────┐
│                        AZURE                              │
│                                                           │
│  ┌─────────────────────┐    ┌──────────────────────────┐ │
│  │  Azure Static       │    │  Azure App Service       │ │
│  │  Web Apps           │    │  (.NET 8 API)            │ │
│  │  (Angular Frontend) │───►│                          │ │
│  │                     │    │  hds-dev-api.            │ │
│  │  lively-pond-...    │    │  azurewebsites.net       │ │
│  │  .azurestaticapps.  │    │                          │ │
│  │  net                │    └────────────┬─────────────┘ │
│  └─────────────────────┘                 │               │
│                                          ▼               │
│  ┌───────────────────────┐    ┌──────────────────────┐   │
│  │  Custom Domain        │    │  Azure SQL Database  │   │
│  │  dev.dialyzeflow.com  │    │  (SQL Server)        │   │
│  │  (Frontend)           │    │                      │   │
│  └───────────────────────┘    │  hds-dev-sqlserver-  │   │
│                               │  cin.database.       │   │
│                               │  windows.net         │   │
│                               └──────────────────────┘   │
│                                                           │
│  ┌───────────────────────┐                               │
│  │  Google Gemini API    │ ◄─── AI features              │
│  │  (External)           │                               │
│  └───────────────────────┘                               │
└──────────────────────────────────────────────────────────┘
```

### 10.2 Environment Configuration

| Environment | Frontend URL | Backend URL | Database |
|-------------|-------------|-------------|----------|
| **Development** | http://localhost:4200 | http://localhost:5000 | Azure SQL (dev) |
| **Production** | https://dev.dialyzeflow.com | https://hds-dev-api.azurewebsites.net | Azure SQL (dev) |

---

## 11. Known Issues & Gaps

### Critical Gaps

1. **No Automated Tests**: Zero unit tests, integration tests, or e2e tests exist for either frontend or backend. Any code change risks regressions.

2. **No CI/CD Pipeline**: No GitHub Actions, Azure DevOps, or any automated deployment pipeline. Deployments are manual.

3. **No Real-Time Updates**: The schedule grid relies on manual refresh or polling. No WebSocket/SignalR for real-time bed status changes.

4. **Subscription System is Frontend-Only**: The `SubscriptionService` makes API calls to endpoints (`/subscription/*`) that don't exist in the backend. This feature is a shell/planned.

### Moderate Issues

5. **Database Schema Drift**: Multiple schema files exist (SQLite, SQL Server, C# migrations, SQL migration files) with slight column name/type inconsistencies between them.

6. **HDSchedule Table Bloat**: The `HDSchedule` table has 60+ columns including pre/intra/post dialysis data, medications, and alerts all in one table. This could benefit from normalization.

7. **No Input Validation Framework**: Backend controllers do basic null checks but lack a systematic validation framework (e.g., FluentValidation).

8. **Hardcoded Bed Limit**: Bed numbers are constrained to 1-10 via CHECK constraint in the database. This is not configurable without schema changes.

9. **Connection String in Code**: Azure SQL credentials appear in `appsettings.Development.json` which is committed to Git.

### Minor Issues

10. **Syncfusion Integration In-Progress**: Demo/test components exist on the `syncfusion-integration` branch but aren't yet replacing the main schedule grid.

11. **No Pagination**: Several list endpoints return all records without server-side pagination (patients, schedules, audit logs).

12. **No Caching Strategy**: No Redis, in-memory cache, or output caching configured for frequently accessed data.

---

## 12. Recommendations

### High Priority

| # | Recommendation | Why |
|---|---------------|-----|
| 1 | **Add automated tests** (at least for critical workflows) | Any change can break existing functionality silently |
| 2 | **Set up CI/CD** (GitHub Actions → Azure) | Manual deployment is error-prone and slow |
| 3 | **Move secrets to Azure Key Vault** | Credentials in appsettings are a security risk |
| 4 | **Add SignalR for real-time updates** | Schedule grid needs live updates when beds are assigned/discharged |
| 5 | **Add server-side pagination** | Performance will degrade as data grows |

### Medium Priority

| # | Recommendation | Why |
|---|---------------|-----|
| 6 | **Implement the Subscription backend** or remove it from frontend | Dead code creates confusion |
| 7 | **Normalize HDSchedule table** | 60+ columns is hard to maintain; separate pre/post data into child tables |
| 8 | **Add FluentValidation** | Consistent request validation across all endpoints |
| 9 | **Add response caching** for read-heavy endpoints | Better performance for dashboard/schedule views |
| 10 | **Complete Syncfusion migration** | Leverage Syncfusion Scheduler for better UX than custom grid |

### Low Priority

| # | Recommendation | Why |
|---|---------------|-----|
| 11 | Add email/SMS notifications | Appointment reminders improve patient attendance |
| 12 | Add localization (i18n) | Support multiple languages for wider adoption |
| 13 | Add data export to all list views | Users expect Excel/CSV export everywhere |
| 14 | Consider mobile app | Nurses/doctors need mobile access during rounds |
| 15 | Add rate limiting middleware | Protect API from abuse (especially AI endpoints) |

---

## Appendix A: Default Login Credentials

| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123 | Admin |
| hod | Admin@123 | HOD |
| doctor1 | Admin@123 | Doctor |
| nurse1 | Admin@123 | Nurse |
| tech1 | Admin@123 | Technician |

## Appendix B: Default Slots

| Slot ID | Name | Time | Default Beds |
|---------|------|------|-------------|
| 1 | Morning | 06:00 - 10:00 | 10 |
| 2 | Afternoon | 11:00 - 15:00 | 10 |
| 3 | Evening | 16:00 - 20:00 | 10 |
| 4 | Night | 21:00 - 01:00 | 10 |

## Appendix C: Session Status Flow

```
Scheduled → In Treatment → Completed → Discharged → Moved to History
    │                                       ▲
    └──── Missed (with reason) ─────────────┘
```

---

*This document was generated by analyzing the complete codebase including 24 backend controllers (~145 endpoints), 10 repositories, 17 services, 19 database tables, and 50+ Angular components.*
