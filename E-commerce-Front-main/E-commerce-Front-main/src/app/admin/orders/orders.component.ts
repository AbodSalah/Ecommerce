import { Component, OnInit } from '@angular/core';
import { OrdersService, Order, OrdersResponse } from '../../pages/service/admin/orders.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { DropdownModule } from 'primeng/dropdown';
import { PaginatorModule, PaginatorState } from 'primeng/paginator';
import { ActivatedRoute, RouterModule, Router } from '@angular/router';
import { MultiSelectModule } from 'primeng/multiselect';
import { CalendarModule } from 'primeng/calendar';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { MessageService, ConfirmationService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { StatusUpdateDialogComponent } from '../status-update-dialog/status-update-dialog.component';
import { HttpErrorResponse } from '@angular/common/http';

export interface Filters {
  CustomerName: string;
  Status: number[];
  PaymentMethod: number | null;
  FromDate: Date | null;
  ToDate: Date | null;
  Page: number;
  Size: number;
  SortBy: string;
  SortOrder: 'asc' | 'desc';
}

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    PaginatorModule,
    RouterModule,
    MultiSelectModule,
    CalendarModule,
    ButtonModule,
    DropdownModule,
    InputTextModule,
    ToastModule,
    ConfirmDialogModule,
    StatusUpdateDialogComponent
  ],
  providers: [MessageService, ConfirmationService],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.scss']
})

export class OrdersComponent implements OnInit {
  orders: Order[] = [];
  loading = false;
  totalOrders = 0;
  showStatusDialog = false;
  selectedOrder: Order | null = null;

  newStatus: number | null = null;
  isExporting = false; 


  paymentStatuses: { [key: number]: string } = {
    0: 'Paid',
    1: 'Failed',
    2: 'Refunded',
    3: 'Pending'
  };


  orderStatuses: { [key: number]: string } = {
    1: 'Pending',
    2: 'Processing',
    3: 'Shipped',
    4: 'Delivered',
    5: 'Cancelled',
    6: 'Failed',
    7: 'Confirmed'
  };

  paymentMethods: { [key: number]: string } = {
    1: 'Cash on Delivery',
    2: 'Credit Card',
    3: 'PayPal',
    4: 'Stripe'
  };
  

  orderStatusOptions: { label: string; value: number }[] = [
    { label: 'Pending', value: 1 },
    { label: 'Processing', value: 2 },
    { label: 'Shipped', value: 3 },
    { label: 'Delivered', value: 4 },
    { label: 'Cancelled', value: 5 },
    { label: 'Failed', value: 6 },
    { label: 'Confirmed', value: 7 }
  ];

  filters: Filters = {
    CustomerName: '',
    Status: [],
    PaymentMethod: null,
    FromDate: null,
    ToDate: null,
    Page: 1,
    Size: 20,
    SortBy: 'OrderDate',
    SortOrder: 'desc'
  };

  constructor(
    private ordersService: OrdersService,
    private messageService: MessageService,
    private confirmationService: ConfirmationService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.getOrders();
  }

getOrders() {
  this.loading = true;
  const filtersCopy = { ...this.filters };
  filtersCopy.CustomerName = filtersCopy.CustomerName?.trim() || '';

  this.ordersService.getOrders(filtersCopy).subscribe({
    next: (res: OrdersResponse) => {
      this.orders = res.items;
      this.totalOrders = res.totalItems;
      this.loading = false;
    },
    error: (err: HttpErrorResponse) => {
      this.loading = false;
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: `Failed to fetch orders: ${err.error?.message || err.message}`
      });
    }
  });
}


//view details

  viewDetails(order: Order) {
    if (!order || !order.orderId) {
      this.messageService.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Invalid order selected.'
      });
      return;
    }
    this.router.navigate(['/admin/admin/orders', order.orderId]);
  }

  updateStatus(order: Order) {
    this.selectedOrder = order;
    this.showStatusDialog = true;
  }

  onStatusUpdated(event: { orderId: number; newStatus: number }) {
    const order = this.orders.find(o => o.orderId === event.orderId);
    if (order) {
      order.status = event.newStatus; 
    }
    this.showStatusDialog = false;
    this.selectedOrder = null;
  }

  applyStatusUpdate(event: { orderId: number; newStatus: number }) {
    this.loading = true;
    this.ordersService.updateOrderStatus(event.orderId, event.newStatus).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'Order status updated successfully'
        });
        
        this.getOrders();

        this.loading = false;
        this.showStatusDialog = false;
        this.selectedOrder = null;
      },
      error: () => {
        this.loading = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to update status'
        });
      }
    });
  }

  onStatusDialogCanceled() {
    this.selectedOrder = null;
    this.showStatusDialog = false;
  }
statusStringToEnum: { [key: string]: number } = {
  Pending: 1,
  Processing: 2,
  Shipped: 3,
  Delivered: 4,
  Cancelled: 5,
  Failed: 6,
  Confirmed: 7
};

onSearch() {
  this.filters.Page = 1;
  const searchValue = this.filters.CustomerName.trim();
  const orderId = Number(searchValue);

  if (!isNaN(orderId) && orderId > 0) {
    
    this.loading = true;
    this.ordersService.getOrderById(orderId).subscribe({
      next: (res: any) => {
        const data = res.data || res;
        if (data) {
          this.orders = [{
            orderId: data.id,
            orderDate: data.orderDate,
            customerId: data.customer?.userId || 0,
            customerName: data.customer?.userName || 'N/A',
            totalAmount: data.totalAmount,
            paymentMethod: data.paymentMethod || 'N/A', 
            status: data.status || 'N/A'
          }];
          this.totalOrders = 1;
        } else {
          this.orders = [];
          this.totalOrders = 0;
        }
        this.loading = false;
      },
      error: () => {
        this.orders = [];
        this.totalOrders = 0;
        this.loading = false;
      }
    });
  } else if (searchValue.length > 0) {
    
    this.loading = true;
    const filtersCopy = { ...this.filters, CustomerName: searchValue };
    this.ordersService.getOrders(filtersCopy).subscribe({
      next: (res: OrdersResponse) => {
        this.orders = res.items;
        this.totalOrders = res.totalItems;
        this.loading = false;
      },
      error: () => {
        this.orders = [];
        this.totalOrders = 0;
        this.loading = false;
      }
    });
  } else {
  
    this.getOrders();
  }
}


clearFilters() {
  this.filters = {
    CustomerName: '',
    Status: [],
    PaymentMethod: null,
    FromDate: null,
    ToDate: null,
    Page: 1,
    Size: 20,
    SortBy: 'OrderDate',
    SortOrder: 'desc'
  };
  this.getOrders();
}

  onSort(column: string) {
    if (this.filters.SortBy === column) {
      this.filters.SortOrder = this.filters.SortOrder === 'asc' ? 'desc' : 'asc';
    } else {
      this.filters.SortBy = column;
      this.filters.SortOrder = 'asc';
    }
    this.getOrders();
  }

  onPageChange(event: PaginatorState) {
    this.filters.Page = (event.page ?? 0) + 1;
    this.filters.Size = event.rows ?? 20;
    this.getOrders();
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleString();
  }

  paymentMethodsDropdown = [
    { label: 'Cash on Delivery', value: 1 },
    { label: 'Credit Card', value: 2 },
    { label: 'PayPal', value: 3 },
    { label: 'Stripe', value: 4 }
  ];


   exportOrders() {
    this.isExporting = true;
    
    this.ordersService.exportOrders(this.filters).subscribe({
      next: (data: Blob) => {
        if (data.size > 0) {
          this.downloadFile(data, 'orders-export.csv');
        } else {
          this.messageService.add({
            severity: 'info',
            summary: 'No Data',
            detail: 'There are no orders to export with the current filters.'
          });
        }
        this.isExporting = false;
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to export orders. Please try again.'
        });
        this.isExporting = false; 
      }
    });
  }

  private downloadFile(data: Blob, filename: string) {
    const url = URL.createObjectURL(data);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  canUpdateStatus(order: Order): boolean {
  const editableStatuses = [1, 2, 7]; 
  return editableStatuses.includes(order.status);
}

}


