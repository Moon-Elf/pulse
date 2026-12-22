import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app-shell.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AppShell {
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly currentPage = signal('Dashboard');
  readonly navigation = [
    { name: 'Dashboard', path: '/dashboard', icon: '◫' },
    { name: 'Monitors', path: '/monitors', icon: '◎' },
    { name: 'Incidents', path: '/incidents', icon: '△' }
  ];

  constructor() {
    this.updatePageTitle();
    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => this.updatePageTitle());
  }

  private updatePageTitle(): void {
    const segment = this.router.url.split('?')[0].split('/')[1];
    this.currentPage.set(segment ? segment[0].toUpperCase() + segment.slice(1) : 'Dashboard');
  }
}
