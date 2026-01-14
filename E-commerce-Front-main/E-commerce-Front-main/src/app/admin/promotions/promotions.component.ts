import { Component, OnInit } from '@angular/core';
import {
  FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule,
  AbstractControl, ValidationErrors
} from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { InputTextModule } from 'primeng/inputtext';
import { DialogModule } from 'primeng/dialog';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmationService, MessageService } from 'primeng/api';
import { forkJoin, Observable, of } from 'rxjs';
import { catchError, finalize } from 'rxjs/operators';
import { PromotionsService } from '../../pages/service/admin/promotions.service';
import { Promotion, PromotionCreateRequest, PromotionScope, PromotionStatus } from './campaign.model';
import { ConfirmDialog } from "primeng/confirmdialog";
import { FilterPipe } from './FilterPipe';

interface Product {
  id: number;
  name: string;
  imageUrl: string;
  salePercentage: number;
  originalPrice: number;
  currentPrice: number;
  isOnSale: boolean;
  brand: { id: number; name: string; logo: string };
  status: boolean;
  statusText: string;
  is_out_of_stock: boolean;
  categories: { id: number; name: string }[];
}

interface GroupedPromotion {
  group: string;
  promotions: Promotion[];
}

@Component({
  selector: 'app-promotions',
  standalone: true,
  templateUrl: './promotions.component.html',
  styleUrls: ['./promotions.component.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    TableModule,
    ButtonModule,
    DropdownModule,
    CalendarModule,
    InputTextModule,
    DialogModule,
    TagModule,
    ToastModule,
    ConfirmDialog,
    FilterPipe
  ],
  providers: [MessageService, ConfirmationService]
})
export class PromotionsComponent implements OnInit {
  promotions: Promotion[] = [];
  groupedPromotions: GroupedPromotion[] = [];
  promotionForm!: FormGroup;
  showDialog = false;
  isEditMode = false;
  editingPromotionId: number | null = null;
  minDate: Date = new Date();
  isSaving = false;
  isBusyRow: Record<number, boolean> = {};
  showProductsDialog = false;
  selectedPromotionProducts: Product[] = [];
  isLoadingProducts = false;
  statusFilter: string | null = null;
  titleSearch: string = '';

  PromotionStatus = PromotionStatus;
  PromotionScope = PromotionScope;

  statusOptions = [
    { label: 'All', value: null },
    { label: 'Active', value: 'Active' },
    { label: 'Upcoming', value: 'Upcoming' },
    { label: 'Expired', value: 'Expired' }
  ];

  scopeOptions = [
    { label: 'All Products', value: PromotionScope.AllProducts },
    { label: 'By Brand', value: PromotionScope.ByBrand },
    { label: 'By Category', value: PromotionScope.ByCategory }
  ];

  constructor(
    private fb: FormBuilder,
    private promotionsService: PromotionsService,
    private messageService: MessageService,
    private confirmationService: ConfirmationService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadPromotions();
  }

  private initForm(): void {
    this.promotionForm = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3)]],
      subtitle: [''],
      description: [''],
      ctaLink: ['', [Validators.pattern(/^https?:\/\/.+/)]],
      imageUrl: ['', [Validators.pattern(/^https?:\/\/.+/)]],
      scope: [PromotionScope.AllProducts, Validators.required],
      discountPercentage: [0, [Validators.min(0), Validators.max(99)]],
      discountAmount: [0, [Validators.min(0)]],
      startDate: [null, [Validators.required, this.futureDateValidator()]],
      endDate: [null, Validators.required],
      brandIds: [''],
      categoryIds: ['']
    }, { validators: [this.dateValidator, this.discountValidator] });
  }

  private futureDateValidator() {
    return (control: AbstractControl): ValidationErrors | null => {
      const raw = control.value;
      if (!raw) return null;
      const date = new Date(raw);
      if (isNaN(date.getTime())) return { invalidDate: true };
      const today = new Date();
      today.setHours(0, 0, 0, 0);
      return date < today ? { pastDate: true } : null;
    };
  }

  private dateValidator = (form: AbstractControl): ValidationErrors | null => {
    const s = form.get('startDate')?.value;
    const e = form.get('endDate')?.value;
    if (!s || !e) return null;
    const start = new Date(s);
    const end = new Date(e);
    if (isNaN(start.getTime()) || isNaN(end.getTime())) return { invalidDateRange: true };
    return start >= end ? { invalidDateRange: true } : null;
  };

  private discountValidator = (form: AbstractControl): ValidationErrors | null => {
    const percentage = Number(form.get('discountPercentage')?.value ?? 0);
    const amount = Number(form.get('discountAmount')?.value ?? 0);
    return (percentage === 0 && amount === 0) ? { invalidDiscount: true } : null;
  };

  loadPromotions(): void {
    this.promotionsService.getPromotions().subscribe({
      next: (promotions: Promotion[]) => {
        this.promotions = promotions
          .filter(p => p.status !== PromotionStatus.Deleted)
          .sort((a, b) => new Date(a.startDate).getTime() - new Date(b.startDate).getTime());
        this.updateGroupedPromotions();
      },
      error: (err: unknown) => this.showError('Failed to load promotions', err)
    });
  }

  private updateGroupedPromotions(): void {
    const active: Promotion[] = [];
    const upcoming: Promotion[] = [];
    const expired: Promotion[] = [];

    this.promotions.forEach(p => {
      const status = this.getCampaignStatus(p);
      if (status === 'Active') active.push(p);
      else if (status === 'Upcoming') upcoming.push(p);
      else if (status === 'Expired') expired.push(p);
    });

    this.groupedPromotions = [
      { group: 'Active', promotions: active },
      { group: 'Upcoming', promotions: upcoming },
      { group: 'Expired', promotions: expired }
    ].filter(group => group.promotions.length > 0);
  }

  openNew(): void {
    this.isEditMode = false;
    this.editingPromotionId = null;
    this.promotionForm.reset({
      scope: PromotionScope.AllProducts,
      discountPercentage: 0,
      discountAmount: 0,
      brandIds: '',
      categoryIds: ''
    });
    this.showDialog = true;
  }

  editPromotion(id: number): void {
    this.isEditMode = true;
    this.editingPromotionId = id;
    this.promotionsService.getPromotion(id).subscribe({
      next: (promotion: Promotion) => {
        this.promotionForm.patchValue({
          ...promotion,
          startDate: new Date(promotion.startDate),
          endDate: new Date(promotion.endDate),
          brandIds: promotion.brands ? promotion.brands.join(', ') : '',
          categoryIds: promotion.categories ? promotion.categories.join(', ') : ''
        });
        this.showDialog = true;
      },
      error: (err: unknown) => this.showError('Failed to load promotion', err)
    });
  }

  savePromotion(): void {
    if (this.promotionForm.invalid) return;

    this.isSaving = true;

    const fv = this.promotionForm.value;
    const toDate = (v: any): Date => (v instanceof Date ? v : new Date(v));

    const payload: PromotionCreateRequest = {
      title: fv.title,
      subtitle: fv.subtitle || undefined,
      description: fv.description || undefined,
      ctaLink: fv.ctaLink || undefined,
      imageUrl: fv.imageUrl || undefined,
      discountPercentage: Number(fv.discountPercentage),
      discountAmount: Number(fv.discountAmount),
      startDate: toDate(fv.startDate).toISOString(),
      endDate: toDate(fv.endDate).toISOString(),
      scope: fv.scope
    };

    const call$: Observable<Promotion> =
      this.isEditMode && this.editingPromotionId
        ? this.promotionsService.updatePromotion(this.editingPromotionId, payload)
        : this.promotionsService.createPromotion(payload);

    call$.pipe(finalize(() => { }))
      .subscribe({
        next: (saved: Promotion) => {
          this.setPromotionTarget(saved.id, fv.scope, fv);
        },
        error: (err: unknown) => {
          this.isSaving = false;
          this.showError('Failed to save promotion', err);
        }
      });
  }

  private setPromotionTarget(promotionId: number, scope: PromotionScope, formValue: any): void {
    let targetCall: Observable<Promotion> | null = null;

    switch (scope) {
      case PromotionScope.AllProducts:
        targetCall = this.promotionsService.setTargetAll(promotionId, {
          includeInactiveProducts: true,
          includeOutOfStock: true
        });
        break;

      case PromotionScope.ByBrand: {
        const brandIds = this.parseNumericIds(formValue.brandIds);
        if (brandIds.length === 0) {
          this.promotionForm.get('brandIds')?.setErrors({ required: true });
          this.isSaving = false;
          this.showError('Invalid input', 'At least one brand ID is required for By Brand scope');
          return;
        }
        targetCall = this.promotionsService.setTargetBrands(promotionId, { brandIds });
        break;
      }

      case PromotionScope.ByCategory: {
        const categoryIds = this.parseNumericIds(formValue.categoryIds);
        if (categoryIds.length === 0) {
          this.promotionForm.get('categoryIds')?.setErrors({ required: true });
          this.isSaving = false;
          this.showError('Invalid input', 'At least one category ID is required for By Category scope');
          return;
        }
        targetCall = this.promotionsService.setTargetCategories(promotionId, { categoryIds });
        break;
      }

      default:
        this.isSaving = false;
        this.showError('Invalid scope', 'Please choose a valid promotion scope');
        return;
    }

    if (!targetCall) {
      this.isSaving = false;
      this.showError('Failed to set promotion target', 'Unknown error');
      return;
    }

    targetCall.pipe(finalize(() => { this.isSaving = false; }))
      .subscribe({
        next: () => {
          this.showSuccess(this.isEditMode ? 'Promotion updated successfully' : 'Promotion created successfully');
          this.closeDialog();
          this.loadPromotions();
        },
        error: (err: unknown) => {
          this.showError('Failed to set promotion target', err);
        }
      });
  }


private parseNumericIds(input: unknown): number[] {
  if (Array.isArray(input)) {
    return (input as unknown[]).map(x => Number(x)).filter(n => Number.isFinite(n) && n > 0);
  }
  if (typeof input === 'string' && input.trim()) {
    return input.split(',').map(s => Number(s.trim())).filter(n => Number.isFinite(n) && n > 0);
  }
  return [];
}

  deletePromotion(id: number): void {
    this.confirmationService.confirm({
      message: 'Are you sure you want to delete this promotion?',
      header: 'Delete Confirmation',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.isBusyRow[id] = true;
        this.promotionsService.deletePromotion(id)
          .pipe(finalize(() => { this.isBusyRow[id] = false; }))
          .subscribe({
            next: () => {
              this.messageService.add({
                severity: 'success',
                summary: 'Deleted',
                detail: 'Promotion deleted successfully'
              });
              this.loadPromotions();
            },
            error: (err: unknown) => {
              this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: 'Failed to delete promotion'
              });
              console.error(err);
            }
          });
      }
    });
  }

  showPromotionProducts(id: number): void {
    this.isLoadingProducts = true;
    this.selectedPromotionProducts = [];
    this.showProductsDialog = true;

    this.promotionsService.getPromotion(id).subscribe({
      next: (promotion: Promotion) => {
        const productIds = promotion.productIds || [];
        if (productIds.length === 0) {
          this.isLoadingProducts = false;
          this.messageService.add({
            severity: 'info',
            summary: 'No Products',
            detail: 'No products associated with this promotion'
          });
          return;
        }

        const productObservables = productIds.map(productId =>
          this.promotionsService.getProduct(productId).pipe(
            catchError(() => of(undefined))
          )
        );

        forkJoin(productObservables).subscribe({
          next: (products: (Product | undefined)[]) => {
            this.selectedPromotionProducts = products.filter(
              (p): p is Product => p !== undefined
            );
            this.isLoadingProducts = false;

            if (this.selectedPromotionProducts.length === 0) {
              this.messageService.add({
                severity: 'warn',
                summary: 'Products Not Found',
                detail: 'Some or all products linked to this promotion are missing'
              });
            }
          },
          error: (err: unknown) => {
            this.isLoadingProducts = false;
            this.showError('Failed to load products', err);
          }
        });
      },
      error: (err: unknown) => {
        this.isLoadingProducts = false;
        this.showError('Failed to load promotion products', err);
      }
    });
  }

  getCategoryNames(categories: { id: number; name: string }[]): string {
    return categories?.map(c => c.name).join(', ') || '';
  }

  private closeDialog(): void {
    this.showDialog = false;
    this.promotionForm.reset({
      scope: PromotionScope.AllProducts,
      discountPercentage: 0,
      discountAmount: 0,
      brandIds: '',
      categoryIds: ''
    });
  }

  getCampaignStatus(promotion: Promotion): string {
    const now = new Date();
    const start = new Date(promotion.startDate);
    const end = new Date(promotion.endDate);
    if (start > now) {
      return 'Upcoming';
    }
    if (end < now) {
      return 'Expired';
    }
    if (promotion.status === PromotionStatus.Deactive) {
      return 'Deactive';
    }
    return 'Active';
  }

  getStatusSeverity(status: PromotionStatus | string): string {
    switch (status) {
      case PromotionStatus.Active:
      case 'Active':
      case 'Upcoming':
        return 'success';
      case PromotionStatus.Deactive:
      case 'Deactive':
        return 'warning';
      case 'Expired':
        return 'danger';
      default:
        return 'secondary';
    }
  }

  private showSuccess(message: string): void {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: message });
  }

  private showError(summary: string, error: unknown): void {
    const err = error as any;
    const detail = err?.error?.errors?.join?.(', ')
      || err?.error?.message
      || err?.message
      || 'Unknown error occurred';
    this.messageService.add({ severity: 'error', summary, detail });
  }


  onTitleSearch(): void {
    this.updateGroupedPromotions();
  }
}