import { Routes } from '@angular/router';
import { AppShell } from './layout/app-shell/app-shell';
import { Dashboard } from './features/dashboard/dashboard';
import { Incidents } from './features/incidents/incidents';
import { Monitors } from './features/monitors/monitors';

export const routes: Routes = [
  {
    path: '',
    component: AppShell,
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: Dashboard },
      { path: 'monitors', component: Monitors },
      { path: 'incidents', component: Incidents },
      { path: '**', redirectTo: 'dashboard' }
    ]
  }
];
