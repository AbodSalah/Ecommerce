import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { OrdersService } from '../../pages/service/admin/orders.service';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { ToastModule } from 'primeng/toast';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { MessageService, ConfirmationService } from 'primeng/api';
import { HttpErrorResponse } from '@angular/common/http';
import { StatusUpdateDialogComponent } from '../status-update-dialog/status-update-dialog.component';
import { ConfirmDialogModule } from 'primeng/confirmdialog';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [
    CommonModule,
    CardModule,
    ButtonModule,
    TableModule,
    ToastModule,
    ProgressSpinnerModule,
    StatusUpdateDialogComponent,
    ConfirmDialogModule
  ],
  providers: [MessageService, ConfirmationService],
  templateUrl: './order-details.component.html',
  styleUrls: ['./order-details.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderDetailsComponent implements OnInit {
  order: any = null;
  orderId!: number;
  loading = true;
  updatingStatus = false;
  refunding = false;
  showStatusDialog = false;

  orderStatusOptions: { label: string; value: number }[] = [
    { label: 'Pending', value: 1 },
    { label: 'Processing', value: 2 },
    { label: 'Shipped', value: 3 },
    { label: 'Delivered', value: 4 },
    { label: 'Cancelled', value: 5 },
    { label: 'Failed', value: 6 },
    { label: 'Confirmed', value: 7 }
  ];

  paymentStatuses: { [key: string]: string } = {
    "1": 'Paid',
    "2": 'Failed',
    "3": 'Refunded',
    "4": 'Pending'
  };

  
  statusStringToEnum: { [key: string]: number } = {
    Pending: 1,
    Processing: 2,
    Shipped: 3,
    Delivered: 4,
    Cancelled: 5,
    Failed: 6,
    Confirmed: 7
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private ordersService: OrdersService,
    private messageService: MessageService,
    private confirmationService: ConfirmationService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.orderId = +id;
        this.fetchOrder(this.orderId);
      } else {
        this.loading = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Invalid order ID.' });
        this.cdr.markForCheck();
      }
    });
  }

  fetchOrder(id: number) {
    this.loading = true;
    this.cdr.markForCheck();

    this.ordersService.getOrderById(id).subscribe({
      next: (res) => {
        const data = res.data;

        this.order = {
          orderId: data.id,
          date: data.orderDate,
          totalAmount: data.totalAmount,
          status: this.statusStringToEnum[data.status] || 0, 
          paymentMethod: data.paymentMethod,
          paymentStatus: this.paymentStatuses[data.paymentMethod] || 'N/A',
          shippingMethod: data.shippingMethod,
          shippingAddress: data.shippingAddress || 'N/A',
          user: {
            id: data.customer?.userId || 0,
            firstName: data.customer?.userName?.split('@')[0] || '',
            lastName: '',
            email: data.customer?.email || 'N/A',
            phone: 'N/A'
          },
          items: data.items?.map((item: any) => ({
            id: item.productId,
            name: item.productName,
            quantity: item.quantity,
            price: item.unitPrice,
            subtotal: item.quantity * item.unitPrice,
            image: 'assets/placeholder.png'
          })) || []
        };

        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (err: HttpErrorResponse) => {
        this.loading = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: err.error?.message || err.message });
        this.cdr.markForCheck();
      }
    });
  }

  getStatusName(status: number | null): string {
    if (!status) return 'Unknown';
    const statusMap: { [key: number]: string } = {
      1: 'Pending',
      2: 'Processing',
      3: 'Shipped',
      4: 'Delivered',
      5: 'Cancelled',
      6: 'Failed',
      7: 'Confirmed'
    };
    return statusMap[status] || 'Unknown';
  }

  updateStatus() {
    if (!this.order) return;
    this.showStatusDialog = true;
    this.cdr.markForCheck();
  }

  onStatusUpdated(event: { newStatus: number }) {
    if (!this.order) return;

    this.updatingStatus = true;
    this.showStatusDialog = false;

    this.ordersService.updateOrderStatus(this.order.orderId, event.newStatus).subscribe({
      next: () => {
        this.order.status = event.newStatus;
        this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Order status updated successfully.' });
        this.updatingStatus = false;
        this.cdr.markForCheck();
      },
    
    });
  }

  onStatusDialogCanceled() {
    this.showStatusDialog = false;
    this.cdr.markForCheck();
  }

  viewCustomerProfile(customerId: string) {
    if (customerId) this.router.navigate(['/admin/users', customerId]);
    else this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Invalid customer ID.' });
  }

  initiateRefund() {
    if (!this.orderId || this.order?.paymentStatus === 'Refunded') return;

    this.confirmationService.confirm({
      message: 'Are you sure you want to refund this order?',
      header: 'Confirm Refund',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.refunding = true;
        this.ordersService.refundOrder(this.orderId).subscribe({
          next: () => {
            this.fetchOrder(this.orderId);
            this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Refund initiated successfully.' });
            this.refunding = false;
            this.cdr.markForCheck();
          },
          error: (err: HttpErrorResponse) => {
            this.messageService.add({ severity: 'error', summary: 'Error', detail: err.error?.message || err.message });
            this.refunding = false;
            this.cdr.markForCheck();
          }
        });
      }
    });
  }
}
