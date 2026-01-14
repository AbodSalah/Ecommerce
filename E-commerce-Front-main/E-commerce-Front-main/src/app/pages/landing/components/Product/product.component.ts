interface Product {
  id?: string;
  name: string;
  image: string;
  price: number;
  originalPrice?: number;
  onSale: boolean;
  description?: string;
  sizes?: string[];
  colors?: string[];
  sku?: string;
}
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { HeaderComponent } from "../header/header.component";
import { FooterComponent } from "../footer/footer.component";

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, HeaderComponent, FooterComponent],
  templateUrl: './product.component.html',
  styleUrls: ['./product.component.css']
})
export class ProductComponent implements OnInit {
  isLoggedIn = false;
  quantity = 1;
  productSlug: string | null = null;
  product: Product | null = null;
  
  private readonly MIN_QUANTITY = 1;

  constructor(private router: Router, private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.checkAuthStatus();
    this.loadProductDetails();
  }

  private checkAuthStatus(): void {
    this.isLoggedIn = !!sessionStorage.getItem('auth_token');
  }

  private loadProductDetails(): void {
    this.productSlug = this.route.snapshot.paramMap.get('slug');
    
    this.product = {
      name: 'Pilates 14" Touch Screen Laptop',
      image: 'assets/images/laptop.png',
      price: 85,
      originalPrice: 95,
      onSale: true,
      description: 'I\'m a product detail. I\'m a great place to add more information about your product such as sizing, material, care and cleaning instructions.',
      sizes: ['S', 'M', 'L'],
      colors: ['Black', 'Silver'],
      sku: this.productSlug || 'PILATES-001'
    };
  }

  incrementQuantity(): void {
    this.quantity++;
  }

  decrementQuantity(): void {
    if (this.quantity > this.MIN_QUANTITY) {
      this.quantity--;
    }
  }

  handleAddToCart(): void {
    if (this.requiresAuth()) return;
    
    console.log(`Added ${this.quantity} item(s) to cart`);
  }

  handleBuyNow(): void {
    if (this.requiresAuth()) return;
    
    console.log('Proceeding to checkout...');
  }

  handleWishlist(): void {
    if (this.requiresAuth()) return;
    
    console.log('Added to wishlist');
  }

  private requiresAuth(): boolean {
    if (!this.isLoggedIn) {
      this.router.navigate(['/auth/login']);
      return true;
    }
    return false;
  }
}