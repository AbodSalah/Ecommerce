import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

interface Category {
  name: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'shop-by-category',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './shop-by-category.component.html',
  styleUrls: ['./shop-by-category.component.css']
})
export class ShopByCategoryComponent {
  categories: Category[] = [
    {
      name: 'Computers',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/laptop.svg',
      route: '/category/computers'
    },
    {
      name: 'Mobile',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/smartphone.svg',
      route: '/category/mobile'
    },
    {
      name: 'Drones & Cameras',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/drone.svg',
      route: '/category/drones-cameras'
    },
    {
      name: 'Sale',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/sale.svg',
      route: '/category/sale'
    },
    {
      name: 'Tablets',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/tablet.svg',
      route: '/category/tablets'
    },
    {
      name: 'Best Sellers',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/medal.svg',
      route: '/category/best-sellers'
    },
    {
      name: 'TV & Home Cinema',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/tv.svg',
      route: '/category/tv-cinema'
    },
    {
      name: 'Wearable Tech',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/smartwatch.svg',
      route: '/category/wearable'
    },
    {
      name: 'Speakers',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/speaker.svg',
      route: '/category/speakers'
    },
    {
      name: 'Headphones',
      icon: 'https://primefaces.org/cdn/primeng/images/landing/categories/headphones.svg',
      route: '/category/headphones'
    }
  ];
}
