import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { CreateMonitorRequest } from '../../core/models/create-monitor-request.model';
import { Incident } from '../../core/models/incident.model';
import { Monitor } from '../../core/models/monitor.model';
import { UpdateMonitorRequest } from '../../core/models/update-monitor-request.model';
import { PulseApiService } from '../../core/services/pulse-api.service';
import { MonitorForm } from './monitor-form/monitor-form';

type MonitorStatus = 'Monitoring' | 'Down' | 'Paused';

@Component({
  selector: 'app-monitors',
  standalone: true,
  imports: [MonitorForm],
  templateUrl: './monitors.html',
  styleUrl: './monitors.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Monitors {
  private readonly api = inject(PulseApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly monitors = signal<Monitor[]>([]);
  readonly incidents = signal<Incident[]>([]);
  readonly loading = signal(true);
  readonly loadError = signal('');
  readonly showMonitorForm = signal(false);
  readonly editingMonitor = signal<Monitor | null>(null);
  readonly saving = signal(false);
  readonly actionError = signal('');
  readonly actionSuccess = signal('');

  constructor() {
    this.loadMonitors();
  }

  loadMonitors(): void {
    this.loading.set(true);
    this.loadError.set('');

    forkJoin({
      monitors: this.api.getMonitors(),
      incidents: this.api.getIncidents()
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ monitors, incidents }) => {
          this.monitors.set(monitors);
          this.incidents.set(incidents);
          this.loading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          console.error('Monitor list API error:', error);
          this.loadError.set('Could not load monitors.');
          this.loading.set(false);
        }
      });
  }

  openCreateMonitor(): void {
    this.editingMonitor.set(null);
    this.actionError.set('');
    this.showMonitorForm.set(true);
  }

  openEditMonitor(monitor: Monitor): void {
    this.editingMonitor.set(monitor);
    this.actionError.set('');
    this.showMonitorForm.set(true);
  }

  closeMonitorForm(): void {
    if (this.saving()) {
      return;
    }

    this.showMonitorForm.set(false);
    this.editingMonitor.set(null);
    this.actionError.set('');
  }

  saveMonitor(request: CreateMonitorRequest): void {
    if (this.saving()) {
      return;
    }

    const monitor = this.editingMonitor();
    this.saving.set(true);
    this.actionError.set('');

    const operation = monitor
      ? this.api.updateMonitor(monitor.id, { ...request, isEnabled: monitor.isEnabled })
      : this.api.createMonitor(request);

    operation.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.saving.set(false);
        this.showMonitorForm.set(false);
        this.editingMonitor.set(null);
        this.actionSuccess.set(monitor ? 'Monitor updated successfully.' : 'Monitor created successfully.');
        this.loadMonitors();
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        this.actionError.set(this.getErrorMessage(error, monitor ? 'Could not update monitor.' : 'Could not create monitor.'));
      }
    });
  }

  toggleMonitor(monitor: Monitor): void {
    const request: UpdateMonitorRequest = {
      name: monitor.name,
      targetUrl: monitor.targetUrl,
      checkIntervalSeconds: monitor.checkIntervalSeconds,
      timeoutSeconds: monitor.timeoutSeconds,
      expectedStatusCode: monitor.expectedStatusCode,
      isEnabled: !monitor.isEnabled
    };

    this.actionError.set('');
    this.actionSuccess.set('');
    this.api.updateMonitor(monitor.id, request).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.actionSuccess.set(request.isEnabled ? `${monitor.name} resumed.` : `${monitor.name} paused.`);
        this.loadMonitors();
      },
      error: (error: HttpErrorResponse) => {
        this.actionError.set(this.getErrorMessage(error, 'Could not change monitor status.'));
      }
    });
  }

  deleteMonitor(monitor: Monitor): void {
    if (!window.confirm(`Delete "${monitor.name}"? This action cannot be undone.`)) {
      return;
    }

    this.actionError.set('');
    this.actionSuccess.set('');
    this.api.deleteMonitor(monitor.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.actionSuccess.set(`${monitor.name} deleted successfully.`);
        this.loadMonitors();
      },
      error: (error: HttpErrorResponse) => {
        this.actionError.set(this.getErrorMessage(error, 'Could not delete monitor.'));
      }
    });
  }

  statusFor(monitor: Monitor): MonitorStatus {
    if (!monitor.isEnabled) {
      return 'Paused';
    }

    return this.incidents().some(
      incident => incident.monitorId === monitor.id && !incident.isResolved
    ) ? 'Down' : 'Monitoring';
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    const body: unknown = error.error;
    if (typeof body === 'object' && body !== null) {
      const details = body as { error?: unknown; title?: unknown };
      if (typeof details.error === 'string') {
        return details.error;
      }
      if (typeof details.title === 'string') {
        return details.title;
      }
    }
    return fallback;
  }
}
