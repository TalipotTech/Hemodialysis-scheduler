import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  icon?: string;
  color?: 'primary' | 'accent' | 'warn';
}

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatIconModule],
  template: `
    <div class="confirm-dialog">
      <div class="dialog-header" [class]="'header-' + data.color">
        <mat-icon class="dialog-icon">{{ data.icon || 'help_outline' }}</mat-icon>
        <h2 mat-dialog-title>{{ data.title }}</h2>
      </div>
      
      <mat-dialog-content>
        <p class="dialog-message" [innerHTML]="formattedMessage"></p>
      </mat-dialog-content>
      
      <mat-dialog-actions align="end">
        <button mat-button (click)="onCancel()" class="cancel-btn">
          {{ data.cancelText || 'Cancel' }}
        </button>
        <button mat-flat-button [color]="data.color || 'primary'" (click)="onConfirm()" class="confirm-btn" cdkFocusInitial>
          {{ data.confirmText || 'Confirm' }}
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    .confirm-dialog {
      min-width: 360px;
      max-width: 480px;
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
      margin: 8px 0;
      white-space: pre-line;
    }
    mat-dialog-content {
      padding: 8px 24px 16px !important;
    }
    mat-dialog-actions {
      padding: 8px 16px 16px !important;
    }
    .cancel-btn {
      color: #666;
    }
    .confirm-btn {
      min-width: 100px;
    }
  `]
})
export class ConfirmDialogComponent {
  formattedMessage: string;

  constructor(
    public dialogRef: MatDialogRef<ConfirmDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: ConfirmDialogData
  ) {
    // Convert newlines to <br> for HTML rendering
    this.formattedMessage = (data.message || '').replace(/\n/g, '<br>');
  }

  onConfirm(): void {
    this.dialogRef.close(true);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
