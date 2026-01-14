import { Component, ViewEncapsulation } from '@angular/core';
import { AppFloatingConfigurator } from "../../layout/component/app.floatingconfigurator";


@Component({
  selector: 'app-topbar',
  templateUrl: './topbar.component.html',
  styleUrls: ['./topbar.component.scss'],
  encapsulation: ViewEncapsulation.None, 
  standalone: true,
  imports: [AppFloatingConfigurator]
})
export class TopbarComponent {}
