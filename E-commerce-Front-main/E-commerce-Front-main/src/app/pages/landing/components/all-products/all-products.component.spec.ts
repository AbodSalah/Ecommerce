import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AllProductsComponent } from './all-products.component';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule } from '@angular/forms';

describe('AllProductsComponent', () => {
  let component: AllProductsComponent;
  let fixture: ComponentFixture<AllProductsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        AllProductsComponent,
        NoopAnimationsModule,
        FormsModule
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AllProductsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load products on init', () => {
    component.ngOnInit();
    expect(component.products.length).toBeGreaterThan(0);
    expect(component.filteredProducts.length).toBeGreaterThan(0);
  });

  it('should filter products by search query', () => {
    component.ngOnInit();
    component.searchQuery = 'tablet';
    component.applyFilters();
    expect(component.filteredProducts.every(p => 
      p.name.toLowerCase().includes('tablet') || p.category.toLowerCase().includes('tablet'))
    ).toBeTruthy();
  });

  it('should filter products by category', () => {
    component.ngOnInit();
    const category = component.categories[0];
    component.selectedCategories = [category];
    component.applyFilters();
    expect(component.filteredProducts.every(p => p.category === category)).toBeTruthy();
  });

  it('should filter products by price range', () => {
    component.ngOnInit();
    component.priceRange = [100, 500];
    component.applyFilters();
    expect(component.filteredProducts.every(p => 
      p.price >= 100 && p.price <= 500)
    ).toBeTruthy();
  });

  it('should sort products by price low to high', () => {
    component.ngOnInit();
    component.selectedSortOption = {name: 'Price (low to high)', value: 'price_asc'};
    component.applyFilters();
    
    const prices = component.filteredProducts.map(p => p.price);
    const sortedPrices = [...prices].sort((a, b) => a - b);
    expect(prices).toEqual(sortedPrices);
  });

  it('should reset filters', () => {
    component.ngOnInit();
    component.searchQuery = 'test';
    component.selectedCategories = [component.categories[0]];
    component.priceRange = [100, 200];
    
    component.resetFilters();
    
    expect(component.searchQuery).toBe('');
    expect(component.selectedCategories.length).toBe(0);
    expect(component.priceRange).toEqual([0, 2000]);
  });
});