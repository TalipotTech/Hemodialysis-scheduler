import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { 
  DailyScheduleResponse, 
  SlotSchedule, 
  AssignBedRequest, 
  BedAvailability
} from '../models/schedule.model';
import { ApiResponse } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class ScheduleService {
  private apiUrl = `${environment.apiUrl}/api/schedule`;

  constructor(private http: HttpClient) { }

  getDailySchedule(date?: Date): Observable<ApiResponse<DailyScheduleResponse>> {
    let params = new HttpParams();
    if (date) {
      params = params.set('date', date.toISOString());
    }
    return this.http.get<ApiResponse<DailyScheduleResponse>>(`${this.apiUrl}/daily`, { params });
  }

  getSlotSchedule(slotId: number, date?: Date, excludeScheduleId?: number): Observable<ApiResponse<SlotSchedule>> {
    let params = new HttpParams();
    if (date) {
      // Send date as YYYY-MM-DD to avoid timezone conversion issues
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const day = String(date.getDate()).padStart(2, '0');
      params = params.set('date', `${year}-${month}-${day}`);
    }
    if (excludeScheduleId) {
      params = params.set('excludeScheduleId', excludeScheduleId.toString());
    }
    return this.http.get<ApiResponse<SlotSchedule>>(`${environment.apiUrl}/api/hdschedule/slot/${slotId}`, { params });
  }

  assignBed(request: AssignBedRequest): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${this.apiUrl}/assign`, request);
  }

  dischargePatient(scheduleId: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/discharge`, {});
  }

  forceDischargeSession(scheduleId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${environment.apiUrl}/api/hdschedule/force-discharge/${scheduleId}`, {});
  }

  activateSession(scheduleId: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/activate`, {});
  }

  getBedAvailability(date?: Date): Observable<ApiResponse<BedAvailability[]>> {
    let params = new HttpParams();
    if (date) {
      params = params.set('date', date.toISOString());
    }
    return this.http.get<ApiResponse<BedAvailability[]>>(`${this.apiUrl}/availability`, { params });
  }

  createHDSession(sessionData: any): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${environment.apiUrl}/api/hdschedule`, sessionData);
  }

  getHistorySessions(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/history`);
  }

  getFutureScheduledSessions(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/future-scheduled`);
  }

  getTodaySchedules(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/today`);
  }

  getActiveSessions(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/active`);
  }

  getScheduleById(scheduleId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}`);
  }

  autoSaveSchedule(scheduleId: number, updates: any): Observable<ApiResponse<boolean>> {
    return this.http.patch<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/auto-save`, updates);
  }

  updateSchedule(scheduleId: number, scheduleData: any): Observable<ApiResponse<boolean>> {
    // Backend expects data wrapped in 'request' object
    return this.http.put<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}`, scheduleData);
  }

  getSuggestedEquipmentCounts(patientId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${environment.apiUrl}/api/hdschedule/patient/${patientId}/suggested-equipment-counts`);
  }

  /**
   * Get bed assignment conflicts for a date range
   */
  getBedConflicts(startDate?: Date, endDate?: Date): Observable<ApiResponse<any[]>> {
    let params = new HttpParams();
    if (startDate) {
      params = params.set('startDate', startDate.toISOString());
    }
    if (endDate) {
      params = params.set('endDate', endDate.toISOString());
    }
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/bed-conflicts`, { params });
  }

  /**
   * Validate a bed assignment before saving
   */
  validateBedAssignment(scheduleId: number, slotId: number, bedNumber: number, sessionDate: Date): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/validate-bed-assignment`, {
      scheduleId,
      slotId,
      bedNumber,
      sessionDate: sessionDate.toISOString()
    });
  }

  // ==================== SESSION PHASE MANAGEMENT ====================

  getPhaseStatus(hdLogId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/phase-status`);
  }

  // Phase 1: Pre-Dialysis
  savePreDialysis(hdLogId: number, data: any): Observable<ApiResponse<any>> {
    return this.http.put<ApiResponse<any>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/save-pre-dialysis`, data);
  }

  completePreDialysis(hdLogId: number): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/complete-pre-dialysis`, {});
  }

  // Phase 2: Intra-Dialysis
  startPostDialysis(hdLogId: number): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/start-post-dialysis`, {});
  }

  // Phase 3: Post-Dialysis
  savePostDialysis(hdLogId: number, data: any): Observable<ApiResponse<any>> {
    return this.http.put<ApiResponse<any>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/save-post-dialysis`, data);
  }

  completePostDialysis(hdLogId: number): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${environment.apiUrl}/api/hdlog/${hdLogId}/complete-post-dialysis`, {});
  }

  // Get HD Log by ID
  getHDLogById(hdLogId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${environment.apiUrl}/api/hdlog/${hdLogId}`);
  }

  // ==================== INTRA-DIALYTIC MONITORING ====================
  
  getIntraDialyticRecords(scheduleId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/monitoring`);
  }

  addIntraDialyticRecord(record: any): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${environment.apiUrl}/api/hdschedule/monitoring`, record);
  }

  deleteIntraDialyticRecord(recordId: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/monitoring/${recordId}`);
  }

  // ==================== POST-DIALYSIS MEDICATIONS ====================
  
  addMedication(scheduleId: number, medication: any): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/medications`, medication);
  }

  getMedications(scheduleId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/medications`);
  }

  // ==================== TREATMENT ALERTS ====================
  
  addAlert(scheduleId: number, alert: any): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/alerts`, alert);
  }

  getAlerts(scheduleId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/alerts`);
  }

  // ==================== PATIENT STATISTICS ====================
  
  getPatientStatistics(date?: string): Observable<ApiResponse<any>> {
    let params = new HttpParams();
    if (date) {
      params = params.set('date', date);
    }
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/patient-statistics`, { params });
  }

  getAutoDischargeInfo(): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/auto-discharge-info`);
  }

  // ==================== MISSED APPOINTMENT METHODS ====================

  /**
   * Check for possible no-shows (auto-detection)
   */
  checkPossibleNoShows(minutesThreshold: number = 60): Observable<ApiResponse<any[]>> {
    let params = new HttpParams();
    params = params.set('minutesThreshold', minutesThreshold.toString());
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/possible-no-shows`, { params });
  }

  /**
   * Update a session's time slot (for rescheduling late patients)
   */
  updateSessionSlot(scheduleId: number, newSlotId: number): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/slot`, {
      slotId: newSlotId
    });
  }

  /**
   * Mark a session as missed
   */
  markSessionAsMissed(scheduleId: number, reason: string, notes: string = ''): Observable<ApiResponse<boolean>> {
    return this.http.post<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/mark-missed`, {
      scheduleID: scheduleId,
      missedReason: reason,
      missedNotes: notes
    });
  }

  /**
   * Reschedule a session to a new date
   */
  rescheduleSession(scheduleId: number, newDate: string): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/${scheduleId}/reschedule`, {
      newDate: newDate
    });
  }

  /**
   * Get missed appointments for a patient
   */
  getPatientMissedAppointments(patientId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/patient/${patientId}/missed-appointments`);
  }

  /**
   * Resolve a missed appointment
   */
  resolveMissedAppointment(scheduleId: number, notes: string = ''): Observable<ApiResponse<boolean>> {
    return this.http.post<ApiResponse<boolean>>(`${environment.apiUrl}/api/hdschedule/resolve-missed`, {
      scheduleID: scheduleId,
      resolutionNotes: notes
    });
  }

  /**
   * Check if patient has unresolved missed appointments
   */
  getUnresolvedMissedAppointments(patientId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${environment.apiUrl}/api/hdschedule/patient/${patientId}/unresolved-missed`);
  }
}
