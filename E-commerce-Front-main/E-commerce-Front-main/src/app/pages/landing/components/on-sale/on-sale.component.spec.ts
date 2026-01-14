import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { OnSaleComponent } from './on-sale.component';

describe('OnSaleComponent', () => {
  let component: OnSaleComponent;
  let fixture: ComponentFixture<OnSaleComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        OnSaleComponent,
        RouterTestingModule
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(OnSaleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
  
  it('should load sale products on init', () => {
    expect(component.saleProducts.length).toBeGreaterThan(0);
    expect(component.saleProducts[0].name).toBeDefined();
  });
  
  it('should display the correct number of product cards', () => {
    const productCards = fixture.nativeElement.querySelectorAll('.product-card');
    expect(productCards.length).toBe(component.saleProducts.length);
  });
  
  it('should display product information correctly', () => {
    const firstProduct = component.saleProducts[0];
    const productNameEl = fixture.nativeElement.querySelector('.product-name');
    const originalPriceEl = fixture.nativeElement.querySelector('.original-price');
    const salePriceEl = fixture.nativeElement.querySelector('.sale-price');
    
    expect(productNameEl.textContent).toContain(firstProduct.name);
    expect(originalPriceEl.textContent).toContain(firstProduct.originalPrice.toFixed(2));
    expect(salePriceEl.textContent).toContain(firstProduct.salePrice.toFixed(2));
  });
  
  it('should have all product cards with SALE badge', () => {
    const saleBadges = fixture.nativeElement.querySelectorAll('.sale-badge');
    expect(saleBadges.length).toBe(component.saleProducts.length);
    
    saleBadges.forEach((badge: { textContent: any; }) => {
      expect(badge.textContent).toBe('SALE');
    });
  });
  
  it('should have a View All button that links to the sale products page', () => {
    const viewAllButton = fixture.nativeElement.querySelector('.view-all-button');
    expect(viewAllButton).toBeTruthy();
    expect(viewAllButton.getAttribute('href')).toMatch(/\/products\?onSale=true/);
  });
});