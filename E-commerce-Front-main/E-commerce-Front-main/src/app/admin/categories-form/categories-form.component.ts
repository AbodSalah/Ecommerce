import { Component, signal, OnInit } from '@angular/core';
import { TreeNode, MessageService, ConfirmationService } from 'primeng/api';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoryFormService, Product } from '../../pages/service/admin/category/categories-form.service';
import { ProductPageService } from '../../pages/service/admin/product-page/product-page.service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ReactiveFormsModule } from '@angular/forms';

import { TreeTableModule } from 'primeng/treetable';
import { TreeModule } from 'primeng/tree';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { InputTextModule } from 'primeng/inputtext';
import { FileUploadModule } from 'primeng/fileupload';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-categories-form',
    standalone: true,
    imports: [CommonModule, FormsModule, TreeTableModule, TreeModule, ButtonModule, ToastModule, DialogModule, ConfirmDialogModule, InputTextModule, FileUploadModule, ReactiveFormsModule],
    templateUrl: './categories-form.component.html',
    styleUrl: './categories-form.component.scss',
    providers: [MessageService, ConfirmationService]
})
export class CategoryComponent implements OnInit {
    treeTableValue: TreeNode[] = [];
    selectedTreeTableValue: any = {};
    cols: any[] = [];
    displayConfirmation = false;
    productDialog = false;
    product!: Product;
    submitted = false;
    products = signal<Product[]>([]);
    dialogTitle: string = '';
    isSubCategory: boolean = false;
    flatCategories: Product[] = [];
    private deletingId: number | null = null;
    productForm!: FormGroup;
    productDialogForAdd = false;
    selectedSubCategoryId: number | null = null;
    private deletingIsSubCategory: boolean = false;

    constructor(
        private categoryService: CategoryFormService,
        private productService: ProductPageService,
        private fb: FormBuilder,

        private messageService: MessageService
    ) {}

    ngOnInit() {
        this.productForm = this.fb.group({
            name: ['', Validators.required],
            image: [''],
            brandId: ['', Validators.required],
            originalPrice: ['', Validators.required],
            salePercentage: ['', Validators.required],
            categoryId: [''],
            createdBy: ['', Validators.required],
            status: [true, Validators.required]
        });

        this.cols = [{ field: 'image' }, { field: 'name' }];
        this.selectedTreeTableValue = {};
        this.doGet();
    }
    openAddProduct(subCategory: any) {
        this.selectedSubCategoryId = subCategory.id;
        this.productForm.reset({ status: true, createdBy: 'admin' });
        this.productForm.patchValue({ categoryId: subCategory.id });
        this.productDialogForAdd = true;
    }

    saveProductFromCategory() {
        if (this.productForm.invalid) return;

        const productData = this.productForm.value;
        productData.categoryId = this.selectedSubCategoryId;

        this.productService.doPost(productData).subscribe({
            next: () => {
                this.messageService.add({
                    severity: 'success',
                    summary: 'Added',
                    detail: 'Product added successfully'
                });
                this.productDialogForAdd = false;
            },
            error: () => {
                this.messageService.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to add product'
                });
            }
        });
    }

    doGet() {
        this.categoryService.getCategories().subscribe({
            next: (res) => {
                const categories = res.data || [];
                this.products.set(categories);
                this.flatCategories = categories;
                this.treeTableValue = this.mapApiDataToTreeNode(categories);
            },
            error: () => {
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load categories' });
            }
        });
    }

    doPost() {
        this.categoryService.createCategory(this.product).subscribe({
            next: () => {
                this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'Category Created', life: 3000 });
                this.doGet();
            },
            error: () => {
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Create failed' });
            }
        });
    }

    doPut() {
        this.categoryService.updateCategory(this.product).subscribe({
            next: () => {
                this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'Category Updated', life: 3000 });
                this.doGet();
            },
            error: () => {
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Update failed' });
            }
        });
    }

    doDelete(id: number, isSubCategory: boolean = false) {
        this.categoryService.deleteCategory(id).subscribe({
            next: () => {
                this.messageService.add({ severity: 'success', summary: 'Successful', detail: isSubCategory ? 'Sub Category Deleted' : 'Category Deleted', life: 3000 });
                this.displayConfirmation = false;
                this.doGet();
            },
            error: (err) => {
                const errorMessage = err?.error?.message;

                if (errorMessage === 'Cannot delete category linked to products.') {
                    this.messageService.add({
                        severity: 'error',
                        summary: 'خطأ',
                        detail: isSubCategory? 'Cannot delete Sub category linked to products.':'Cannot delete category linked to products.'
                    });
                } else {
                    this.messageService.add({
                        severity: 'error',
                        summary: 'خطأ',
                        detail: 'To delete this category, please remove all its sub-categories first.'
                    });
                }
            }
        });
    }

    openNewSubCategory(parentCategory: Product) {
        this.isSubCategory = true;
        this.dialogTitle = 'Add Sub-Category';
        this.product = {
            name: '',
            image: '',
            status: true,
            parentId: parentCategory.id
        };
        this.submitted = false;
        this.productDialog = true;
    }

    openNew() {
        this.dialogTitle = 'Add Category';
        this.product = { name: '', image: '', status: true };
        this.submitted = false;
        this.productDialog = true;
    }

    editProduct(product: any) {
        this.dialogTitle = this.isSubCategory ? 'Edit Sub Category' : 'Edit Category';
        let found: Product | undefined;

        if (product?.id !== undefined) {
            found = product;
        } else if (product?.key) {
            found = this.flatCategories.find((c) => Number(c.id) === Number(product.key));
        } else if (product?.data?.name) {
            found = this.flatCategories.find((c) => c.name === product.data.name);
        }

        if (!found) {
            this.messageService.add({ severity: 'warn', summary: 'Warning', detail: 'Cannot edit: source not found' });
            return;
        }

        this.product = { ...found };
        this.productDialog = true;
    }

   saveProduct() {
  this.submitted = true;

  if (!this.product.name?.trim()) return;

  // ✅ شرط جديد: لازم يرفع صورة
  if (!this.product.image) {
    this.messageService.add({
      severity: 'warn',
      summary: 'Warning',
      detail: 'Upload Image is required'
    });
    return;
  }

  if (!this.product.parentId || this.product.parentId === 0) {
      delete this.product.parentId;
  }

  if (this.product.id) {
      this.doPut();
  } else {
      this.doPost();
  }

  this.productDialog = false;
}


    private mapApiDataToTreeNode(data: Product[]): TreeNode[] {
        const build = (items: Product[]): TreeNode[] => {
            return items.map((i) => ({
                key: String(i.id),
                data: {
                    id: i.id,
                    image: i.image || 'product-placeholder.svg',
                    name: i.name,
                    parentId: i.parentId ?? null
                },
                children: build((i as any).subCategories || [])
            }));
        };
        return build(data);
    }

    openConfirmation(rowData: any) {
        console.log('Trying to delete:', rowData);
        if (!rowData?.id) {
            this.messageService.add({ severity: 'warn', summary: 'Warning', detail: 'Cannot delete: id not found' });
            return;
        }
        this.deletingId = Number(rowData.id);
        this.deletingIsSubCategory = !!rowData.parentId;
        this.displayConfirmation = true;
    }

    confirmDelete() {
        if (this.deletingId !== null) {
            this.doDelete(this.deletingId, this.deletingIsSubCategory);
        }
        this.deletingId = null;
        this.deletingIsSubCategory = false;

        this.displayConfirmation = false;
    }

    closeConfirmation() {
        this.deletingId = null;
        this.displayConfirmation = false;
    }

    hideDialog() {
        this.productDialog = false;
        this.submitted = false;
    }

    uploadImage(event: any) {
        const file: File = event.files[0];
        if (!file) return;

        this.categoryService.uploadImage(file).subscribe({
            next: (res) => {
                this.product.image = res.url;
                this.messageService.add({ severity: 'success', summary: 'Image Uploaded', detail: 'Image uploaded successfully' });
            },
            error: () => {
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Image upload failed' });
            }
        });
    }
}
