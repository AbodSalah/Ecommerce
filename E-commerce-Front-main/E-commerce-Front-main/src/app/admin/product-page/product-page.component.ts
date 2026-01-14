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
import { Customer, ProductPageService } from '../../pages/service/admin/product-page/product-page.service';
import { DialogModule } from 'primeng/dialog';
import { ReactiveFormsModule } from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { MessageService } from 'primeng/api';
import { FileUploadModule } from 'primeng/fileupload';
import { CheckboxModule } from 'primeng/checkbox';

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
        CheckboxModule
    ],
    templateUrl: './product-page.component.html',
    styleUrl: './product-page.component.scss',
    providers: [MessageService]
})
export class ProductPageComponent {
    @ViewChild('filter') filter!: ElementRef;
    customers1: Customer[] = [];
    loading: boolean = true;
    visible: boolean = false;
    productForm: FormGroup;

    displayConfirmation = false;
    selectedProductId: number | null = null;
    checkboxValue: any[] = [];
    pageSize = 10;
    totalRecords = 0;
    currentPage: number = 1;
    statusOptions = [
        { label: 'All', value: null },
        { label: 'Active', value: 1 },
        { label: 'Inactive', value: 0 }
    ];

    selectedStatus: number | null = null;

    constructor(
        private messageService: MessageService,
        private formG: FormBuilder,
        private productPageService: ProductPageService
    ) {
        this.productForm = this.formG.group({
            name: ['', Validators.required],
            image: [''],
            brandId: ['', Validators.required],
            originalPrice: ['', Validators.required],
            salePercentage: ['', Validators.required],
            categoryId: ['', Validators.required],
            createdBy: ['', Validators.required],
            status: [true, Validators.required]
        });
    }
priceFilter: number | null = null;

onPriceFilterChange() {
  this.loadProducts(1);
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

    loadProducts(page: number ,  searchValue: string = '') {
        this.loading = true;
        this.productPageService.getProducts(page, this.pageSize, searchValue, undefined, this.selectedStatus !== null ? this.selectedStatus : undefined).subscribe({
            next: (res: any) => {
            this.customers1 = (res.items || []).map((item: any) => ({
          ...item,
          isOutOfStock: item.is_out_of_stock ?? false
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

    showDialog() {
        this.visible = true;
        this.productForm.reset({ status: true });
        this.selectedProductId = null;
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

    doDelete() {
        if (this.selectedProductId === null) return;

        this.productPageService.deleteProduct(this.selectedProductId).subscribe({
            next: () => {
                this.customers1 = this.customers1.filter((p) => p.id !== this.selectedProductId);

                this.messageService.add({
                    severity: 'success',
                    summary: 'Successful',
                    detail: 'Product Deleted',
                    life: 3000
                });

                this.displayConfirmation = false;
                this.selectedProductId = null;
            },
            error: () => {
                this.messageService.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to delete the product.'
                });
            }
        });
    }

    saveProduct() {
        const formValue = this.productForm.value;
        if (this.selectedProductId) {
            this.productPageService.doEdit({ id: this.selectedProductId, ...formValue }).subscribe(() => {
                this.loadProducts(this.currentPage);
                this.messageService.add({ severity: 'success', summary: 'Updated', detail: 'Product updated successfully' });
                this.visible = false;
            });
        } else {
            this.productPageService.doPost(formValue).subscribe(() => {
                this.loadProducts(this.currentPage);
                this.messageService.add({ severity: 'success', summary: 'Added', detail: 'Product added successfully' });
                this.visible = false;
            });
        }
    }

    editProductDetails(customer: Customer) {
        this.productForm.patchValue({
            name: customer.name,
            brandId: customer.brand?.id,
            originalPrice: customer.originalPrice,
            salePercentage: customer.salePercentage,
            categoryId: customer.categories?.[0]?.id,
            createdBy: customer.createdBy || 'admin',
            image: customer.image || (customer as any).imageUrl,
            status: customer.status ?? true
        });

        this.selectedProductId = customer.id || null;
        this.visible = true;
    }
    stockStatus(customer:any){
         const newStatus  = customer.isOutOfStock;
  const oldStatus  = !newStatus;

  customer.isOutOfStock = newStatus;
        this.productPageService.stockStatus(customer.id!,newStatus).subscribe({
            next:()=>{
                customer.isOutOfStock=newStatus;
                this.messageService.add({
                    severity:'success',
                    summary:'Updated',
                    detail:`Product as ${newStatus? 'Out Of Stock': 'Available'}`,
                    life:3000
                })
            },
            error:()=>{
      customer.isOutOfStock = oldStatus;
                this.messageService.add({
                    severity:'Error',
                    summary:'Error',
                    detail:'faild to update Stock',
                    life:3000
                })
            }
        })

    }

    uploadImage(event: any) {
        const file: File = event.files[0];
        if (!file) return;

        this.productPageService.uploadImage(file).subscribe({
            next: (res) => {
                this.productForm.patchValue({ image: res.url });
                this.messageService.add({
                    severity: 'success',
                    summary: 'Image Uploaded',
                    detail: 'Image uploaded successfully'
                });
            },
            error: () => {
                this.messageService.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Image upload failed'
                });
            }
        });
    }

    onGlobalFilter(table: Table, event: Event) {
        table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
    }
    clear(table: Table) {
        table.clear();
        this.filter.nativeElement.value = '';
    }
}
