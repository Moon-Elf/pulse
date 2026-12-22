import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Monitor } from '../models/monitor.model';
import { Incident } from '../models/incident.model';
import { CreateMonitorRequest } from '../models/create-monitor-request.model';
import { UpdateMonitorRequest } from '../models/update-monitor-request.model';

@Injectable({ providedIn: 'root' })
export class PulseApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5183/api';

  getMonitors(): Observable<Monitor[]> {
    return this.http.get<Monitor[]>(`${this.baseUrl}/monitors`);
  }

  getMonitor(id: string): Observable<Monitor> {
    return this.http.get<Monitor>(`${this.baseUrl}/monitors/${id}`);
  }

  createMonitor(request: CreateMonitorRequest): Observable<Monitor> {
    return this.http.post<Monitor>(`${this.baseUrl}/monitors`, request);
  }

  updateMonitor(
    id: string,
    request: UpdateMonitorRequest
  ): Observable<Monitor> {
    return this.http.put<Monitor>(`${this.baseUrl}/monitors/${id}`, request);
  }

  deleteMonitor(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/monitors/${id}`);
  }

  getIncidents(): Observable<Incident[]> {
    return this.http.get<Incident[]>(`${this.baseUrl}/incidents`);
  }

  getIncidentsByMonitor(id: string): Observable<Incident[]> {
    return this.http.get<Incident[]>(
      `${this.baseUrl}/incidents/monitor/${id}`
    );
  }
}
