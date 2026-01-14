import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminRoutingModule } from './admin-routing.module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { OrdersComponent } from './orders/orders.component';
import { CategoryComponent } from './categories-form/categories-form.component';
import { PromotionsComponent } from './promotions/promotions.component';
import { OrderDetailsComponent } from './order-details/order-details.component';
import { TableModule } from 'primeng/table';
import { PaginatorModule } from 'primeng/paginator';
import { FormsModule } from '@angular/forms';
import { MultiSelectModule } from 'primeng/multiselect';
import { CalendarModule } from 'primeng/calendar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ToastModule } from 'primeng/toast';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { CardModule } from 'primeng/card';

@NgModule({
  declarations: [
   
  ],
  imports: [
     AdminLayoutComponent,
    OrdersComponent,
    CategoryComponent,
    PromotionsComponent,
    CommonModule,
    AdminRoutingModule,
    TableModule,
    PaginatorModule,
    FormsModule,
    MultiSelectModule,
    CalendarModule,
    ButtonModule,
    InputTextModule,
    ToastModule,
    DialogModule,
    DropdownModule,
    CardModule,
    OrderDetailsComponent 
  ]
})
export class AdminModule {}