import { Component, EventEmitter, Input, Output, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { ButtonModule } from 'primeng/button';
import { OrdersService } from '../../pages/service/admin/orders.service';
import { MessageService } from 'primeng/api';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-status-update-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, DialogModule, DropdownModule, ButtonModule],
  providers: [MessageService],
  template: `
    <p-dialog
  header="Update Order Status"
  [(visible)]="visible"
  [modal]="true"
  [style]="{ width: '90vw', 'max-width': '500px' }"
  (onHide)="cancel()"
  appendTo="body"
>
  <div class="field p-fluid">
    <div class="mb-3">
      <strong>Current Status:</strong> {{ getStatusName(currentStatus) }}
    </div>

    <label for="status" class="block mb-2 font-medium">Select New Status</label>
    <p-dropdown
      id="status"
      [options]="allowedStatusOptions"
      [(ngModel)]="newStatus"
      optionLabel="label"
      optionValue="value"
      placeholder="Select Status"
      class="w-full"
      appendTo="body"
      (onChange)="validateSelection()"
      [disabled]="updating"
    ></p-dropdown>

    <small *ngIf="errorMessage" class="p-error block mt-1">{{ errorMessage }}</small>

    <div *ngIf="updating" class="mt-2 flex items-center gap-2">
      <i class="pi pi-spin pi-spinner"></i>
      <span>Updating status...</span>
    </div>
  </div>

  <ng-template pTemplate="footer">
    <button pButton label="Cancel" icon="pi pi-times" class="p-button-text" (click)="cancel()" [disabled]="updating"></button>
    <button 
      pButton 
      label="Save" 
      icon="pi pi-check" 
      (click)="save()" 
      [disabled]="!isSaveEnabled() || updating"
    ></button>
  </ng-template>
</p-dialog>

  `,
  styles: `
    .field {
      margin-bottom: 1rem;
    }
    label {
      display: block;
      font-weight: bold;
      margin-bottom: 0.25rem;
    }
  `
})
export class StatusUpdateDialogComponent implements OnChanges {
  @Input() order: any = null;
  @Input() statusOptions: { label: string; value: number }[] = [];
  @Input() visible: boolean = false;
  @Input() currentStatus: number | null = null;

  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() statusUpdated = new EventEmitter<{ orderId: number; newStatus: number }>();
  @Output() canceled = new EventEmitter<void>();

  newStatus: number | null = null;
  allowedStatusOptions: { label: string; value: number }[] = [];
  errorMessage: string = '';
  

  
  private readonly allowedTransitions: { [key: number]: number[] } = {
    1: [7, 5, 6], 
    7: [2, 5, 6], 
    2: [3, 5, 6], 
    3: [4, 6],    
    4: [],        
    5: [],        
    6: []        
  };

  constructor(
    private ordersService: OrdersService,
    private messageService: MessageService
  ) {}

  ngOnChanges() {
   if (this.order && this.visible) {
    this.currentStatus = this.order.status ?? this.order.orderStatus ?? null;
    this.newStatus = null; 
    this.filterAllowedStatusOptions();
    this.errorMessage = '';
  } else {
    this.reset();
  }
  }

  private filterAllowedStatusOptions() {
    if (!this.currentStatus) {
      this.allowedStatusOptions = [...this.statusOptions];
      return;
    }

    const allowedValues = this.allowedTransitions[this.currentStatus] || [];
    this.allowedStatusOptions = this.statusOptions.filter(option => 
      allowedValues.includes(option.value)
    );
  }
  

  validateSelection() {
    if (!this.newStatus || !this.currentStatus) {
      this.errorMessage = '';
      return;
    }

    if (this.newStatus === this.currentStatus) {
      this.errorMessage = 'Cannot change to the same status';
      return;
    }

    const allowedValues = this.allowedTransitions[this.currentStatus] || [];
    if (!allowedValues.includes(this.newStatus)) {
      this.errorMessage = this.getValidationMessage(this.currentStatus, this.newStatus);
    } else {
      this.errorMessage = '';
    }
  }

  isSaveEnabled(): boolean {
    if (!this.newStatus || !this.currentStatus) {
      return false;
    }

    if (this.newStatus === this.currentStatus) {
      return false;
    }

    const allowedValues = this.allowedTransitions[this.currentStatus] || [];
    return allowedValues.includes(this.newStatus);
  }

  private getValidationMessage(currentStatus: number, targetStatus: number): string {
    const statusNames: { [key: number]: string } = {
      1: 'Pending',
      2: 'Processing',
      3: 'Shipped',
      4: 'Delivered',
      5: 'Cancelled',
      6: 'Failed',
      7: 'Confirmed'
    };

    const current = statusNames[currentStatus] || 'Unknown';
    const target = statusNames[targetStatus] || 'Unknown';

    return `Cannot change from ${current} to ${target}`;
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

  updating = false; 

  save() {
    if (!this.isSaveEnabled()) {
      this.messageService.add({
        severity: 'warn',
        summary: 'Validation',
        detail: 'Please select a valid status'
      });
      return;
    }

    const orderId = this.order.orderId || this.order.id;
    this.updating = true; 

    this.ordersService.updateOrderStatus(orderId, this.newStatus!).subscribe({
      next: () => {
        this.updating = false; 
        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: `Order status updated to ${this.getStatusName(this.newStatus!)}`
        });

        this.statusUpdated.emit({ orderId, newStatus: this.newStatus! });
        this.closeDialog();
      },
      error: (err: HttpErrorResponse) => {
        this.updating = false;
        console.error('Update status failed:', err);
        const errorMessage = err.error?.message || err.message || 'Unknown error occurred';

        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: `Failed to update order status: ${errorMessage}`
        });
      }
    });
  }

  cancel() {
    this.closeDialog();
    this.canceled.emit();
  }

  private closeDialog() {
    this.visible = false;
    this.visibleChange.emit(this.visible);
    this.reset();
  }

  private reset() {
    this.newStatus = null;
    this.currentStatus = null;
    this.allowedStatusOptions = [];
    this.errorMessage = '';
  }
}