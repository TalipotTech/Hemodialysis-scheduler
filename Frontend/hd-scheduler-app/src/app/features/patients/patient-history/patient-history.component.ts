import { Component, OnInit } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-patient-history',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatExpansionModule,
    MatChipsModule,
    MatTableModule,
    MatTabsModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatProgressBarModule
  ],
  templateUrl: './patient-history.component.html',
  styleUrl: './patient-history.component.scss'
})
export class PatientHistoryComponent implements OnInit {
  patientId: number | null = null;
  loading = false;
  errorMessage = '';
  
  // Patient History Data
  patientInfo: any = null;
  sessions: any[] = [];
  completedSessions: any[] = [];
  missedSessions: any[] = [];
  cancelledSessions: any[] = [];
  timeline: any[] = []; // Combined sessions + activities
  statistics: any = null;
  sessionStats: any = null; // Breakdown: completed, missed, cancelled, attendance rate
  vitalTrends: any = null;
  medications: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private http: HttpClient,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.patientId = +params['id'];
        this.loadPatientHistory();
      }
    });
  }

  loadPatientHistory(): void {
    if (!this.patientId) return;
    
    this.loading = true;
    this.errorMessage = '';
    
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    
    // Fetch patient history from API
    this.http.get<any>(`${environment.apiUrl}/api/PatientHistory/${this.patientId}`, { headers })
      .subscribe({
        next: (response) => {
          console.log('Patient History API Response:', response);
          if (response.success && response.data) {
            const data = response.data;
            console.log('Sessions data:', data.sessions || data.Sessions);
            if ((data.sessions || data.Sessions) && (data.sessions || data.Sessions).length > 0) {
              console.log('First session details:', (data.sessions || data.Sessions)[0]);
            }
            
            // Set patient info - handle both PascalCase (from API) and camelCase
            const pInfo = data.patientInfo || data.PatientInfo;
            if (pInfo) {
              this.patientInfo = {
                patientID: pInfo.patientID || pInfo.PatientID,
                name: pInfo.name || pInfo.Name,
                mrn: pInfo.mrn || pInfo.MRN,
                age: pInfo.age || pInfo.Age,
                gender: pInfo.gender || pInfo.Gender,
                dryWeight: pInfo.dryWeight || pInfo.DryWeight,
                hdCycle: pInfo.hdCycle || pInfo.HDCycle,
                hdStartDate: pInfo.hdStartDate || pInfo.HDStartDate,
                dialyserType: pInfo.dialyserType || pInfo.DialyserType,
                dialyserCount: pInfo.dialyserCount || pInfo.DialyserCount,
                bloodTubingCount: pInfo.bloodTubingCount || pInfo.BloodTubingCount,
                totalDialysisCompleted: pInfo.totalDialysisCompleted || pInfo.TotalDialysisCompleted,
                dialysersPurchased: pInfo.dialysersPurchased || pInfo.DialysersPurchased,
                bloodTubingPurchased: pInfo.bloodTubingPurchased || pInfo.BloodTubingPurchased
              };
            }
            
            // Set sessions - handle both cases
            const rawSessions = data.sessions || data.Sessions || [];
            
            // Filter to only show past sessions (actual history)
            const today = new Date();
            today.setHours(0, 0, 0, 0);
            
            this.sessions = rawSessions.filter((session: any) => {
              const sessionDate = new Date(session.sessionDate || session.SessionDate);
              sessionDate.setHours(0, 0, 0, 0);
              return sessionDate <= today;
            });
            
            // Group sessions by status
            this.completedSessions = this.sessions.filter((s: any) => {
              const status = (s.sessionStatus || s.SessionStatus || '').toLowerCase();
              return status === 'completed' || status === 'discharged';
            });
            this.missedSessions = this.sessions.filter((s: any) => {
              const status = (s.sessionStatus || s.SessionStatus || '').toLowerCase();
              return status === 'missed' || s.isMissed || s.IsMissed;
            });
            this.cancelledSessions = this.sessions.filter((s: any) => {
              const status = (s.sessionStatus || s.SessionStatus || '').toLowerCase();
              return status === 'cancelled';
            });
            
            // Set session stats breakdown (from backend)
            const sStats = data.sessionStats || data.SessionStats;
            if (sStats) {
              this.sessionStats = {
                completedCount: sStats.completedCount || sStats.CompletedCount || 0,
                missedCount: sStats.missedCount || sStats.MissedCount || 0,
                cancelledCount: sStats.cancelledCount || sStats.CancelledCount || 0,
                totalCount: sStats.totalCount || sStats.TotalCount || 0,
                attendanceRate: sStats.attendanceRate || sStats.AttendanceRate || 0,
                firstSessionDate: sStats.firstSessionDate || sStats.FirstSessionDate,
                lastSessionDate: sStats.lastSessionDate || sStats.LastSessionDate
              };
            } else {
              // Fallback: compute from sessions
              this.sessionStats = {
                completedCount: this.completedSessions.length,
                missedCount: this.missedSessions.length,
                cancelledCount: this.cancelledSessions.length,
                totalCount: this.sessions.length,
                attendanceRate: this.sessions.length > 0 
                  ? Math.round((this.completedSessions.length / this.sessions.length) * 100) 
                  : 0,
                firstSessionDate: null,
                lastSessionDate: null
              };
            }
            
            // Set statistics - handle both cases
            const stats = data.statistics || data.Statistics;
            if (stats) {
              this.statistics = {
                totalSessions: stats.totalSessions || stats.TotalSessions || 0,
                averageWeightLoss: stats.averageWeightLoss || stats.AverageWeightLoss || 0,
                averagePreWeight: stats.averagePreWeight || stats.AveragePreWeight || 0,
                firstSessionDate: stats.firstSessionDate || stats.FirstSessionDate
              };
            }
            
            // Load vital trends
            this.loadVitalTrends();
            
            // Load patient activity timeline (sessions + activities)
            this.loadPatientTimeline();
            
            // Extract medications from sessions
            this.extractMedications();
            
            this.loading = false;
          } else {
            this.errorMessage = 'No history data found';
            this.loading = false;
          }
        },
        error: (error) => {
          console.error('Error loading patient history:', error);
          
          if (error.status === 401) {
            this.errorMessage = 'Authentication required. Please log in again.';
            this.snackBar.open('Session expired. Please log in again.', 'Close', { duration: 5000 });
          } else if (error.status === 404) {
            this.errorMessage = 'Patient not found';
            this.snackBar.open('Patient not found', 'Close', { duration: 5000 });
          } else {
            this.errorMessage = error.error?.message || 'Failed to load patient history';
            this.snackBar.open(this.errorMessage, 'Close', { duration: 5000 });
          }
          
          this.loading = false;
        }
      });
  }

  loadVitalTrends(): void {
    if (!this.patientId) return;
    
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    
    // Fetch vital trends from API
    this.http.get<any>(`${environment.apiUrl}/api/PatientHistory/${this.patientId}/trends`, { headers })
      .subscribe({
        next: (response) => {
          if (response.success && response.data) {
            this.vitalTrends = response.data;
          }
        },
        error: (error) => {
          console.warn('Could not load vital trends:', error);
        }
      });
  }

  loadPatientTimeline(): void {
    if (!this.patientId) return;
    
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    
    // Fetch combined timeline (sessions + activities) from new API
    this.http.get<any>(`${environment.apiUrl}/api/PatientActivity/${this.patientId}/timeline`, { headers })
      .subscribe({
        next: (response) => {
          console.log('📋 Patient Timeline API Response:', response);
          if (response.success && response.data) {
            this.timeline = response.data.map((event: any, index: number) => ({
              id: event.id || event.Id || event.activityID || event.ActivityID || event.scheduleID || event.ScheduleID || `${event.date}_${index}`,
              date: event.date || event.Date,
              eventType: event.eventType || event.EventType,
              status: event.status || event.Status,
              details: event.details || event.Details,
              reason: event.reason || event.Reason,
              slotName: event.slotName || event.SlotName,
              bedNumber: event.bedNumber || event.BedNumber,
              recordedBy: event.recordedBy || event.RecordedBy
            }));
            console.log('📊 Timeline events loaded:', this.timeline.length);
          } else {
            console.warn('⚠️ No timeline data, using sessions only');
            // Fallback to sessions if timeline API fails
            this.timeline = this.sessions.map((session, index) => ({
              id: session.scheduleID || session.ScheduleID || `session_${index}`,
              date: session.sessionDate,
              eventType: 'SESSION_COMPLETED',
              status: 'Completed',
              details: `${session.slotName} - Bed ${session.bedNumber}`,
              reason: null,
              slotName: session.slotName,
              bedNumber: session.bedNumber,
              recordedBy: null
            }));
          }
        },
        error: (error) => {
          console.warn('⚠️ Timeline API error, using sessions only:', error);
          // Fallback to sessions
          this.timeline = this.sessions.map((session, index) => ({
            id: session.scheduleID || session.ScheduleID || `session_${index}`,
            date: session.sessionDate,
            eventType: 'SESSION_COMPLETED',
            status: 'Completed',
            details: `${session.slotName} - Bed ${session.bedNumber}`,
            reason: null,
            slotName: session.slotName,
            bedNumber: session.bedNumber,
            recordedBy: null
          }));
        }
      });
  }

  extractMedications(): void {
    // Extract unique medications from sessions
    const medMap = new Map();
    
    this.sessions.forEach(session => {
      if (session.medicationsCount && session.medicationsCount > 0) {
        // Mark that this session has medications
        medMap.set(session.scheduleID, {
          sessionDate: session.sessionDate,
          count: session.medicationsCount
        });
      }
    });
    
    this.medications = Array.from(medMap.values());
  }

  goBack(): void {
    this.location.back();
  }

  goHome(): void {
    this.router.navigate(['/']);
  }

  editSession(scheduleId: number): void {
    this.router.navigate(['/schedule/hd-session/edit', scheduleId]);
  }

  viewSessionDetails(session: any): void {
    const scheduleId = session.scheduleID || session.ScheduleID;
    console.log('viewSessionDetails called with session:', session);
    console.log('scheduleId:', scheduleId);
    console.log('patientId:', this.patientId);
    console.log('Navigating to:', ['/patients', this.patientId, 'session', scheduleId]);
    this.router.navigate(['/patients', this.patientId, 'session', scheduleId]);
  }

  getStatusClass(isDischarged: boolean): string {
    return isDischarged ? 'status-discharged' : 'status-active';
  }

  getSessionStatusClass(session: any): string {
    const status = (session.sessionStatus || session.SessionStatus || '').toLowerCase();
    if (status === 'missed' || session.isMissed || session.IsMissed) return 'status-missed';
    if (status === 'cancelled') return 'status-cancelled';
    if (status === 'completed' || status === 'discharged') return 'status-completed';
    return 'status-active';
  }

  getSessionStatusLabel(session: any): string {
    const status = (session.sessionStatus || session.SessionStatus || '').toLowerCase();
    if (status === 'missed' || session.isMissed || session.IsMissed) return 'Missed';
    if (status === 'cancelled') return 'Cancelled';
    if (status === 'completed' || status === 'discharged') return 'Completed';
    return 'Active';
  }

  getSessionStatusIcon(session: any): string {
    const status = (session.sessionStatus || session.SessionStatus || '').toLowerCase();
    if (status === 'missed' || session.isMissed || session.IsMissed) return 'cancel';
    if (status === 'cancelled') return 'block';
    if (status === 'completed' || status === 'discharged') return 'check_circle';
    return 'pending';
  }

  getUsagePercentage(current: number, max: number): number {
    if (!max || max === 0) return 0;
    return (current / max) * 100;
  }

  // Timeline event styling helpers
  getEventIcon(eventType: string): string {
    switch (eventType) {
      case 'SESSION_COMPLETED': return 'check_circle';
      case 'MISSED': return 'cancel';
      case 'LATE': return 'schedule';
      case 'RESCHEDULED': return 'event_repeat';
      case 'DISCHARGED': return 'delete_forever';
      default: return 'info';
    }
  }

  getEventColor(eventType: string): string {
    switch (eventType) {
      case 'SESSION_COMPLETED': return 'success'; // Green
      case 'MISSED': return 'danger'; // Red
      case 'LATE': return 'warning'; // Orange
      case 'RESCHEDULED': return 'info'; // Blue
      case 'DISCHARGED': return 'secondary'; // Gray
      default: return 'default';
    }
  }

  getEventLabel(eventType: string): string {
    switch (eventType) {
      case 'SESSION_COMPLETED': return 'Completed';
      case 'MISSED': return 'Missed';
      case 'LATE': return 'Late Arrival';
      case 'RESCHEDULED': return 'Rescheduled';
      case 'DISCHARGED': return 'Discharged';
      default: return eventType;
    }
  }

  // TrackBy function for timeline to ensure unique tracking
  trackByTimelineEvent(index: number, event: any): any {
    return event.id || `${event.date}_${event.eventType}_${index}`;
  }
}
