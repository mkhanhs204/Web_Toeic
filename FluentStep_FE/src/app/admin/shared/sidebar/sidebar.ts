import { Component, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrls: ['./sidebar.css']
})
export class Sidebar {
  isCollapsed = false;
  activeSubmenu: string | null = null;

  constructor(private el: ElementRef, private router: Router) {}

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
  }

  toggleSubmenu(submenuId: string, event: Event) {
    event.stopPropagation();

    const alreadyOpen = this.activeSubmenu === submenuId;

    this.closeAllSubmenus();

    if (!alreadyOpen) {
      this.activeSubmenu = submenuId;
      this.el.nativeElement
        .querySelector(`#${submenuId}`)
        ?.classList.add('show');
      this.el.nativeElement
        .querySelector(`[data-submenu="${submenuId}"]`)
        ?.classList.add('expanded');
    }
  }

  closeAllSubmenus() {
    this.el.nativeElement
      .querySelectorAll('.submenu.show')
      .forEach((el: HTMLElement) => el.classList.remove('show'));

    this.el.nativeElement
      .querySelectorAll('.menu-item.expanded')
      .forEach((el: HTMLElement) => el.classList.remove('expanded'));

    this.activeSubmenu = null;
  }

  showPage(route: string, event?: Event) {
    event?.preventDefault();
    this.router.navigate([route]);
  }

  logout() {
    console.log('Logout clicked');
    // TODO: Implement logout logic
    this.router.navigate(['/']);
  }
}
