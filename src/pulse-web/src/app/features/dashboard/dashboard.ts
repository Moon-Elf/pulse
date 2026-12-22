import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { Incident } from '../../core/models/incident.model';
import { Monitor } from '../../core/models/monitor.model';
import { PulseApiService } from '../../core/services/pulse-api.service';

type MonitorStatus = 'Monitoring' | 'Down' | 'Paused';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Dashboard {
  private readonly api = inject(PulseApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly monitors = signal<Monitor[]>([]);
  readonly incidents = signal<Incident[]>([]);
  readonly loading = signal(true);
  readonly errorMessage = signal('');

  readonly responseTimes = [
    42, 55, 48, 65, 58, 72, 60, 52,
    78, 68, 85, 61, 56, 74, 66, 82,
    70, 58, 64, 75, 55, 68, 49, 60
  ];

  constructor() {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.errorMessage.set('');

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
          console.error('Dashboard API error:', error);
          this.errorMessage.set('Could not load dashboard data.');
          this.loading.set(false);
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

  get operationalCount(): number {
    return this.monitors().filter(monitor => this.statusFor(monitor) === 'Monitoring').length;
  }

  get downCount(): number {
    return this.monitors().filter(monitor => this.statusFor(monitor) === 'Down').length;
  }

  get pausedCount(): number {
    return this.monitors().filter(monitor => this.statusFor(monitor) === 'Paused').length;
  }

  get healthPercentage(): number {
    const monitored = this.monitors().filter(monitor => monitor.isEnabled).length;
    return monitored === 0 ? 0 : Math.round((this.operationalCount / monitored) * 100);
  }
}
