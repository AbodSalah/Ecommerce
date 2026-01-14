import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BrandService } from '../../../service/land/brand.service';
import { Brand } from '../../../service/land/land.interfaces'; // Adjust path if needed

@Component({
  selector: 'app-brands',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './brands.component.html',
  styleUrls: ['./brands.component.css']
})
export class BrandsComponent implements OnInit {
  brands: Brand[] = [];
  isLoading = true;
  hasError = false;

  constructor(private brandService: BrandService) {}

  ngOnInit(): void {
    this.fetchBrands();
  }

  fetchBrands(): void {
    this.isLoading = true;
    this.hasError = false;

    this.brandService.getActiveBrands().subscribe({
      next: (res: any) => {
        if (res.success && res.data) {
          this.brands = res.data;
        } else {
          this.brands = [];
        }
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error fetching brands:', error);
        this.hasError = true;
        this.isLoading = false;

        if (error.status === 404) {
          this.loadPlaceholderBrands();
        }
      }
    });
  }

  private loadPlaceholderBrands(): void {
    this.brands = [
      { id: 1, name: 'Zodiac', logoUrl: '../../../../../assets/zodiac-logo.png' },
      { id: 2, name: 'Zero', logoUrl: '../../../../../assets/zero-logo.jpeg' },
      { id: 3, name: 'PJK', logoUrl: '../../../../../assets/pjk-logo.png' },
      { id: 4, name: 'BXL', logoUrl: '../../../../../assets/bxl-logo.png' },
      { id: 5, name: 'Horizon', logoUrl: '../../../../../assets/horizon-logo.jpeg' }
    ];
    this.hasError = false;
  }
}
