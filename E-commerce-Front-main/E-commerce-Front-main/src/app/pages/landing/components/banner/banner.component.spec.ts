import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { BannerComponent } from './banner.component';

describe('BannerComponent', () => {
  let component: BannerComponent;
  let fixture: ComponentFixture<BannerComponent>;
  let routerSpy = { navigate: jasmine.createSpy('navigate') };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BannerComponent],
      providers: [
        { provide: Router, useValue: routerSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(BannerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should navigate to products page with drones category when shop button is clicked', () => {
    component.navigateToProducts();
    expect(routerSpy.navigate).toHaveBeenCalledWith(
      ['/products'], 
      { queryParams: { category: 'drones-cameras' } }
    );
  });

  it('should render the banner content correctly', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.badge')?.textContent).toContain('Today\'s Special');
    expect(compiled.querySelector('.main-title')?.textContent).toContain('Best Arial View in Town');
    expect(compiled.querySelector('.discount-number')?.textContent).toContain('30%');
    expect(compiled.querySelector('.discount-text')?.textContent).toContain('OFF');
    expect(compiled.querySelector('.offer-details')?.textContent).toContain('on professional camera drones');
    expect(compiled.querySelector('.disclaimer')?.textContent).toContain('Limited quantities');
    expect(compiled.querySelector('.shop-button')?.textContent).toContain('Shop');
  });
});