import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PromotionService } from '../../../service/land/promotion.service';
import { Promotion } from '../../../service/land/land.interfaces'; 

@Component({
  selector: 'app-banner',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './banner.component.html',
  styleUrls: ['./banner.component.css']
})
export class BannerComponent implements OnInit {
  promotion: Promotion | null = null;

  constructor(
    private router: Router,
    private promotionService: PromotionService
  ) {}

  ngOnInit(): void {
    this.promotionService.getActivePromotions().subscribe({
      next: (res: any) => {
        console.log('✅ Promotions from server:', res.data); // <-- LOG SERVER DATA

        if (res.success && res.data && res.data.length > 0) {
          const promo = res.data[0];
          this.promotion = {
            title: promo.title,
            subtitle: promo.subtitle,
            description: promo.description,
            imageUrl: promo.imageUrl
          };
        }
      },
      error: (err: any) => {
        console.error('❌ Error fetching promotion:', err);
      }
    });
  }

  navigateToProducts() {
    this.router.navigate(['/products'], {
      queryParams: { category: 'drones-cameras' }
    });
  }
}
