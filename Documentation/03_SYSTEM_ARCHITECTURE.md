# Hemodialysis Scheduler - System Architecture

## 🏗️ Architecture Overview

### Architecture Pattern

The HD Scheduler follows a **3-Tier Architecture** with **Clean Architecture Principles**:

```
┌─────────────────────────────────────────────────────────────────┐
│                     PRESENTATION LAYER                           │
│                   (Angular 17 Frontend)                          │
│  ┌────────────┐  ┌──────────────┐  ┌────────────┐             │
│  │ Components │  │   Services   │  │   Guards   │             │
│  │            │  │              │  │            │             │
│  │ - Login    │  │ - Auth       │  │ - Auth     │             │
│  │ - Dashboard│  │ - Patient    │  │ - Role     │             │
│  │ - Schedule │  │ - Schedule   │  └────────────┘             │
│  │ - Patients │  │ - AI         │                              │
│  │ - Workflow │  │ - Reports    │                              │
│  └────────────┘  └──────────────┘                              │
└─────────────────────────────────────────────────────────────────┘
                            ↕ HTTPS/REST API
┌─────────────────────────────────────────────────────────────────┐
│                     BUSINESS LOGIC LAYER                         │
│                   (ASP.NET Core 8.0 API)                        │
│  ┌────────────┐  ┌──────────────┐  ┌────────────┐             │
│  │Controllers │→ │   Services   │→ │Repositories│             │
│  │            │  │              │  │            │             │
│  │ - Auth     │  │ - Auth       │  │ - User     │             │
│  │ - Patients │  │ - Bed Assign │  │ - Patient  │             │
│  │ - Schedule │  │ - HD Cycle   │  │ - Schedule │             │
│  │ - AI       │  │ - AI         │  │ - AI       │             │
│  │ - Reports  │  │ - Reports    │  │ - Audit    │             │
│  └────────────┘  └──────────────┘  └────────────┘             │
└─────────────────────────────────────────────────────────────────┘
                            ↕ Dapper ORM
┌─────────────────────────────────────────────────────────────────┐
│                       DATA LAYER                                 │
│                (Microsoft SQL Server 2019+)                      │
│  ┌──────────────────────────────────────────────────────┐       │
│  │  Tables: Users, Patients, HDSchedule, HDLog,        │       │
│  │          VitalSigns, Medications, Equipment,         │       │
│  │          AuditLogs, AISettings, etc.                 │       │
│  └──────────────────────────────────────────────────────┘       │
└─────────────────────────────────────────────────────────────────┘
```

---

## 📂 Project Structure

### Backend Structure

```
Backend/
├── Controllers/                    # API Endpoints (HTTP Request Handlers)
│   ├── AuthController.cs          # Login, token validation
│   ├── PatientsController.cs      # Patient CRUD operations
│   ├── ScheduleController.cs      # Schedule management
│   ├── HDSessionController.cs     # Treatment sessions
│   ├── VitalSignsController.cs    # Vital monitoring
│   ├── MedicationsController.cs   # Medication tracking
│   ├── EquipmentController.cs     # Equipment management
│   ├── StaffController.cs         # Staff management
│   ├── ReportsController.cs       # Report generation
│   ├── AuditLogsController.cs     # Audit trail
│   ├── AIController.cs            # AI features
│   ├── RiskAssessmentController.cs
│   ├── FormAutocompleteController.cs
│   └── AnalyticsDashboardController.cs
│
├── Services/                       # Business Logic Layer
│   ├── IAuthService.cs / AuthService.cs
│   ├── IBedAssignmentService.cs / BedAssignmentService.cs
│   ├── IHDCycleService.cs / HDCycleService.cs
│   ├── IRecurringSessionService.cs / RecurringSessionService.cs
│   ├── IBedFormatterService.cs / BedFormatterService.cs
│   ├── EquipmentUsageService.cs
│   ├── IAIService.cs / AIService.cs
│   ├── IRiskAssessmentService.cs / RiskAssessmentService.cs
│   ├── IReportGenerationService.cs / ReportGenerationService.cs
│   ├── IFormAutocompleteService.cs / FormAutocompleteService.cs
│   ├── IFeatureSuggestionService.cs / FeatureSuggestionService.cs
│   └── IGeminiClient.cs / GeminiClient.cs
│
├── Repositories/                   # Data Access Layer (Dapper)
│   ├── IUserRepository.cs / UserRepository.cs
│   ├── IPatientRepository.cs / PatientRepository.cs
│   ├── IScheduleRepository.cs / ScheduleRepository.cs
│   ├── IHDLogRepository.cs / HDLogRepository.cs
│   ├── IStaffRepository.cs / StaffRepository.cs
│   ├── IAuditLogRepository.cs / AuditLogRepository.cs
│   ├── IPatientHistoryRepository.cs / PatientHistoryRepository.cs
│   ├── IPatientActivityRepository.cs / PatientActivityRepository.cs
│   └── IAIRepository.cs / AIRepository.cs
│
├── Models/                         # Domain Models
│   ├── User.cs                    # User entity
│   ├── Patient.cs                 # Patient entity
│   ├── HDSchedule.cs              # Schedule entity
│   ├── HDLog.cs                   # Treatment log
│   ├── VitalSigns.cs              # Vital signs
│   ├── Medication.cs              # Medication
│   ├── Equipment.cs               # Equipment
│   ├── Staff.cs                   # Staff member
│   ├── AuditLog.cs                # Audit entry
│   └── AI/                        # AI-related models
│       ├── AISettings.cs
│       ├── RiskAssessment.cs
│       ├── FormSuggestion.cs
│       └── FeatureSuggestion.cs
│
├── DTOs/                          # Data Transfer Objects
│   ├── Auth/
│   │   ├── LoginRequest.cs
│   │   ├── LoginResponse.cs
│   │   └── UserInfoDto.cs
│   ├── Patient/
│   │   ├── PatientDto.cs
│   │   ├── CreatePatientRequest.cs
│   │   └── UpdatePatientRequest.cs
│   ├── Schedule/
│   │   ├── ScheduleDto.cs
│   │   ├── BedAssignmentRequest.cs
│   │   └── SlotDto.cs
│   └── ApiResponse.cs             # Generic API response wrapper
│
├── Data/
│   └── DapperContext.cs           # Database connection management
│
├── Migrations/                     # Database migrations
│   ├── 001_Initial_Schema.sql
│   ├── 002_AI_Feature_Suggestions.sql
│   └── 003_Add_Patient_Activity.sql
│
├── Program.cs                      # Application entry point & configuration
├── appsettings.json               # Configuration
├── appsettings.Development.json   # Dev environment settings
└── HDScheduler.API.csproj         # Project file
```

### Frontend Structure

```
Frontend/hd-scheduler-app/
├── src/
│   ├── app/
│   │   ├── core/                          # Core/Singleton Services
│   │   │   ├── guards/
│   │   │   │   ├── auth.guard.ts         # Route protection
│   │   │   │   └── role.guard.ts         # Role-based access
│   │   │   ├── interceptors/
│   │   │   │   └── auth.interceptor.ts   # JWT token injection
│   │   │   ├── models/                   # TypeScript interfaces
│   │   │   │   ├── user.model.ts
│   │   │   │   ├── patient.model.ts
│   │   │   │   ├── schedule.model.ts
│   │   │   │   ├── vital-signs.model.ts
│   │   │   │   └── ai.model.ts
│   │   │   ├── services/
│   │   │   │   ├── auth.service.ts       # Authentication
│   │   │   │   ├── patient.service.ts    # Patient API
│   │   │   │   ├── schedule.service.ts   # Schedule API
│   │   │   │   └── subscription.service.ts
│   │   │   └── directives/
│   │   │       └── feature.directive.ts  # Feature toggle
│   │   │
│   │   ├── features/                      # Feature Modules
│   │   │   ├── auth/
│   │   │   │   └── login/
│   │   │   │       ├── login.ts
│   │   │   │       ├── login.html
│   │   │   │       └── login.scss
│   │   │   │
│   │   │   ├── dashboard/
│   │   │   │   ├── admin-dashboard/
│   │   │   │   ├── hod-dashboard/
│   │   │   │   ├── doctor-dashboard/
│   │   │   │   └── nurse-dashboard/
│   │   │   │
│   │   │   ├── patients/
│   │   │   │   ├── patient-list/        # Patient table
│   │   │   │   ├── patient-form/        # Add/Edit patient
│   │   │   │   └── patient-history/     # Treatment history
│   │   │   │
│   │   │   ├── schedule/
│   │   │   │   ├── schedule-grid/       # Daily schedule view
│   │   │   │   ├── hd-session-schedule/ # Session management
│   │   │   │   └── hd-session-form/     # Treatment form
│   │   │   │
│   │   │   ├── workflow/
│   │   │   │   └── dialysis-workflow/   # 3-phase workflow
│   │   │   │
│   │   │   └── admin/
│   │   │       ├── user-management/
│   │   │       ├── system-settings/
│   │   │       ├── audit-logs/
│   │   │       └── feature-suggestions/
│   │   │
│   │   ├── services/                      # Feature Services
│   │   │   ├── ai.service.ts
│   │   │   ├── reports.service.ts
│   │   │   ├── user-management.service.ts
│   │   │   ├── staff.service.ts
│   │   │   └── system-settings.service.ts
│   │   │
│   │   ├── components/                    # Shared Components
│   │   │   ├── ai-settings/
│   │   │   ├── ai-chat/
│   │   │   ├── risk-assessment/
│   │   │   ├── vital-monitoring/
│   │   │   ├── session-details/
│   │   │   └── shift-schedule/
│   │   │
│   │   ├── shared/                        # Shared Module
│   │   │   ├── components/
│   │   │   │   ├── sidebar-nav/
│   │   │   │   ├── breadcrumb/
│   │   │   │   └── header/
│   │   │   └── pipes/
│   │   │
│   │   ├── app.ts                         # Root component
│   │   ├── app.html
│   │   ├── app.scss
│   │   ├── app.config.ts                  # App configuration
│   │   └── app.routes.ts                  # Routing configuration
│   │
│   ├── environments/
│   │   ├── environment.ts                 # Production config
│   │   └── environment.development.ts     # Dev config
│   │
│   ├── assets/                            # Static assets
│   ├── styles.scss                        # Global styles
│   └── index.html                         # HTML entry point
│
├── angular.json                           # Angular CLI config
├── package.json                           # npm dependencies
├── tsconfig.json                          # TypeScript config
└── README.md
```

---

## 🔄 Data Flow

### Authentication Flow

```
1. User enters credentials
   ↓
2. Login component → AuthService.login()
   ↓
3. HTTP POST → Backend AuthController.Login()
   ↓
4. AuthService validates credentials (BCrypt)
   ↓
5. JWT token generated
   ↓
6. Token returned to frontend
   ↓
7. Token stored in localStorage
   ↓
8. AuthInterceptor adds token to all API requests
   ↓
9. Backend validates token on protected endpoints
```

### Patient Management Flow

```
1. User opens Patient List page
   ↓
2. PatientList component → PatientService.getPatients()
   ↓
3. HTTP GET → Backend PatientsController.GetAll()
   ↓
4. PatientRepository queries database via Dapper
   ↓
5. Data returned as PatientDto[]
   ↓
6. Component displays data in Syncfusion Grid
   ↓
7. User clicks "Add New Patient"
   ↓
8. Patient Form component opens
   ↓
9. User fills form and submits
   ↓
10. HTTP POST → Backend PatientsController.Create()
   ↓
11. Validation → PatientRepository.Create()
   ↓
12. Database INSERT
   ↓
13. AuditLog entry created
   ↓
14. Success response → Frontend
   ↓
15. Grid refreshes with new data
```

### Dialysis Session Workflow

```
PRE-DIALYSIS PHASE
1. Nurse selects occupied bed
   ↓
2. Opens HD Session Form
   ↓
3. Enters pre-dialysis vitals
   ↓
4. HTTP POST → HDSessionController.StartSession()
   ↓
5. Database: Insert into HDLog (Status: In Progress)

INTRA-DIALYSIS PHASE
6. Nurse adds vital monitoring entries (every 30 mins)
   ↓
7. HTTP POST → HDSessionController.AddVitalSigns()
   ↓
8. AI Risk Assessment triggered (if enabled)
   ↓
9. Alerts shown if vitals are abnormal

POST-DIALYSIS PHASE
10. Nurse enters post-dialysis data
   ↓
11. HTTP PUT → HDSessionController.CompleteSession()
   ↓
12. Database: Update HDLog (Status: Completed)
   ↓
13. Automatic archival to PatientHistory
   ↓
14. Bed released and becomes available
```

---

## 🔐 Security Architecture

### Authentication & Authorization

```
┌──────────────────────────────────────────────────────────┐
│                    Security Layers                        │
├──────────────────────────────────────────────────────────┤
│ 1. HTTPS/TLS Encryption                                  │
│    └─ All API communication encrypted                    │
│                                                           │
│ 2. JWT Token Authentication                              │
│    ├─ Token issued after successful login               │
│    ├─ Token includes: UserId, Username, Role, Expiry    │
│    └─ Token validated on every API request               │
│                                                           │
│ 3. BCrypt Password Hashing                               │
│    ├─ Work factor: 12                                    │
│    ├─ Salt automatically generated                       │
│    └─ One-way hashing (cannot be decrypted)             │
│                                                           │
│ 4. Role-Based Authorization                              │
│    ├─ [Authorize(Roles = "Admin")]                      │
│    ├─ Route-level guards in frontend                    │
│    └─ 5 roles: Admin, HOD, Doctor, Nurse, Technician   │
│                                                           │
│ 5. CORS Policy                                           │
│    ├─ Specific origin allowed (frontend URL)            │
│    ├─ Credentials allowed                               │
│    └─ Specific HTTP methods allowed                     │
│                                                           │
│ 6. SQL Injection Prevention                              │
│    ├─ Parameterized queries (Dapper)                    │
│    └─ No string concatenation in SQL                    │
│                                                           │
│ 7. XSS Protection                                        │
│    ├─ Angular sanitization                              │
│    └─ Content Security Policy headers                   │
└──────────────────────────────────────────────────────────┘
```

### Token Lifecycle

```
Login → Token Generated (24hr expiry)
   ↓
Token stored in localStorage
   ↓
AuthInterceptor adds to Authorization header
   ↓
Backend validates token:
   - Signature valid?
   - Not expired?
   - Issuer matches?
   - Audience matches?
   ↓
If valid: Request processed
If invalid: 401 Unauthorized
   ↓
Frontend AuthGuard catches 401
   ↓
Redirect to login page
   ↓
Token cleared from localStorage
```

---

## 🗃️ Database Schema

### Core Tables

#### Users
```sql
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    FullName NVARCHAR(100),
    Email NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    LastLogin DATETIME2
)
```

#### Patients
```sql
CREATE TABLE Patients (
    PatientId INT PRIMARY KEY IDENTITY(1,1),
    MRN NVARCHAR(20) UNIQUE NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    DateOfBirth DATE,
    Gender NVARCHAR(10),
    ContactNumber NVARCHAR(15),
    Address NVARCHAR(200),
    BloodType NVARCHAR(5),
    DryWeight DECIMAL(5,2),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETDATE()
)
```

#### HDSchedule
```sql
CREATE TABLE HDSchedule (
    ScheduleId INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL,
    BedNumber NVARCHAR(10) NOT NULL,
    ScheduleDate DATE NOT NULL,
    ShiftTime NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    SessionNumber INT,
    TotalSessions INT,
    Frequency NVARCHAR(50),
    CreatedBy INT,
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId)
)
```

#### HDLog (Treatment Sessions)
```sql
CREATE TABLE HDLog (
    LogId INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL,
    ScheduleId INT,
    SessionDate DATE NOT NULL,
    StartTime DATETIME2,
    EndTime DATETIME2,
    PreDialysisWeight DECIMAL(5,2),
    PostDialysisWeight DECIMAL(5,2),
    UltrafiltrationGoal DECIMAL(5,2),
    BloodFlowRate INT,
    DialysateFlowRate INT,
    DialyserModel NVARCHAR(50),
    MachineNumber NVARCHAR(20),
    VascularAccessType NVARCHAR(50),
    Status NVARCHAR(20),
    Complications NVARCHAR(500),
    Notes NVARCHAR(1000),
    CreatedBy INT,
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId)
)
```

### Key Relationships

```
Users (1) ─────── (Many) AuditLogs
                            │
Patients (1) ───┬──── (Many) HDSchedule
                │
                ├──── (Many) HDLog
                │
                ├──── (Many) PatientHistory
                │
                └──── (Many) VitalSigns
                            │
                            └─── (Many) Medications
```

---

## 🔌 API Design Principles

### RESTful Conventions

| Method | Endpoint | Purpose | Status Code |
|--------|----------|---------|-------------|
| GET | /api/patients | Get all patients | 200 OK |
| GET | /api/patients/{id} | Get single patient | 200 OK, 404 Not Found |
| POST | /api/patients | Create patient | 201 Created |
| PUT | /api/patients/{id} | Update patient | 200 OK, 404 Not Found |
| DELETE | /api/patients/{id} | Delete patient | 204 No Content |

### Response Format

**Success Response:**
```json
{
  "success": true,
  "message": "Operation successful",
  "data": {
    // Response data
  }
}
```

**Error Response:**
```json
{
  "success": false,
  "message": "Error description",
  "data": null
}
```

### Error Handling Strategy

```
Controller Layer:
├─ Try-Catch blocks
├─ Validation (ModelState)
└─ Return appropriate HTTP status

Service Layer:
├─ Business logic validation
├─ Throw custom exceptions
└─ Transaction management

Repository Layer:
├─ Database connection handling
├─ SQL exception handling
└─ Data validation
```

---

## 🤖 AI Integration Architecture

### AI Service Layer

```
Frontend AI Service
   ↓ HTTP POST
Backend AIController
   ↓
AIService (Business Logic)
   ↓
┌──────────────────────────────┐
│  GeminiClient (HTTP Client)  │
│  └─ API Key validation       │
│  └─ Request formatting       │
│  └─ Response parsing         │
└──────────────────────────────┘
   ↓ HTTPS
Google Gemini API
   ↓
AI Response
   ↓
AIRepository (Store results)
   ↓
Database (AI tracking tables)
```

### AI Features Architecture

1. **Risk Assessment**
   - Input: Patient history + current vitals
   - Processing: Pattern analysis via Gemini
   - Output: Risk score + recommendations

2. **Form Autocomplete**
   - Input: Partial form data + patient context
   - Processing: Historical data + AI suggestion
   - Output: Suggested values

3. **Feature Suggestions**
   - Input: System usage patterns
   - Processing: AI analysis of workflows
   - Output: Improvement recommendations

---

## 📊 Performance Optimization

### Backend Optimization

1. **Database Query Optimization**
   - Indexed columns for frequent queries
   - Parameterized queries (Dapper)
   - Connection pooling
   - Async/await for I/O operations

2. **Caching Strategy**
   - In-memory caching for static data
   - Redis for distributed caching (future)

3. **API Response Optimization**
   - DTOs to reduce payload size
   - Pagination for large datasets
   - Compression (Gzip)

### Frontend Optimization

1. **Lazy Loading**
   - Route-based code splitting
   - Deferred loading of components

2. **Change Detection**
   - OnPush strategy where applicable
   - Signals for reactive state

3. **Asset Optimization**
   - Minification and bundling
   - Tree shaking
   - AOT compilation

---

## 🚀 Scalability Considerations

### Horizontal Scaling
- Stateless API design
- No in-memory session storage
- JWT tokens (no server-side session)
- Load balancer ready

### Vertical Scaling
- Database indexing for performance
- Connection pooling
- Async operations

### Cloud Deployment
- Azure App Service (Backend)
- Azure Static Web Apps (Frontend)
- Azure SQL Database (Database)
- Azure Application Insights (Monitoring)

---

**Next Steps:** Read [04_FEATURE_GUIDE.md](04_FEATURE_GUIDE.md) for detailed feature documentation.
