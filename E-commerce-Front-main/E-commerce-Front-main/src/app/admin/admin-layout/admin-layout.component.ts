import { Component, ViewChild } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admin-layout',
  templateUrl: './admin-layout.component.html',
  styleUrls: ['./admin-layout.component.scss'],
  standalone: true,
  imports: [SidebarComponent, RouterOutlet, TopbarComponent, CommonModule]
})
export class AdminLayoutComponent {
  @ViewChild('sidebar') sidebar!: SidebarComponent;

  toggleSidebar() {
    if (this.sidebar) {
      this.sidebar.isCollapsed = !this.sidebar.isCollapsed;
    }
  }
}
