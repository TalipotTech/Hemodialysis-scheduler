import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

export interface PatientInfoData {
  name: string;
  mrn?: string | null;
  age?: number | null;
  gender?: string | null;
  contactNumber?: string | null;
  hdStartDate: string | null;
  hdCycle: string | null;
  hdFrequency?: number | null;
  bedNumber: number | null;
  totalDialysisCompleted: number;
  dryWeight?: number | null;
  dialyserType?: string | null;
  prescribedDuration?: number | null;
  guardianName?: string | null;
}

@Component({
  selector: 'app-patient-info-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatIconModule,
    MatButtonModule
  ],
  template: `
    <div class="patient-info-dialog">
      <div class="dialog-header">
        <div class="patient-avatar">
          <mat-icon>person</mat-icon>
        </div>
        <div class="patient-name-section">
          <h2>{{ data.name }}</h2>
          <span class="mrn-badge" *ngIf="data.mrn">MRN: {{ data.mrn }}</span>
        </div>
        <button mat-icon-button class="close-btn" (click)="onClose()">
          <mat-icon>close</mat-icon>
        </button>
      </div>
      
      <mat-dialog-content>
        <!-- Basic Info Row -->
        <div class="info-row basic-info">
          <div class="info-chip" *ngIf="data.age">
            <mat-icon>cake</mat-icon>
            <span>{{ data.age }} yrs</span>
          </div>
          <div class="info-chip" *ngIf="data.gender">
            <mat-icon>{{ data.gender === 'Male' ? 'male' : 'female' }}</mat-icon>
            <span>{{ data.gender }}</span>
          </div>
          <div class="info-chip" *ngIf="data.contactNumber">
            <mat-icon>phone</mat-icon>
            <span>{{ data.contactNumber }}</span>
          </div>
        </div>

        <div class="info-grid">
          <div class="info-item">
            <div class="info-label">
              <mat-icon>event</mat-icon>
              HD Start Date
            </div>
            <div class="info-value">
              {{ data.hdStartDate ? (data.hdStartDate | date: 'dd MMM yyyy') : 'Not Set' }}
            </div>
          </div>

          <div class="info-item">
            <div class="info-label">
              <mat-icon>repeat</mat-icon>
              HD Cycle
            </div>
            <div class="info-value">
              {{ data.hdCycle || 'Not Set' }}
            </div>
          </div>

          <div class="info-item">
            <div class="info-label">
              <mat-icon>hotel</mat-icon>
              Bed Number
            </div>
            <div class="info-value">
              {{ data.bedNumber ? 'Bed ' + data.bedNumber : 'Not Assigned' }}
            </div>
          </div>

          <div class="info-item">
            <div class="info-label">
              <mat-icon>assignment_turned_in</mat-icon>
              Completed Sessions
            </div>
            <div class="info-value completed-count">
              {{ data.totalDialysisCompleted || 0 }}
            </div>
          </div>

          <div class="info-item" *ngIf="data.dryWeight">
            <div class="info-label">
              <mat-icon>monitor_weight</mat-icon>
              Dry Weight
            </div>
            <div class="info-value">
              {{ data.dryWeight }} kg
            </div>
          </div>

          <div class="info-item" *ngIf="data.dialyserType">
            <div class="info-label">
              <mat-icon>medical_services</mat-icon>
              Dialyser Type
            </div>
            <div class="info-value">
              {{ data.dialyserType }}
            </div>
          </div>

          <div class="info-item" *ngIf="data.prescribedDuration">
            <div class="info-label">
              <mat-icon>timer</mat-icon>
              Prescribed Duration
            </div>
            <div class="info-value">
              {{ data.prescribedDuration }} hours
            </div>
          </div>

          <div class="info-item" *ngIf="data.guardianName">
            <div class="info-label">
              <mat-icon>family_restroom</mat-icon>
              Guardian
            </div>
            <div class="info-value">
              {{ data.guardianName }}
            </div>
          </div>
        </div>
      </mat-dialog-content>
    </div>
  `,
  styles: [`
    .patient-info-dialog {
      min-width: 420px;
      max-width: 500px;
    }

    .dialog-header {
      display: flex;
      align-items: center;
      gap: 14px;
      padding: 20px 24px 16px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
      border-radius: 4px 4px 0 0;
      margin: -24px -24px 0 -24px;
    }

    .patient-avatar {
      width: 48px;
      height: 48px;
      border-radius: 50%;
      background: rgba(255, 255, 255, 0.2);
      display: flex;
      align-items: center;
      justify-content: center;
      
      mat-icon {
        font-size: 28px;
        width: 28px;
        height: 28px;
      }
    }

    .patient-name-section {
      flex: 1;
      
      h2 {
        margin: 0;
        font-size: 20px;
        font-weight: 600;
        color: white;
      }
      
      .mrn-badge {
        font-size: 12px;
        opacity: 0.85;
        background: rgba(255,255,255,0.15);
        padding: 2px 8px;
        border-radius: 4px;
        display: inline-block;
        margin-top: 4px;
      }
    }

    .close-btn {
      color: rgba(255,255,255,0.8);
      
      &:hover {
        color: white;
      }
    }

    mat-dialog-content {
      padding: 20px 0 8px;
    }

    .info-row.basic-info {
      display: flex;
      flex-wrap: wrap;
      gap: 10px;
      margin-bottom: 20px;
      padding-bottom: 16px;
      border-bottom: 1px solid #e0e0e0;
    }

    .info-chip {
      display: flex;
      align-items: center;
      gap: 6px;
      padding: 6px 12px;
      background: #f5f5f5;
      border-radius: 20px;
      font-size: 13px;
      color: #555;
      
      mat-icon {
        font-size: 16px;
        width: 16px;
        height: 16px;
        color: #667eea;
      }
    }

    .info-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 16px;
    }

    .info-item {
      border-left: 3px solid #667eea;
      padding: 8px 0 8px 14px;
      transition: all 0.2s ease;
      border-radius: 0 4px 4px 0;
    }

    .info-item:hover {
      background-color: #f8f9ff;
      padding-left: 18px;
    }

    .info-label {
      display: flex;
      align-items: center;
      gap: 6px;
      font-size: 11px;
      color: #888;
      margin-bottom: 4px;
      font-weight: 500;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      
      mat-icon {
        font-size: 14px;
        width: 14px;
        height: 14px;
        color: #667eea;
      }
    }

    .info-value {
      font-size: 15px;
      color: #333;
      font-weight: 600;
      padding-left: 20px;
    }

    .completed-count {
      color: #4caf50;
      font-size: 22px;
      font-weight: 700;
    }
  `]
})
export class PatientInfoDialogComponent {
  constructor(
    public dialogRef: MatDialogRef<PatientInfoDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: PatientInfoData
  ) {}

  onClose(): void {
    this.dialogRef.close();
  }
}
