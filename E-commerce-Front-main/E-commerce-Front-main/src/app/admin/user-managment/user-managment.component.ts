import { Component, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { MultiSelectModule } from 'primeng/multiselect';
import { SelectModule } from 'primeng/select';
import { InputIconModule } from 'primeng/inputicon';
import { TagModule } from 'primeng/tag';
import { SliderModule } from 'primeng/slider';
import { ProgressBarModule } from 'primeng/progressbar';
import { ToggleButtonModule } from 'primeng/togglebutton';
import { ToastModule } from 'primeng/toast';
import { RatingModule } from 'primeng/rating';
import { RippleModule } from 'primeng/ripple';
import { IconFieldModule } from 'primeng/iconfield';
import { TableModule } from 'primeng/table';
import { Table } from 'primeng/table';
import { Customer, UserManagmentService } from '../../pages/service/admin/user-managment/user-managment.service';
import { DialogModule } from 'primeng/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { FileUploadModule } from 'primeng/fileupload';
import { CheckboxModule } from 'primeng/checkbox';
import { ProgressSpinnerModule } from 'primeng/progressspinner';

@Component({
    selector: 'app-product-page',
    imports: [
        TableModule,
        MultiSelectModule,
        SelectModule,
        InputIconModule,
        TagModule,
        InputTextModule,
        SliderModule,
        ProgressBarModule,
        ToggleButtonModule,
        ToastModule,
        CommonModule,
        FormsModule,
        ButtonModule,
        RatingModule,
        RippleModule,
        IconFieldModule,
        DialogModule,
        ReactiveFormsModule,
        DropdownModule,
        FileUploadModule,
        CheckboxModule,
    ],
    templateUrl: './user-managment.component.html',
    styleUrl: './user-managment.component.scss',
    providers: []
})
export class UserManagmentComponent {
    @ViewChild('filter') filter!: ElementRef;
    customers1: Customer[] = [];
    loading: boolean = true;
    visible: boolean = false;
    userForm: FormGroup;

    displayConfirmation = false;
    selectedProductId: number | null = null;
    pageSize = 10;
    totalRecords = 0;
    currentPage: number = 1;
    userProfile: any = null;
    statusOptions = [
        { label: 'All', value: null },
        { label: 'Active', value: 1 },
        { label: 'Inactive', value: 0 }
    ];

    selectedStatus: number | null = null;
    userOrders: any[] = [];
    totalOrders: number = 0;
ordersPage: number = 1;
ordersPageSize: number = 5;

selectedUserId: string='' ;


    constructor(
        private formG: FormBuilder,
        private UserManagementService: UserManagmentService
    ) {
        this.userForm = this.formG.group({
            id: [{ value: '', disabled: true }, Validators.required],
            nameOrEmail: [{ value: '', disabled: true }, Validators.required],
            email: [{ value: '', disabled: true }, Validators.required],
            joinedAt: [{ value: '', disabled: true }, Validators.required],
            isActive: [{ value: '', disabled: true }, Validators.required],
            ordersCount: [{ value: '', disabled: true }, Validators.required],
            phoneNumber: [{ value: '', disabled: true }, Validators.required],
        });
    }
    onStatusChange(event: any) {
        this.selectedStatus = event.value;
        this.loadProducts(1);
    }
    onSearchChange(event: any) {
        const value = (event.target as HTMLInputElement).value;
        this.loadProducts(1, value);
    }

    ngOnInit() {
        this.loadProducts(this.currentPage);
    }

    loadProducts(page: number, searchValue: string = '') {
        this.loading = true;
        this.UserManagementService.getUsers(page, this.pageSize, searchValue, this.selectedStatus).subscribe({
            next: (res: any) => {
                this.customers1 = (res.items || []).map((item: any) => ({
                    ...item,
                    id: item.id
                }));

                this.totalRecords = res.totalItems || this.customers1.length;
                this.currentPage = res.currentPage || page;
                this.loading = false;
            },
            error: (err) => {
                console.error(err);
                this.loading = false;
            }
        });
    }
showDialog(user: any) {
  this.selectedUserId = user.aspNetUserId;
  this.loadUserProfile(this.selectedUserId, 1, () => {
    this.visible = true;
  });
}
loadUserProfile(userId: string, page: number = 1, callback?: () => void) {
      this.loading = true;
  this.UserManagementService.getUserProfile(userId, page, this.ordersPageSize).subscribe({
    next: (res: any) => {
      const profile = res.data.profile;
      this.totalOrders = res.data.totalOrders;
      this.userOrders = res.data.orders || [];

      this.userForm.patchValue({
        id: profile.id,
        nameOrEmail: profile.firstName + ' ' + profile.lastName,
        email: profile.email,
        joinedAt: new Date(profile.createdOn).toLocaleDateString(),
        isActive: profile.status === 1 ? 'Yes' : 'No',
        ordersCount: this.totalOrders,
        phoneNumber: profile.phoneNumber ?? 'Nothing phone'
      });
 this.loading = false;
      if (callback) callback();
    },
    error: (err) => {
      console.error('Error loading profile:', err);
      this.loading = false;
    }
  });
}



onOrdersPageChange(event: any) {
  this.currentPage = event.first / event.rows + 1;
  this.ordersPageSize = event.rows;
  this.loadUserProfile(this.selectedUserId, this.currentPage);
}

    onPageChange(event: any) {
        this.currentPage = event.first / event.rows + 1;
        this.pageSize = event.rows;
        this.loadProducts(this.currentPage);
    }



    openConfirmation(productId: number) {
        this.selectedProductId = productId;
        this.displayConfirmation = true;
    }

    closeConfirmation() {
        this.displayConfirmation = false;
        this.selectedProductId = null;
    }
    onGlobalFilter(table: Table, event: Event) {
        table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
    }
    clear(table: Table) {
        table.clear();
        this.filter.nativeElement.value = '';
    }
}
