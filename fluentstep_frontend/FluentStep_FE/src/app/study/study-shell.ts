import { Component, inject, ViewEncapsulation } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { StudyStore } from './study-store';
import { Header } from '../components/header/header';
import { Footer } from '../components/footer/footer';

@Component({
  standalone: true,
  imports: [RouterOutlet, Header, Footer],
  templateUrl: './study-shell.html',
  encapsulation: ViewEncapsulation.None,
  host: { class: 'fs' }
})
export class StudyShell {
  readonly store = inject(StudyStore);
  readonly router = inject(Router);

  constructor() {
    this.router.events.pipe(takeUntilDestroyed()).subscribe(event => {
      if (event instanceof NavigationEnd) {
        window.scrollTo({ top: 0, behavior: 'instant' });
      }
    });
  }
}
