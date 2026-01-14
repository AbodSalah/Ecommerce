import { Component, EventEmitter, Output, ViewEncapsulation } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AppFloatingConfigurator } from "../../layout/component/app.floatingconfigurator";

@Component({
  selector: 'app-topbar',
  templateUrl: './topbar.component.html',
  styleUrls: ['./topbar.component.scss'],
  encapsulation: ViewEncapsulation.None,
  standalone: true,
  imports: [AppFloatingConfigurator, RouterModule] 
})
export class TopbarComponent {
 
  @Output() toggleSidebarEvent = new EventEmitter<void>();

  toggleSidebar() {
    this.toggleSidebarEvent.emit();
  }
}
