import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { BrandsComponent } from './brands.component';

describe('BrandsComponent', () => {
  let component: BrandsComponent;
  let fixture: ComponentFixture<BrandsComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        BrandsComponent,
        HttpClientTestingModule
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(BrandsComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load brands on init', () => {
    const mockBrands = [
      { id: 1, name: 'Zodiac', logoUrl: 'assets/images/brands/zodiac-logo.svg' },
      { id: 2, name: 'Zero', logoUrl: 'assets/images/brands/zero-logo.svg' }
    ];

    const req = httpMock.expectOne('/api/brands');
    expect(req.request.method).toBe('GET');
    req.flush(mockBrands);

    expect(component.brands).toEqual(mockBrands);
    expect(component.isLoading).toBeFalse();
    expect(component.hasError).toBeFalse();
  });

  it('should handle error when fetching brands fails', () => {
    const req = httpMock.expectOne('/api/brands');
    expect(req.request.method).toBe('GET');
    req.error(new ErrorEvent('Network error'));

    expect(component.isLoading).toBeFalse();
    expect(component.hasError).toBeTrue();
  });

  it('should load placeholder brands when API returns 404', () => {
    const req = httpMock.expectOne('/api/brands');
    expect(req.request.method).toBe('GET');
    req.error(new ErrorEvent('Not found'), { status: 404 });

    // Should load placeholder brands
    expect(component.brands.length).toBe(5);
    expect(component.isLoading).toBeFalse();
    expect(component.hasError).toBeFalse();
  });

  it('should display loading state while fetching brands', () => {
    component.isLoading = true;
    fixture.detectChanges();
    
    const loadingElement = fixture.nativeElement.querySelector('.loading-state');
    expect(loadingElement).toBeTruthy();
  });

  it('should display empty state when no brands are available', () => {
    component.isLoading = false;
    component.hasError = false;
    component.brands = [];
    fixture.detectChanges();
    
    const emptyElement = fixture.nativeElement.querySelector('.empty-state');
    expect(emptyElement).toBeTruthy();
  });

  it('should display error state when an error occurs', () => {
    component.isLoading = false;
    component.hasError = true;
    fixture.detectChanges();
    
    const errorElement = fixture.nativeElement.querySelector('.error-state');
    expect(errorElement).toBeTruthy();
  });

  it('should retry fetching brands when retry button is clicked', () => {
    component.isLoading = false;
    component.hasError = true;
    fixture.detectChanges();
    
    spyOn(component, 'fetchBrands');
    
    const retryButton = fixture.nativeElement.querySelector('.error-state button');
    retryButton.click();
    
    expect(component.fetchBrands).toHaveBeenCalled();
  });
});