import { Component, ElementRef, HostListener, Input, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { firstValueFrom } from 'rxjs';
import { AIService } from '../../../services/ai.service';
import { AuthService } from '../../../core/services/auth.service';

export type AssistantPageContext = 'schedule' | 'patients';

interface AssistantMessage {
  role: 'user' | 'assistant';
  content: string;
  data?: any;
  isError?: boolean;
}

interface AssistantSuggestion {
  label: string;
  query: string;
  /** false = put the text in the input box for the user to finish, instead of sending it. */
  send: boolean;
}

/**
 * In-page AI assistant: a launcher button that opens a side panel on top of the
 * current page, so staff can ask about schedules, beds and patients without
 * leaving what they are doing. It uses the same natural-language endpoint as the
 * full-page assistant at /ai-chat.
 *
 * Usage: <app-ai-assistant-panel pageContext="schedule" [contextDate]="selectedDate"></app-ai-assistant-panel>
 */
@Component({
  selector: 'app-ai-assistant-panel',
  standalone: true,
  imports: [CommonModule, FormsModule, MatIconModule],
  templateUrl: './ai-assistant-panel.component.html',
  styleUrl: './ai-assistant-panel.component.scss'
})
export class AiAssistantPanelComponent implements OnInit {
  /** Which page the panel sits on; decides the suggested questions. */
  @Input() pageContext: AssistantPageContext = 'schedule';
  /** The date the page is showing (schedule page), used in the suggested questions. */
  @Input() contextDate: Date | null = null;

  @ViewChild('messageList') messageList?: ElementRef<HTMLElement>;
  @ViewChild('queryInput') queryInput?: ElementRef<HTMLInputElement>;

  /** Same roles as the /ai-chat route. */
  private static readonly ALLOWED_ROLES = ['Admin', 'HOD', 'Doctor', 'Nurse'];

  canUse = false;
  isOpen = false;
  isThinking = false;
  userInput = '';
  messages: AssistantMessage[] = [];

  constructor(
    private aiService: AIService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.canUse = this.authService.hasRole(AiAssistantPanelComponent.ALLOWED_ROLES);
  }

  get heading(): string {
    return this.pageContext === 'patients' ? 'Ask about patients' : 'Ask about the schedule';
  }

  get suggestions(): AssistantSuggestion[] {
    if (this.pageContext === 'patients') {
      return [
        { label: 'Who is scheduled today?', query: 'Which patients are scheduled today?', send: true },
        { label: 'Who is scheduled tomorrow?', query: 'Which patients are scheduled tomorrow?', send: true },
        { label: 'Missed appointments this week', query: 'Show missed appointments in the last 7 days', send: true },
        { label: 'Find a patient by name…', query: 'Find patient named ', send: false }
      ];
    }

    const day = this.dayPhrase();
    return [
      { label: `Who is scheduled ${day}?`, query: `Which patients are scheduled ${day}?`, send: true },
      { label: `Free beds ${day}`, query: `Show available beds ${day} for each slot`, send: true },
      { label: `Slot utilisation ${day}`, query: `What is the utilization rate for all slots ${day}?`, send: true },
      { label: 'Missed appointments this week', query: 'Show missed appointments in the last 7 days', send: true }
    ];
  }

  /** "today", or "on 2026-12-18" when the page is showing another day. */
  private dayPhrase(): string {
    const date = this.contextDate;
    if (!date) return 'today';
    const now = new Date();
    const sameDay = date.getFullYear() === now.getFullYear()
      && date.getMonth() === now.getMonth()
      && date.getDate() === now.getDate();
    if (sameDay) return 'today';
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const dayOfMonth = String(date.getDate()).padStart(2, '0');
    return `on ${date.getFullYear()}-${month}-${dayOfMonth}`;
  }

  open(): void {
    this.isOpen = true;
    this.focusInput();
  }

  close(): void {
    this.isOpen = false;
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (this.isOpen) this.close();
  }

  useSuggestion(suggestion: AssistantSuggestion): void {
    if (this.isThinking) return;
    this.userInput = suggestion.query;
    if (suggestion.send) {
      this.send();
    } else {
      this.focusInput();
    }
  }

  async send(): Promise<void> {
    const query = this.userInput.trim();
    if (!query || this.isThinking) return;

    this.userInput = '';
    this.messages.push({ role: 'user', content: query });
    this.isThinking = true;
    this.scrollToBottom();

    try {
      const response = await firstValueFrom(this.aiService.processNaturalQuery(query));
      if (!response?.success) {
        throw new Error(response?.error || 'Failed to process query');
      }
      this.messages.push({ role: 'assistant', content: response.answer, data: response.data });
    } catch (error) {
      console.error('AI assistant query error:', error);
      this.messages.push({
        role: 'assistant',
        isError: true,
        content: 'I could not answer that. Check that the AI assistant is enabled in AI settings, or try rephrasing the question.'
      });
    } finally {
      this.isThinking = false;
      this.scrollToBottom();
      this.focusInput();
    }
  }

  clear(): void {
    this.messages = [];
    this.focusInput();
  }

  openFullAssistant(): void {
    this.close();
    this.router.navigate(['/ai-chat']);
  }

  /** Result rows that identify a patient can be opened from the panel. */
  hasPatientLink(row: any): boolean {
    return row && typeof row === 'object' && Number(row.patientID) > 0;
  }

  openPatient(row: any): void {
    if (!this.hasPatientLink(row)) return;
    this.close();
    this.router.navigate(['/patients', row.patientID, 'history']);
  }

  // ---- Result formatting -------------------------------------------------

  formatAnswer(content: string): string {
    // Escape first, then allow the two bits of markdown the model uses.
    const escaped = (content || '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;');
    return escaped
      .replace(/^\s*[*-]\s+/gm, '• ')
      .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
      .replace(/\n/g, '<br>');
  }

  isRowList(value: any): boolean {
    return Array.isArray(value) && value.length > 0
      && value.every(v => v !== null && typeof v === 'object' && !Array.isArray(v));
  }

  /** Lists of records in a result, each shown as its own compact table. */
  getRowLists(data: any): { title: string; rows: any[] }[] {
    if (this.isRowList(data)) return [{ title: '', rows: data }];
    if (!data || typeof data !== 'object') return [];
    return Object.keys(data)
      .filter(key => this.isRowList(data[key]))
      .map(key => ({ title: this.formatFieldName(key), rows: data[key] }));
  }

  /** Columns for a compact table: ids are left out, names are enough to read. */
  getColumns(rows: any[]): string[] {
    const keys = Object.keys(rows[0] || {});
    const readable = keys.filter(key => !/id$/i.test(key));
    return readable.length ? readable : keys;
  }

  formatFieldName(key: string): string {
    if (key.toLowerCase() === 'mrn') return 'MRN';
    return key
      .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
      .replace(/_/g, ' ')
      .replace(/^./, str => str.toUpperCase())
      .trim();
  }

  formatValue(value: any, key = ''): string {
    if (value === null || value === undefined || value === '') return '-';
    if (typeof value === 'boolean') return value ? 'Yes' : 'No';
    if (typeof value === 'number') {
      return /rate$/i.test(key) ? `${value}%` : value.toLocaleString();
    }
    if (Array.isArray(value)) {
      return value.length ? value.map(v => this.formatValue(v)).join(', ') : 'None';
    }
    if (typeof value === 'string' && /^\d{4}-\d{2}-\d{2}/.test(value)) {
      const date = new Date(value);
      if (!isNaN(date.getTime())) {
        return date.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
      }
    }
    return String(value);
  }

  private focusInput(): void {
    setTimeout(() => this.queryInput?.nativeElement.focus(), 50);
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      const list = this.messageList?.nativeElement;
      if (list) list.scrollTop = list.scrollHeight;
    }, 50);
  }
}
