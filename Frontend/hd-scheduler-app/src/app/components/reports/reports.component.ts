import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { Chart, registerables } from 'chart.js';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import {
  ReportsService,
  PatientVolumeReport,
  OccupancyReport,
  TreatmentCompletionReport,
  StaffPerformance,
  MonthlySummary
} from '../../services/reports.service';

Chart.register(...registerables);

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatProgressSpinnerModule,
    MatButtonToggleModule,
    MatFormFieldModule,
    MatSelectModule
  ],
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.scss']
})
export class ReportsComponent implements OnInit, OnDestroy {
  @ViewChild('volumeChart') volumeChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('slotVolumeChart') slotVolumeChartRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('occupancyPieChart') occupancyPieRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('occupancyBarChart') occupancyBarRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('completionPieChart') completionPieRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('completionBarChart') completionBarRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('staffChart') staffChartRef!: ElementRef<HTMLCanvasElement>;

  activeTabIndex = 0;
  selectedRange = '30d';
  startDate!: Date;
  endDate!: Date;

  selectedYear = new Date().getFullYear();
  selectedMonth = new Date().getMonth() + 1;
  yearOptions: number[] = [];
  monthOptions = [
    { value: 1, label: 'January' }, { value: 2, label: 'February' },
    { value: 3, label: 'March' }, { value: 4, label: 'April' },
    { value: 5, label: 'May' }, { value: 6, label: 'June' },
    { value: 7, label: 'July' }, { value: 8, label: 'August' },
    { value: 9, label: 'September' }, { value: 10, label: 'October' },
    { value: 11, label: 'November' }, { value: 12, label: 'December' }
  ];

  patientVolume: PatientVolumeReport | null = null;
  occupancyReport: OccupancyReport | null = null;
  completionReport: TreatmentCompletionReport | null = null;
  staffPerformance: StaffPerformance[] | null = null;
  monthlySummary: MonthlySummary | null = null;

  loadingVolume = false;
  loadingOccupancy = false;
  loadingCompletion = false;
  loadingStaff = false;
  loadingMonthly = false;

  private charts: Chart[] = [];

  constructor(
    private reportsService: ReportsService,
    private location: Location
  ) {
    const currentYear = new Date().getFullYear();
    this.yearOptions = Array.from({ length: 5 }, (_, i) => currentYear - i);
  }

  ngOnInit(): void {
    this.setDateRange('30d');
    this.loadActiveTab();
  }

  ngOnDestroy(): void {
    this.destroyAllCharts();
  }

  goBack(): void {
    this.location.back();
  }

  onRangeChange(range: string): void {
    this.selectedRange = range;
    this.setDateRange(range);
    this.loadActiveTab();
  }

  onTabChange(index: number): void {
    this.activeTabIndex = index;
    this.loadActiveTab();
  }

  private setDateRange(range: string): void {
    this.endDate = new Date();
    switch (range) {
      case '7d':
        this.startDate = new Date(Date.now() - 7 * 86400000);
        break;
      case '90d':
        this.startDate = new Date(Date.now() - 90 * 86400000);
        break;
      default:
        this.startDate = new Date(Date.now() - 30 * 86400000);
    }
  }

  private loadActiveTab(): void {
    switch (this.activeTabIndex) {
      case 0: this.loadPatientVolume(); break;
      case 1: this.loadOccupancy(); break;
      case 2: this.loadTreatmentCompletion(); break;
      case 3: this.loadStaffPerformance(); break;
      case 4: this.loadMonthlySummary(); break;
    }
  }

  // --- Data Loading ---

  private loadPatientVolume(): void {
    this.loadingVolume = true;
    this.reportsService.getPatientVolume(this.startDate, this.endDate).subscribe({
      next: (res) => {
        this.patientVolume = res.data;
        this.loadingVolume = false;
        setTimeout(() => this.renderVolumeCharts(), 100);
      },
      error: () => {
        this.patientVolume = null;
        this.loadingVolume = false;
      }
    });
  }

  private loadOccupancy(): void {
    this.loadingOccupancy = true;
    this.reportsService.getOccupancyRates(new Date()).subscribe({
      next: (res) => {
        this.occupancyReport = res.data;
        this.loadingOccupancy = false;
        setTimeout(() => this.renderOccupancyCharts(), 100);
      },
      error: () => {
        this.occupancyReport = null;
        this.loadingOccupancy = false;
      }
    });
  }

  private loadTreatmentCompletion(): void {
    this.loadingCompletion = true;
    this.reportsService.getTreatmentCompletion(this.startDate, this.endDate).subscribe({
      next: (res) => {
        this.completionReport = res.data;
        this.loadingCompletion = false;
        setTimeout(() => this.renderCompletionCharts(), 100);
      },
      error: () => {
        this.completionReport = null;
        this.loadingCompletion = false;
      }
    });
  }

  private loadStaffPerformance(): void {
    this.loadingStaff = true;
    this.reportsService.getStaffPerformance(this.startDate, this.endDate).subscribe({
      next: (res) => {
        this.staffPerformance = res.data;
        this.loadingStaff = false;
        setTimeout(() => this.renderStaffChart(), 100);
      },
      error: () => {
        this.staffPerformance = null;
        this.loadingStaff = false;
      }
    });
  }

  loadMonthlySummary(): void {
    this.loadingMonthly = true;
    this.reportsService.getMonthlySummary(this.selectedYear, this.selectedMonth).subscribe({
      next: (res) => {
        this.monthlySummary = res.data;
        this.loadingMonthly = false;
      },
      error: () => {
        this.monthlySummary = null;
        this.loadingMonthly = false;
      }
    });
  }

  // --- Chart Rendering ---

  private destroyAllCharts(): void {
    this.charts.forEach(c => c.destroy());
    this.charts = [];
  }

  private createChart(ref: ElementRef<HTMLCanvasElement> | undefined, config: any): Chart | null {
    if (!ref?.nativeElement) return null;
    const existing = this.charts.find(c => (c as any).canvas === ref.nativeElement);
    if (existing) {
      existing.destroy();
      this.charts = this.charts.filter(c => c !== existing);
    }
    const chart = new Chart(ref.nativeElement, config);
    this.charts.push(chart);
    return chart;
  }

  private renderVolumeCharts(): void {
    if (!this.patientVolume) return;

    const daily = this.patientVolume.dailyVolume || [];
    this.createChart(this.volumeChartRef, {
      type: 'bar',
      data: {
        labels: daily.map(d => new Date(d.date).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })),
        datasets: [{
          label: 'Patients',
          data: daily.map(d => d.patientCount),
          backgroundColor: 'rgba(25, 118, 210, 0.7)',
          borderColor: '#1976d2',
          borderWidth: 1,
          borderRadius: 4
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { display: false } },
        scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
      }
    });

    const slots = this.patientVolume.volumeBySlot || [];
    this.createChart(this.slotVolumeChartRef, {
      type: 'bar',
      data: {
        labels: slots.map(s => s.slotName),
        datasets: [
          {
            label: 'Total Assignments',
            data: slots.map(s => s.totalAssignments),
            backgroundColor: 'rgba(25, 118, 210, 0.7)',
            borderRadius: 4
          },
          {
            label: 'Unique Patients',
            data: slots.map(s => s.uniquePatients),
            backgroundColor: 'rgba(46, 125, 50, 0.7)',
            borderRadius: 4
          }
        ]
      },
      options: {
        responsive: true,
        scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
      }
    });
  }

  private renderOccupancyCharts(): void {
    if (!this.occupancyReport) return;

    this.createChart(this.occupancyPieRef, {
      type: 'doughnut',
      data: {
        labels: ['Occupied', 'Available'],
        datasets: [{
          data: [this.occupancyReport.occupiedBeds, this.occupancyReport.availableBeds],
          backgroundColor: ['rgba(25, 118, 210, 0.8)', 'rgba(200, 200, 200, 0.5)'],
          borderWidth: 2
        }]
      },
      options: {
        responsive: true,
        plugins: {
          legend: { position: 'bottom' }
        }
      }
    });

    const slots = this.occupancyReport.slotOccupancy || [];
    this.createChart(this.occupancyBarRef, {
      type: 'bar',
      data: {
        labels: slots.map(s => s.slotName),
        datasets: [{
          label: 'Occupancy Rate (%)',
          data: slots.map(s => s.occupancyRate),
          backgroundColor: slots.map(s =>
            s.occupancyRate >= 80 ? 'rgba(198, 40, 40, 0.7)' :
            s.occupancyRate >= 50 ? 'rgba(245, 124, 0, 0.7)' :
            'rgba(46, 125, 50, 0.7)'
          ),
          borderRadius: 4
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { display: false } },
        scales: { y: { beginAtZero: true, max: 100, ticks: { callback: (v: any) => v + '%' } } }
      }
    });
  }

  private renderCompletionCharts(): void {
    if (!this.completionReport) return;

    const incomplete = this.completionReport.totalSessions - this.completionReport.completedSessions;
    this.createChart(this.completionPieRef, {
      type: 'doughnut',
      data: {
        labels: ['Completed', 'Incomplete'],
        datasets: [{
          data: [this.completionReport.completedSessions, incomplete],
          backgroundColor: ['rgba(46, 125, 50, 0.8)', 'rgba(245, 124, 0, 0.6)'],
          borderWidth: 2
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { position: 'bottom' } }
      }
    });

    const patients = (this.completionReport.patientCompletion || []).slice(0, 15);
    this.createChart(this.completionBarRef, {
      type: 'bar',
      data: {
        labels: patients.map(p => p.patientName.length > 15 ? p.patientName.substring(0, 15) + '...' : p.patientName),
        datasets: [{
          label: 'Completion Rate (%)',
          data: patients.map(p => p.completionRate),
          backgroundColor: patients.map(p =>
            p.completionRate >= 80 ? 'rgba(46, 125, 50, 0.7)' :
            p.completionRate >= 50 ? 'rgba(245, 124, 0, 0.7)' :
            'rgba(198, 40, 40, 0.7)'
          ),
          borderRadius: 4
        }]
      },
      options: {
        responsive: true,
        indexAxis: 'y',
        plugins: { legend: { display: false } },
        scales: { x: { beginAtZero: true, max: 100, ticks: { callback: (v: any) => v + '%' } } }
      }
    });
  }

  private renderStaffChart(): void {
    if (!this.staffPerformance?.length) return;

    this.createChart(this.staffChartRef, {
      type: 'bar',
      data: {
        labels: this.staffPerformance.map(s => s.staffName),
        datasets: [
          {
            label: 'Sessions Handled',
            data: this.staffPerformance.map(s => s.sessionsHandled),
            backgroundColor: 'rgba(25, 118, 210, 0.7)',
            borderRadius: 4
          },
          {
            label: 'Completed',
            data: this.staffPerformance.map(s => s.completedSessions),
            backgroundColor: 'rgba(46, 125, 50, 0.7)',
            borderRadius: 4
          }
        ]
      },
      options: {
        responsive: true,
        scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
      }
    });
  }

  // --- Helpers ---

  getAvgDailyVolume(): number {
    if (!this.patientVolume?.dailyVolume?.length) return 0;
    const total = this.patientVolume.dailyVolume.reduce((sum, d) => sum + d.patientCount, 0);
    return total / this.patientVolume.dailyVolume.length;
  }

  getTotalStaffSessions(): number {
    return this.staffPerformance?.reduce((sum, s) => sum + s.sessionsHandled, 0) ?? 0;
  }

  getAvgStaffDuration(): number {
    if (!this.staffPerformance?.length) return 0;
    const withDuration = this.staffPerformance.filter(s => s.avgSessionDuration != null);
    if (!withDuration.length) return 0;
    return withDuration.reduce((sum, s) => sum + (s.avgSessionDuration ?? 0), 0) / withDuration.length;
  }

  getMonthName(month: number): string {
    return this.monthOptions.find(m => m.value === month)?.label ?? '';
  }

  // --- PDF Export ---

  exportCurrentTabPdf(): void {
    const tabNames = ['Patient Volume', 'Occupancy Rates', 'Treatment Completion', 'Staff Performance', 'Monthly Summary'];
    const tabName = tabNames[this.activeTabIndex];

    const doc = new jsPDF();
    const pageWidth = doc.internal.pageSize.getWidth();

    doc.setFontSize(20);
    doc.setTextColor(26, 35, 126);
    doc.text('DialyzeFlow - Reports', 14, 20);

    doc.setFontSize(14);
    doc.setTextColor(51, 51, 51);
    doc.text(tabName, 14, 30);

    doc.setFontSize(10);
    doc.setTextColor(102, 102, 102);
    doc.text(`Generated: ${new Date().toLocaleString()}`, 14, 37);

    if (this.activeTabIndex !== 4) {
      doc.text(`Period: ${this.startDate.toLocaleDateString()} - ${this.endDate.toLocaleDateString()}`, 14, 43);
    }

    let yPos = 52;

    switch (this.activeTabIndex) {
      case 0:
        yPos = this.exportPatientVolumePdf(doc, yPos);
        break;
      case 1:
        yPos = this.exportOccupancyPdf(doc, yPos);
        break;
      case 2:
        yPos = this.exportCompletionPdf(doc, yPos);
        break;
      case 3:
        yPos = this.exportStaffPdf(doc, yPos);
        break;
      case 4:
        yPos = this.exportMonthlySummaryPdf(doc, yPos);
        break;
    }

    doc.save(`DialyzeFlow_${tabName.replace(/\s+/g, '_')}_${new Date().toISOString().split('T')[0]}.pdf`);
  }

  private exportPatientVolumePdf(doc: jsPDF, y: number): number {
    if (!this.patientVolume) return y;

    doc.setFontSize(12);
    doc.setTextColor(51, 51, 51);
    doc.text(`Total Patients: ${this.patientVolume.totalPatients}`, 14, y);
    doc.text(`Total Sessions: ${this.patientVolume.totalSessions}`, 14, y + 7);
    doc.text(`Avg Daily Volume: ${this.getAvgDailyVolume().toFixed(1)}`, 14, y + 14);
    y += 24;

    if (this.patientVolume.volumeBySlot?.length) {
      autoTable(doc, {
        startY: y,
        head: [['Slot', 'Total Assignments', 'Unique Patients']],
        body: this.patientVolume.volumeBySlot.map(s => [s.slotName, s.totalAssignments, s.uniquePatients]),
        theme: 'striped',
        headStyles: { fillColor: [25, 118, 210] }
      });
      y = (doc as any).lastAutoTable.finalY + 10;
    }

    if (this.patientVolume.dailyVolume?.length) {
      autoTable(doc, {
        startY: y,
        head: [['Date', 'Patient Count']],
        body: this.patientVolume.dailyVolume.map(d => [
          new Date(d.date).toLocaleDateString(),
          d.patientCount
        ]),
        theme: 'striped',
        headStyles: { fillColor: [25, 118, 210] }
      });
      y = (doc as any).lastAutoTable.finalY + 10;
    }

    return y;
  }

  private exportOccupancyPdf(doc: jsPDF, y: number): number {
    if (!this.occupancyReport) return y;

    doc.setFontSize(12);
    doc.text(`Total Beds: ${this.occupancyReport.totalBeds}`, 14, y);
    doc.text(`Occupied: ${this.occupancyReport.occupiedBeds}`, 14, y + 7);
    doc.text(`Available: ${this.occupancyReport.availableBeds}`, 14, y + 14);
    doc.text(`Overall Occupancy: ${this.occupancyReport.overallOccupancyRate.toFixed(1)}%`, 14, y + 21);
    y += 31;

    if (this.occupancyReport.slotOccupancy?.length) {
      autoTable(doc, {
        startY: y,
        head: [['Slot', 'Max Beds', 'Occupied', 'Occupancy Rate']],
        body: this.occupancyReport.slotOccupancy.map(s => [
          s.slotName, s.maxBeds, s.occupiedBeds, `${s.occupancyRate.toFixed(1)}%`
        ]),
        theme: 'striped',
        headStyles: { fillColor: [25, 118, 210] }
      });
      y = (doc as any).lastAutoTable.finalY + 10;
    }

    return y;
  }

  private exportCompletionPdf(doc: jsPDF, y: number): number {
    if (!this.completionReport) return y;

    doc.setFontSize(12);
    doc.text(`Total Sessions: ${this.completionReport.totalSessions}`, 14, y);
    doc.text(`Completed: ${this.completionReport.completedSessions}`, 14, y + 7);
    doc.text(`Completion Rate: ${this.completionReport.completionRate.toFixed(1)}%`, 14, y + 14);
    y += 24;

    if (this.completionReport.patientCompletion?.length) {
      autoTable(doc, {
        startY: y,
        head: [['Patient', 'Total Sessions', 'Completed', 'Completion Rate']],
        body: this.completionReport.patientCompletion.map(p => [
          p.patientName, p.totalSessions, p.completedSessions, `${p.completionRate.toFixed(1)}%`
        ]),
        theme: 'striped',
        headStyles: { fillColor: [46, 125, 50] }
      });
      y = (doc as any).lastAutoTable.finalY + 10;
    }

    return y;
  }

  private exportStaffPdf(doc: jsPDF, y: number): number {
    if (!this.staffPerformance?.length) return y;

    doc.setFontSize(12);
    doc.text(`Active Staff: ${this.staffPerformance.length}`, 14, y);
    doc.text(`Total Sessions: ${this.getTotalStaffSessions()}`, 14, y + 7);
    y += 17;

    autoTable(doc, {
      startY: y,
      head: [['Staff Name', 'Role', 'Sessions', 'Avg Duration (min)', 'Completed']],
      body: this.staffPerformance.map(s => [
        s.staffName, s.role, s.sessionsHandled, s.avgSessionDuration ?? '-', s.completedSessions
      ]),
      theme: 'striped',
      headStyles: { fillColor: [106, 27, 154] }
    });
    y = (doc as any).lastAutoTable.finalY + 10;

    return y;
  }

  private exportMonthlySummaryPdf(doc: jsPDF, y: number): number {
    if (!this.monthlySummary) return y;

    const m = this.monthlySummary;
    doc.text(`Month: ${this.getMonthName(m.month)} ${m.year}`, 14, y);
    y += 10;

    autoTable(doc, {
      startY: y,
      head: [['Metric', 'Value']],
      body: [
        ['Total Patients', m.totalPatients.toString()],
        ['New Patients', m.newPatients.toString()],
        ['Total Sessions', m.totalSessions.toString()],
        ['Completed Sessions', m.completedSessions.toString()],
        ['Completion Rate', `${m.completionRate.toFixed(1)}%`],
        ['Average Occupancy Rate', `${m.averageOccupancyRate.toFixed(1)}%`]
      ],
      theme: 'striped',
      headStyles: { fillColor: [25, 118, 210] }
    });
    y = (doc as any).lastAutoTable.finalY + 10;

    return y;
  }
}
