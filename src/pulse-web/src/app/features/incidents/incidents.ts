import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { Incident } from '../../core/models/incident.model';
import { Monitor } from '../../core/models/monitor.model';
import { PulseApiService } from '../../core/services/pulse-api.service';

type IncidentFilter = 'All' | 'Open' | 'Resolved';

@Component({
  selector: 'app-incidents',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './incidents.html',
  styleUrl: './incidents.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Incidents {
  private readonly api = inject(PulseApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly monitors = signal<Monitor[]>([]);
  readonly incidents = signal<Incident[]>([]);
  readonly loading = signal(true);
  readonly errorMessage = signal('');
  readonly incidentFilter = signal<IncidentFilter>('All');

  constructor() {
    this.loadIncidents();
  }

  loadIncidents(): void {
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
          console.error('Incident history API error:', error);
          this.errorMessage.set('Could not load incident history.');
          this.loading.set(false);
        }
      });
  }

  setIncidentFilter(filter: IncidentFilter): void {
    this.incidentFilter.set(filter);
  }

  get activeIncidents(): Incident[] {
    return this.incidents().filter(incident => !incident.isResolved);
  }

  get resolvedIncidents(): Incident[] {
    return this.incidents().filter(incident => incident.isResolved);
  }

  get filteredIncidents(): Incident[] {
    switch (this.incidentFilter()) {
      case 'Open':
        return this.activeIncidents;
      case 'Resolved':
        return this.resolvedIncidents;
      default:
        return this.incidents();
    }
  }

  getMonitorName(monitorId: string): string {
    return this.monitors().find(monitor => monitor.id === monitorId)?.name ?? monitorId;
  }

  getMonitorUrl(monitorId: string): string {
    return this.monitors().find(monitor => monitor.id === monitorId)?.targetUrl ?? 'Monitor no longer exists';
  }

  formatIncidentDuration(incident: Incident): string {
    const start = new Date(incident.startedAtUtc).getTime();
    const end = incident.resolvedAtUtc ? new Date(incident.resolvedAtUtc).getTime() : Date.now();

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
