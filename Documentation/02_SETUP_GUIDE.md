# Hemodialysis Scheduler - Complete Setup Guide

## 📋 Prerequisites

Before starting, ensure you have the following installed:

### Required Software

| Software | Version | Download Link | Purpose |
|----------|---------|--------------|---------|
| **.NET SDK** | 8.0+ | https://dotnet.microsoft.com/download | Backend API |
| **Node.js** | 18+ | https://nodejs.org/ | Frontend build tools |
| **SQL Server** | 2019+ | https://www.microsoft.com/sql-server | Database |
| **SSMS** | Latest | https://aka.ms/ssmsfullsetup | Database management |
| **VS Code** or **Visual Studio** | Latest | https://code.visualstudio.com/ | Code editor |
| **Git** | Latest | https://git-scm.com/ | Version control |

### Verify Installations

```powershell
# Check .NET SDK
dotnet --version
# Expected: 8.0.x or higher

# Check Node.js
node --version
# Expected: v18.x or higher

# Check npm
npm --version
# Expected: 9.x or higher

# Check SQL Server
sqlcmd -S localhost -Q "SELECT @@VERSION"
# Expected: SQL Server version info

# Check Git
git --version
# Expected: git version x.x.x
```

---

## 🗄️ Part 1: Database Setup

### Step 1: Create Database

#### Option A: Using SQL Server Management Studio (SSMS)
1. Open SSMS
2. Connect to your SQL Server instance
3. Right-click on "Databases" → New Database
4. Enter name: `HDScheduler`
5. Click OK

#### Option B: Using Command Line
```powershell
sqlcmd -S localhost -Q "CREATE DATABASE HDScheduler"
```

### Step 2: Run Schema Script

```powershell
# Navigate to project root
cd g:\ENSATE\HdScheduler_Cloud\Hemodialysis-scheduler

# Run schema creation script
sqlcmd -S localhost -d HDScheduler -i Database\01_CreateSchema.sql
```

**Expected Output:**
```
Database schema created successfully!
Tables created: 30+
```

### Step 3: Insert Seed Data

```powershell
# Run seed data script
sqlcmd -S localhost -d HDScheduler -i Database\02_SeedData.sql
```

**Expected Output:**
```
Default credentials:
Username: admin
Password: Admin@123
```

### Step 4: Verify Database Setup

```powershell
# Check all tables
sqlcmd -S localhost -d HDScheduler -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'"
```

**Expected Tables:**
- Users
- Patients
- Staff
- HDSchedule
- BedAssignments
- HDLog
- VitalSigns
- Medications
- Equipment
- AuditLogs
- (and more...)

### Troubleshooting Database Issues

**Issue:** Connection failed
```powershell
# Solution: Enable TCP/IP protocol
# 1. Open SQL Server Configuration Manager
# 2. Enable TCP/IP for SQL Server Network Configuration
# 3. Restart SQL Server service
```

**Issue:** Authentication failed
```powershell
# Solution: Check connection string in Backend/appsettings.Development.json
# For Windows Authentication: Trusted_Connection=True
# For SQL Auth: User ID=sa;Password=YourPassword
```

---

## ⚙️ Part 2: Backend API Setup

### Step 1: Navigate to Backend Directory

```powershell
cd Backend
```

### Step 2: Restore NuGet Packages

```powershell
dotnet restore
```

**Expected Output:**
```
Restore completed in 3.45 sec for HDScheduler.API.csproj
```

### Step 3: Configure Connection String

Edit `appsettings.Development.json`:

#### For Local SQL Server (Windows Authentication)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=HDScheduler;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyWith32CharactersMin!",
    "Issuer": "HDSchedulerAPI",
    "Audience": "HDSchedulerClient",
    "ExpiryInMinutes": 1440
  }
}
```

#### For Azure SQL Database
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Database=HDScheduler;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;"
  }
}
```

### Step 4: Build Backend

```powershell
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Step 5: Run Backend API

```powershell
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Step 6: Verify API is Running

Open browser and navigate to:
```
https://localhost:7001/swagger
```

You should see the **Swagger UI** with all API endpoints documented.

### Step 7: Test Authentication

1. In Swagger UI, find `/api/auth/login`
2. Click "Try it out"
3. Enter credentials:
```json
{
  "username": "admin",
  "password": "Admin@123"
}
```
4. Click "Execute"
5. Copy the returned token from the response

**Expected Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "user": {
      "id": 1,
      "username": "admin",
      "role": "Admin"
    }
  }
}
```

### Troubleshooting Backend Issues

**Issue:** Port already in use
```powershell
# Solution: Change port in launchSettings.json
# Or kill process using the port:
netstat -ano | findstr :7001
taskkill /PID <process_id> /F
```

**Issue:** Database connection error
```powershell
# Solution: Verify SQL Server is running
Get-Service MSSQLSERVER
# If stopped, start it:
Start-Service MSSQLSERVER
```

---

## 🎨 Part 3: Frontend Setup

### Step 1: Navigate to Frontend Directory

```powershell
cd ..\Frontend\hd-scheduler-app
```

### Step 2: Install npm Packages

```powershell
npm install
```

**This will install:**
- Angular framework
- Syncfusion components
- Angular Material
- RxJS
- Other dependencies

**Expected Output:**
```
added 1250 packages in 45s
```

### Step 3: Configure Environment

Verify `src/environments/environment.development.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001'  // Backend API URL
};
```

### Step 4: Start Development Server

```powershell
npm start
```

**Expected Output:**
```
✔ Browser application bundle generation complete.
Initial chunk files | Names         | Raw size
main.js             | main          | 34.96 kB
styles.css          | styles        | 2.72 MB

Application bundle generation complete. [10.840 seconds]

▸ Local:   http://localhost:4200/
```

### Step 5: Open Application

Open browser and navigate to:
```
http://localhost:4200
```

### Step 6: Login

Use default credentials:
- **Username:** `admin`
- **Password:** `Admin@123`

### Troubleshooting Frontend Issues

**Issue:** npm install fails
```powershell
# Solution: Clear npm cache
npm cache clean --force
npm install
```

**Issue:** Port 4200 already in use
```powershell
# Solution: Use different port
npm start -- --port 4300
```

**Issue:** API connection error
```powershell
# Solution: Check CORS settings in Backend/Program.cs
# Verify backend is running on https://localhost:7001
```

---

## 🚀 Quick Start Scripts

### Option 1: Manual Start (Two Terminals)

**Terminal 1 - Backend:**
```powershell
cd Backend
dotnet run
```

**Terminal 2 - Frontend:**
```powershell
cd Frontend\hd-scheduler-app
npm start
```

### Option 2: Using PowerShell Script

Create `start-dev.ps1` in project root:

```powershell
# Start Backend in background
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd Backend; dotnet run"

# Wait for backend to start
Start-Sleep -Seconds 10

# Start Frontend
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd Frontend\hd-scheduler-app; npm start"

Write-Host "✅ Backend: https://localhost:7001/swagger" -ForegroundColor Green
Write-Host "✅ Frontend: http://localhost:4200" -ForegroundColor Green
```

Run it:
```powershell
.\start-dev.ps1
```

---

## 🔧 Configuration Guide

### Backend Configuration

#### appsettings.json
- **ConnectionStrings:** Database connection
- **Jwt:** Token configuration
- **Logging:** Log levels
- **AllowedHosts:** CORS settings

#### Program.cs
- **Services:** Dependency injection
- **CORS:** Cross-origin settings
- **Authentication:** JWT setup
- **Swagger:** API documentation

### Frontend Configuration

#### environment.ts
- **production:** false for development
- **apiUrl:** Backend API endpoint

#### angular.json
- **Build configurations**
- **Asset paths**
- **Style configurations**

---

## 📦 Package Installation Summary

### Backend NuGet Packages
```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Dapper" Version="2.1.24" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
<PackageReference Include="System.Data.SqlClient" Version="4.8.6" />
```

### Frontend npm Packages
```json
{
  "@angular/core": "^17.0.0",
  "@angular/material": "^17.0.0",
  "@syncfusion/ej2-angular-schedule": "^24.1.41",
  "@syncfusion/ej2-angular-grids": "^24.1.41",
  "rxjs": "^7.8.1",
  "tslib": "^2.6.2"
}
```

---

## ✅ Verification Checklist

- [ ] SQL Server running
- [ ] Database `HDScheduler` created
- [ ] All tables created (30+)
- [ ] Seed data inserted
- [ ] Backend builds without errors
- [ ] Backend runs on https://localhost:7001
- [ ] Swagger UI accessible
- [ ] Authentication working
- [ ] Frontend builds without errors
- [ ] Frontend runs on http://localhost:4200
- [ ] Login successful
- [ ] Navigation working
- [ ] API calls successful

---

## 🆘 Common Issues & Solutions

### Issue: "Cannot connect to SQL Server"

**Solutions:**
1. Verify SQL Server service is running
2. Check firewall settings
3. Enable TCP/IP protocol
4. Verify connection string

### Issue: "JWT token validation failed"

**Solutions:**
1. Check JWT key in appsettings.json
2. Verify token expiry time
3. Clear browser local storage
4. Re-login

### Issue: "CORS policy error"

**Solutions:**
1. Check CORS settings in Program.cs
2. Verify frontend URL is allowed
3. Check API URL in environment.ts

### Issue: "npm install fails"

**Solutions:**
1. Delete `node_modules` folder
2. Delete `package-lock.json`
3. Run `npm cache clean --force`
4. Run `npm install` again

---

## 📞 Getting Help

### Resources
- **Documentation:** Check `/Documentation` folder
- **Swagger API Docs:** https://localhost:7001/swagger
- **GitHub Issues:** Report bugs and request features
- **Code Comments:** Review inline documentation

### Support Contacts
- **Technical Lead:** [Contact Info]
- **Project Manager:** [Contact Info]
- **DevOps:** [Contact Info]

---

**Next Steps:** Read [03_SYSTEM_ARCHITECTURE.md](03_SYSTEM_ARCHITECTURE.md) to understand the system design.
