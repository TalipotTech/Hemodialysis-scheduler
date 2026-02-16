# Hemodialysis Scheduler - User Help Manual

## 🎯 Quick Start Guide

### System Access
**URL:** Your organization's HD Scheduler web address  
**Login:** Enter username and password provided by your administrator

---

## 👥 User Roles & Access

| Role | Main Responsibilities |
|------|----------------------|
| **Admin** | System configuration, user management, full access |
| **HOD** | Staff oversight, department management, analytics |
| **Doctor** | Patient prescriptions, treatment plans, medical decisions |
| **Nurse** | Patient care, vital monitoring, treatment execution |
| **Technician** | Equipment management, schedule viewing |

---

## 📋 Main Features by Role

### 1. **DASHBOARD** (All Roles)
- View daily statistics and key metrics
- Access quick action cards
- See today's schedule and assigned patients
- Monitor bed occupancy and alerts

**How to Access:** Automatically shown after login

---

### 2. **PATIENT MANAGEMENT** (Admin, Doctor, Nurse)

#### View Patient List
1. Click **"Patients"** in sidebar → **"Patient List"**
2. Use search bar to find patients by name/MRN
3. Filter by status: Active, All, Discharged
4. View patient details with action buttons

#### Add New Patient
1. Click **"Patients"** → **"New Patient"**
2. Fill required fields:
   - First Name, Last Name
   - Gender, Date of Birth
   - Contact Number
   - Medical Record Number (auto-generated)
3. Add medical details (optional): Diagnosis, Blood Type, Allergies
4. Click **"Save Patient"**

#### Edit Patient Information
1. From Patient List, click **Edit** icon (✏️)
2. Update information
3. Click **"Update Patient"**

#### View Patient History
1. From Patient List, click **View** icon (👁️)
2. See complete treatment history
3. View past sessions, vital signs, medications
4. Access session reports

---

### 3. **HD SCHEDULING** (Admin, Doctor, Nurse)

#### Schedule New HD Session
1. From Patient List, click **"Schedule HD"** button
2. Select date and time slot
3. Choose shift (Morning/Evening/Night)
4. Select available bed
5. Enter prescription details:
   - HD Cycle/Duration
   - Blood Flow Rate, Dialysis Flow Rate
   - Dialyser Type
   - Heparin dose
6. Add treatment notes
7. Click **"Schedule Session"**

#### Edit Active Session
1. From Patient List, click **"Schedule HD"** on scheduled patient
2. Modify session details
3. Click **"Update Session"**

#### View HD Schedule Grid
1. Click **"HD Schedule"** → **"Schedule Log"**
2. View daily bed assignments
3. Filter by date, shift, or bed
4. See patient status (Scheduled/In-Progress/Completed/Discharged)

---

### 4. **DIALYSIS TREATMENT WORKFLOW** (Nurse)

#### Complete 3-Phase Treatment Process

**Phase 1: Pre-Dialysis Assessment**
1. Navigate to patient from dashboard
2. Click **"Start Treatment"** or access workflow
3. Record pre-dialysis vitals:
   - Weight, Blood Pressure, Temperature
   - Pulse, Respiratory Rate
4. Document access site condition
5. Note pre-treatment complaints
6. Click **"Next"** to proceed

**Phase 2: Intra-Dialysis Monitoring**
1. Record vital signs every 30-60 minutes:
   - BP, Pulse, Temperature
   - Venous Pressure, TMP
2. Monitor machine parameters
3. Document interventions or complications
4. Administer medications as prescribed
5. Click **"Next"** after session completion

**Phase 3: Post-Dialysis Documentation**
1. Record post-dialysis vitals
2. Enter final weight
3. Document UF removed (ml)
4. Note post-treatment condition
5. Add medications given
6. Record any complications
7. Click **"Complete & Discharge"**

---

### 5. **VITAL SIGNS MONITORING** (Nurse, Technician)

#### Record Vital Signs During Treatment
1. From Patient List or Dashboard, click **"Record Vitals"**
2. Enter current readings:
   - Blood Pressure (systolic/diastolic)
   - Pulse Rate
   - Temperature
   - Respiratory Rate
   - SpO2 (oxygen saturation)
3. Add time stamp (auto-filled)
4. Add notes if needed
5. Click **"Save Vital Signs"**

**Alert System:** System automatically flags abnormal values

---

### 6. **PATIENT DISCHARGE** (Nurse)

#### Discharge Patient After Treatment
1. From Dashboard or Patient List, find completed session
2. Click **"Discharge Patient"** button
3. Confirm discharge in popup dialog
4. System automatically:
   - Moves session to history
   - Frees up the bed
   - Generates session report

---

### 7. **SHIFT SCHEDULE** (Admin, HOD)

#### View Staff Assignments
1. Click **"HD Schedule"** → **"Shift Schedule"**
2. View staff assigned to each shift
3. See nurse-to-patient ratios
4. Check bed assignments by shift

---

### 8. **STAFF MANAGEMENT** (Admin, HOD)

#### Manage Staff Members
1. Click **"Staff Management"** → **"Staff List"**
2. **Add New Staff:**
   - Click **"Add Staff"**
   - Fill: Name, Role, Contact, Shift
   - Click **"Save"**
3. **Edit Staff:** Click edit icon, modify, save
4. **View Assignments:** See current workload

#### Check Staffing Status
1. Click **"Staffing Status"**
2. View on-duty staff by shift
3. Monitor staff availability
4. Check coverage gaps

---

### 9. **USER MANAGEMENT** (Admin Only)

#### Create User Account
1. Click **"User Management"**
2. Click **"Add User"**
3. Enter:
   - Username (unique)
   - Password (secure)
   - Role (Admin/HOD/Doctor/Nurse/Technician)
   - Full Name
4. Click **"Create User"**

#### Edit/Deactivate Users
1. From User Management list
2. Click **Edit** to modify details
3. Click **Deactivate** to disable access
4. Reset password if needed

---

### 10. **REPORTS & ANALYTICS** (Admin, HOD, Doctor)

#### Generate Reports
1. Click **"Reports"** in sidebar
2. Select report type:
   - Patient Treatment Summary
   - Monthly Session Statistics
   - Bed Utilization Report
   - Staff Performance
3. Choose date range
4. Click **"Generate Report"**
5. View on screen or download PDF/Excel

---

### 11. **AI-POWERED FEATURES** (Admin, HOD, Doctor, Nurse)

#### AI Assistant (Chat)
1. Click **"AI Tools"** → **"AI Assistant"**
2. Type your question about:
   - Treatment guidelines
   - Patient care queries
   - Clinical decision support
3. Receive AI-generated responses
4. View suggested references

#### Risk Assessment
1. Click **"AI Tools"** → **"Risk Assessment"**
2. Select patient
3. Review AI-generated risk factors
4. View recommendations
5. Document follow-up actions

---

## 🔍 Common Tasks Quick Reference

### Search for a Patient
- Use search bar in Patient List
- Enter name, MRN, or contact number
- Results appear instantly

### Check Bed Availability
- Open HD Schedule Grid
- View color-coded bed status:
  - 🟢 Green = Available
  - 🟡 Yellow = Scheduled
  - 🔴 Red = Occupied
  - ⚫ Grey = Maintenance

### View Today's Patients (Nurse/Doctor)
- Dashboard shows assigned patients automatically
- Click patient card to access details
- Use quick action buttons for common tasks

### Record Emergency Notes
- Open patient record
- Click **"Add Note"**
- Select "Urgent" priority
- Document and save

### Access Patient Medical History
- Open Patient List
- Click **Medical Records** icon (📋)
- View diagnoses, allergies, past treatments
- Review lab results and medications

---

## ⚙️ System Settings & Preferences

### Change Theme
1. Click profile icon (top-right)
2. Select **"Theme"**
3. Choose from available themes:
   - Default Blue
   - Modern Dark
   - Light Professional
4. Theme applies immediately

### Update Profile
1. Click username (top-right)
2. Select **"Profile"**
3. Update:
   - Display name
   - Contact information
   - Notification preferences
4. Click **"Save Changes"**

### Logout
1. Click username or menu icon
2. Select **"Logout"**
3. Confirm if prompted

---

## 🚨 Alerts & Notifications

### Alert Types
- 🔴 **Critical:** Abnormal vital signs, equipment alarms
- 🟡 **Warning:** Upcoming appointments, medication due
- 🔵 **Info:** System updates, general notices

### View Alerts
- Bell icon in header shows count
- Click to view all alerts
- Click alert to view details
- Mark as read after addressing

---

## 🆘 Troubleshooting

### Cannot Login
- Verify username/password (case-sensitive)
- Check with administrator if account is active
- Clear browser cache and retry

### Session Timeout
- System logs out after 30 minutes inactivity
- Save work frequently
- Login again to continue

### Missing Data
- Refresh page (F5)
- Check if filters are applied
- Verify date range selection

### Unable to Save
- Check all required fields (marked with *)
- Ensure data format is correct (dates, numbers)
- Check network connection

### Button Not Working
- Verify you have permission for that action
- Check if patient status allows the action
- Refresh page and retry

---

## 📱 Mobile Access

The system is mobile-responsive:
- Access from tablets/smartphones
- Automatic layout adjustment
- Full functionality on mobile devices
- Touch-friendly interface

---

## 🔐 Security Best Practices

1. **Never share your login credentials**
2. **Logout when leaving workstation**
3. **Use strong passwords** (8+ characters, mix of letters/numbers/symbols)
4. **Report suspicious activity** to admin immediately
5. **Lock screen** when stepping away
6. **Don't write down passwords**

---

## 📞 Support & Help

### Get Help
- **In-app:** Click **"Help"** icon (?) in any screen
- **Technical Support:** Contact your IT department
- **Clinical Questions:** Refer to clinical supervisor
- **System Training:** Request from administrator

### Feedback
- Click **"Feedback"** in menu
- Report bugs or suggest improvements
- Help improve the system

---

## 📚 Additional Resources

### Training Videos
Access from **Help** menu → **Training Resources**

### Quick Reference Cards
Download printable guides for common tasks

### FAQs
Check frequently asked questions in Help section

---

## 🎓 Tips for Efficient Use

✅ **Use keyboard shortcuts** (where available)  
✅ **Save drafts regularly** to avoid data loss  
✅ **Use filters and search** to find data quickly  
✅ **Review alerts daily** to stay updated  
✅ **Complete documentation promptly** after patient care  
✅ **Log out properly** at end of shift  

---

## 📖 Glossary

- **MRN:** Medical Record Number - unique patient identifier
- **HD:** Hemodialysis
- **UF:** Ultrafiltration - fluid removed during dialysis
- **TMP:** Transmembrane Pressure
- **BFR:** Blood Flow Rate
- **DFR:** Dialysis Flow Rate
- **Pre-HD:** Before dialysis treatment
- **Intra-HD:** During dialysis treatment
- **Post-HD:** After dialysis treatment

---

**Version:** 1.0  
**Last Updated:** January 2026  
**System:** Hemodialysis Scheduler  

*For detailed technical documentation, refer to the Technical Specification Guide*
