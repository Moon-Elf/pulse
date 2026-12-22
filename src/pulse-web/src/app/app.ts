import { DatePipe } from '@angular/common';
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { forkJoin } from 'rxjs';

import { PulseApiService } from './services/pulse-api.service';
import { Monitor } from './models/monitor.model';
import { Incident } from './models/incident.model';
import { CreateMonitorRequest } from './models/create-monitor-request.model';
import { UpdateMonitorRequest } from './models/update-monitor-request.model';

type MonitorStatus = 'Monitoring' | 'Down' | 'Paused';

interface MonitorView {
  id: string;
  name: string;
  url: string;
  status: MonitorStatus;
  uptime: string;
  responseTime: number | null;
  lastChecked: string;
  checkIntervalSeconds: number;
  timeoutSeconds: number;
  expectedStatusCode: number;
  isEnabled: boolean;
}
type IncidentFilter = 'All' | 'Open' | 'Resolved';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [DatePipe, ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly api = inject(PulseApiService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly fb = inject(FormBuilder);

  activePage = 'Dashboard';

  monitors: MonitorView[] = [];
  incidents: Incident[] = [];

  loading = true;
  errorMessage = '';

  showMonitorForm = false;
  editingMonitorId: string | null = null;
  saving = false;

  actionError = '';
  actionSuccess = '';

  readonly monitorForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    targetUrl: [
      '',
      [
        Validators.required,
        Validators.maxLength(2048),
        Validators.pattern(/^https?:\/\/.+/i)
      ]
    ],
    checkIntervalSeconds: [60, [Validators.required, Validators.min(30), Validators.max(86400)]],
    timeoutSeconds: [10, [Validators.required, Validators.min(1), Validators.max(60)]],
    expectedStatusCode: [200, [Validators.required, Validators.min(100), Validators.max(599)]]
  });

  readonly navigation = [
    { name: 'Dashboard', icon: '◫' },
    { name: 'Monitors', icon: '◎' },
    { name: 'Incidents', icon: '△' }
  ];

  readonly responseTimes = [
    42, 55, 48, 65, 58, 72, 60, 52,
    78, 68, 85, 61, 56, 74, 66, 82,
    70, 58, 64, 75, 55, 68, 49, 60
  ];

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    forkJoin({
      monitors: this.api.getMonitors(),
      incidents: this.api.getIncidents()
    }).subscribe({
      next: ({ monitors, incidents }) => {
        try {
          this.incidents = incidents;

          const activeIncidentMonitorIds = new Set(
            incidents
              .filter(incident => !incident.isResolved)
              .map(incident => incident.monitorId)
          );

          this.monitors = monitors.map(monitor =>
            this.toMonitorView(monitor, activeIncidentMonitorIds)
          );
        } catch (error) {
          console.error('Dashboard processing error:', error);
          this.errorMessage = 'Error processing dashboard data.';
        } finally {
          this.loading = false;
          this.cdr.markForCheck();
        }
      },
      error: error => {
        console.error('Dashboard API error:', error);
        this.errorMessage = 'Could not load dashboard data.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  private toMonitorView(
    monitor: Monitor,
    activeIncidentMonitorIds: Set<string>
  ): MonitorView {
    let status: MonitorStatus;

    if (!monitor.isEnabled) {
      status = 'Paused';
    } else if (activeIncidentMonitorIds.has(monitor.id)) {
      status = 'Down';
    } else {
      status = 'Monitoring';
    }

    return {
      id: monitor.id,
      name: monitor.name,
      url: monitor.targetUrl,
      status,
      uptime: '—',
      responseTime: null,
      lastChecked: 'Check history not connected',
      checkIntervalSeconds: monitor.checkIntervalSeconds,
      timeoutSeconds: monitor.timeoutSeconds,
      expectedStatusCode: monitor.expectedStatusCode,
      isEnabled: monitor.isEnabled
    };
  }

  selectPage(page: string): void {
  this.activePage = page;
  this.actionError = '';
  this.actionSuccess = '';

  if (page === 'Incidents') {
    this.incidentFilter = 'All';
  }
}

  openCreateMonitor(): void {
    this.editingMonitorId = null;
    this.actionError = '';

    this.monitorForm.reset({
      name: '',
      targetUrl: '',
      checkIntervalSeconds: 60,
      timeoutSeconds: 10,
      expectedStatusCode: 200
    });

    this.showMonitorForm = true;
  }

  openEditMonitor(monitor: MonitorView): void {
    this.editingMonitorId = monitor.id;
    this.actionError = '';

    this.monitorForm.reset({
      name: monitor.name,
      targetUrl: monitor.url,
      checkIntervalSeconds: monitor.checkIntervalSeconds,
      timeoutSeconds: monitor.timeoutSeconds,
      expectedStatusCode: monitor.expectedStatusCode
    });

    this.showMonitorForm = true;
  }

  closeMonitorForm(): void {
    if (this.saving) {
      return;
    }

    this.showMonitorForm = false;
    this.editingMonitorId = null;
    this.actionError = '';
  }

  submitMonitor(): void {
    if (this.monitorForm.invalid || this.saving) {
      this.monitorForm.markAllAsTouched();
      return;
    }

    const values = this.monitorForm.getRawValue();

    this.saving = true;
    this.actionError = '';

    if (this.editingMonitorId) {
      const existingMonitor = this.monitors.find(
        monitor => monitor.id === this.editingMonitorId
      );

      if (!existingMonitor) {
        this.saving = false;
        this.actionError = 'Monitor could not be found.';
        return;
      }

      const request: UpdateMonitorRequest = {
        ...values,
        isEnabled: existingMonitor.isEnabled
      };

      this.api.updateMonitor(this.editingMonitorId, request).subscribe({
        next: () => {
          this.finishMonitorSave('Monitor updated successfully.');
        },
        error: error => {
          this.handleActionError(error, 'Could not update monitor.');
        }
      });

      return;
    }

    const request: CreateMonitorRequest = values;

    this.api.createMonitor(request).subscribe({
      next: () => {
        this.finishMonitorSave('Monitor created successfully.');
      },
      error: error => {
        this.handleActionError(error, 'Could not create monitor.');
      }
    });
  }

  toggleMonitor(monitor: MonitorView): void {
    const request: UpdateMonitorRequest = {
      name: monitor.name,
      targetUrl: monitor.url,
      checkIntervalSeconds: monitor.checkIntervalSeconds,
      timeoutSeconds: monitor.timeoutSeconds,
      expectedStatusCode: monitor.expectedStatusCode,
      isEnabled: !monitor.isEnabled
    };

    this.actionError = '';
    this.actionSuccess = '';

    this.api.updateMonitor(monitor.id, request).subscribe({
      next: () => {
        this.actionSuccess = request.isEnabled
          ? `${monitor.name} resumed.`
          : `${monitor.name} paused.`;

        this.loadDashboard();
      },
      error: error => {
        this.handleActionError(error, 'Could not change monitor status.');
      }
    });
  }

  deleteMonitor(monitor: MonitorView): void {
    const confirmed = window.confirm(
      `Delete "${monitor.name}"? This action cannot be undone.`
    );

    if (!confirmed) {
      return;
    }

    this.actionError = '';
    this.actionSuccess = '';

    this.api.deleteMonitor(monitor.id).subscribe({
      next: () => {
        this.actionSuccess = `${monitor.name} deleted successfully.`;
        this.loadDashboard();
      },
      error: error => {
        this.handleActionError(error, 'Could not delete monitor.');
      }
    });
  }

  private finishMonitorSave(message: string): void {
    this.saving = false;
    this.showMonitorForm = false;
    this.editingMonitorId = null;
    this.actionSuccess = message;
    this.loadDashboard();
  }

  private handleActionError(error: any, fallback: string): void {
    this.saving = false;

    this.actionError =
      error?.error?.error ??
      error?.error?.title ??
      fallback;

    this.cdr.markForCheck();
  }

  get operationalCount(): number {
    return this.monitors.filter(
      monitor => monitor.status === 'Monitoring'
    ).length;
  }

  get downCount(): number {
    return this.monitors.filter(
      monitor => monitor.status === 'Down'
    ).length;
  }

  get pausedCount(): number {
    return this.monitors.filter(
      monitor => monitor.status === 'Paused'
    ).length;
  }

  get activeIncidents(): Incident[] {
    return this.incidents.filter(
      incident => !incident.isResolved
    );
  }

  get resolvedIncidents(): Incident[] {
    return this.incidents.filter(
      incident => incident.isResolved
    );
  }

  get healthPercentage(): number {
    const monitored = this.monitors.filter(
      monitor => monitor.status !== 'Paused'
    ).length;

    if (monitored === 0) {
      return 0;
    }

    return Math.round(
      (this.operationalCount / monitored) * 100
    );
  }

  get getMonitorFormTitle(): string {
    return this.editingMonitorId ? 'Edit monitor' : 'Add monitor';
  }

  getMonitorName(monitorId: string): string {
    return this.monitors.find(
      monitor => monitor.id === monitorId
    )?.name ?? monitorId;
  }

  incidentFilter: IncidentFilter = 'All';

  setIncidentFilter(filter: IncidentFilter): void {
    this.incidentFilter = filter;
  }

  get filteredIncidents(): Incident[] {
    switch (this.incidentFilter) {
      case 'Open':
        return this.incidents.filter(incident => !incident.isResolved);

      case 'Resolved':
        return this.incidents.filter(incident => incident.isResolved);

      default:
        return this.incidents;
    }
  }

  get totalIncidentCount(): number {
    return this.incidents.length;
  }

  getMonitorUrl(monitorId: string): string {
    return this.monitors.find(
      monitor => monitor.id === monitorId
    )?.url ?? 'Monitor no longer exists';
  }

  formatIncidentDuration(incident: Incident): string {
    const start = new Date(incident.startedAtUtc).getTime();

    const end = incident.resolvedAtUtc
      ? new Date(incident.resolvedAtUtc).getTime()
      : Date.now();

    if (!Number.isFinite(start) || !Number.isFinite(end) || end < start) {
      return '—';
    }

    const totalMinutes = Math.floor((end - start) / 60000);
    const days = Math.floor(totalMinutes / 1440);
    const hours = Math.floor((totalMinutes % 1440) / 60);
    const minutes = totalMinutes % 60;

    if (days > 0) {
      return `${days}d ${hours}h ${minutes}m`;
    }

    if (hours > 0) {
      return `${hours}h ${minutes}m`;
    }

    return `${minutes}m`;
  }
}
