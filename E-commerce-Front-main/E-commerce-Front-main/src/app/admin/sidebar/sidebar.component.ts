import { CommonModule } from '@angular/common';
import { Component, Input, HostListener } from '@angular/core';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  imports: [CommonModule,RouterModule],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss'],
  standalone: true
})
export class SidebarComponent {
  @Input() isCollapsed = false;
  isOverlay = false;

  @HostListener('window:resize', ['$event'])
  onResize() {
    this.isOverlay = window.innerWidth < 992;
  }

  ngOnInit() {
    this.onResize(); 
  }
}
