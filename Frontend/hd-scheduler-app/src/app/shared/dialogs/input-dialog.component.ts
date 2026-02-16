import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

export interface InputDialogData {
  title: string;
  message: string;
  inputLabel?: string;
  inputValue?: string;
  inputType?: 'text' | 'textarea' | 'select';
  placeholder?: string;
  confirmText?: string;
  cancelText?: string;
  icon?: string;
  color?: 'primary' | 'accent' | 'warn';
  required?: boolean;
  /** For select type inputs */
  options?: { value: string; label: string }[];
}

export interface InputDialogResult {
  confirmed: boolean;
  value: string;
}

@Component({
  selector: 'app-input-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatDialogModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatSelectModule
  ],
  template: `
    <div class="input-dialog">
      <div class="dialog-header" [class]="'header-' + data.color">
        <mat-icon class="dialog-icon">{{ data.icon || 'edit' }}</mat-icon>
        <h2 mat-dialog-title>{{ data.title }}</h2>
      </div>
      
      <mat-dialog-content>
        <p class="dialog-message" *ngIf="data.message" [innerHTML]="formattedMessage"></p>
        
        <mat-form-field appearance="outline" class="full-width" *ngIf="data.inputType !== 'select'">
          <mat-label>{{ data.inputLabel || 'Enter value' }}</mat-label>
          <input matInput *ngIf="data.inputType !== 'textarea'"
                 [(ngModel)]="inputValue"
                 [placeholder]="data.placeholder || ''"
                 cdkFocusInitial>
          <textarea matInput *ngIf="data.inputType === 'textarea'"
                    [(ngModel)]="inputValue"
                    [placeholder]="data.placeholder || ''"
                    rows="3"
                    cdkFocusInitial></textarea>
        </mat-form-field>
        
        <mat-form-field appearance="outline" class="full-width" *ngIf="data.inputType === 'select'">
          <mat-label>{{ data.inputLabel || 'Select option' }}</mat-label>
          <mat-select [(ngModel)]="inputValue" cdkFocusInitial>
            <mat-option *ngFor="let opt of data.options" [value]="opt.value">
              {{ opt.label }}
            </mat-option>
          </mat-select>
        </mat-form-field>
      </mat-dialog-content>
      
      <mat-dialog-actions align="end">
        <button mat-button (click)="onCancel()" class="cancel-btn">
          {{ data.cancelText || 'Cancel' }}
        </button>
        <button mat-flat-button [color]="data.color || 'primary'" 
                (click)="onConfirm()" 
                class="confirm-btn"
                [disabled]="data.required && !inputValue.trim()">
          {{ data.confirmText || 'OK' }}
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    .input-dialog {
      min-width: 400px;
      max-width: 520px;
    }
    .dialog-header {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 20px 24px 8px;
    }
    .dialog-header h2 {
      margin: 0;
      font-size: 20px;
      font-weight: 500;
    }
    .dialog-icon {
      font-size: 28px;
      width: 28px;
      height: 28px;
    }
    .header-primary .dialog-icon { color: #1976d2; }
    .header-warn .dialog-icon { color: #f44336; }
    .header-accent .dialog-icon { color: #ff9800; }
    
    .dialog-message {
      font-size: 14px;
      line-height: 1.6;
      color: #555;
      margin: 8px 0 16px;
      white-space: pre-line;
    }
    mat-dialog-content {
      padding: 8px 24px 0 !important;
    }
    mat-dialog-actions {
      padding: 8px 16px 16px !important;
    }
    .full-width {
      width: 100%;
    }
    .cancel-btn {
      color: #666;
    }
    .confirm-btn {
      min-width: 100px;
    }
  `]
})
export class InputDialogComponent {
  inputValue: string;
  formattedMessage: string;

  constructor(
    public dialogRef: MatDialogRef<InputDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: InputDialogData
  ) {
    this.inputValue = data.inputValue || '';
    this.formattedMessage = (data.message || '').replace(/\n/g, '<br>');
  }

  onConfirm(): void {
    this.dialogRef.close({ confirmed: true, value: this.inputValue });
  }

  onCancel(): void {
    this.dialogRef.close({ confirmed: false, value: '' });
  }
}
