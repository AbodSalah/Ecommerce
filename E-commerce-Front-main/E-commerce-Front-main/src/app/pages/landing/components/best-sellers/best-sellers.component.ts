import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';

interface Product {
  id: number;
  name: string;
  feature: string;
  image: string;
  regularPrice: number;
  salePrice?: number | null;
  onSale: boolean;
  link: string;
}

@Component({
  selector: 'best-sellers',
  standalone: true,
  imports: [CommonModule, RouterModule, ButtonModule],
  templateUrl: './best-sellers.component.html',
  styleUrls: ['./best-sellers.component.css']
})
export class BestSellersComponent {
  products: Product[] = [
    {
      id: 1,
      name: 'JP - Space Tablet 10.4" Wi-Fi 32GB',
      feature: 'Tablet',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/tablet-silver.png',
      regularPrice: 85.00,
      salePrice: 70.00,
      onSale: true,
      link: '/product/tablet-space'
    },
    {
      id: 2,
      name: 'Ocean Pro 11 - 12.3" Touch Screen',
      feature: 'Tablet',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/tablet-blue.png',
      regularPrice: 85.00,
      salePrice: 70.00,
      onSale: true,
      link: '/product/ocean-pro'
    },
    {
      id: 3,
      name: 'Shel 50" Class LED 4K UHD Smart TV',
      feature: 'Television',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/tv.png',
      regularPrice: 85.00,
      salePrice: null,
      onSale: false,
      link: '/product/shel-tv'
    },
    {
      id: 4,
      name: 'Fitboot Inspire Fitness Tracker With Heart Rate Tracking',
      feature: 'Wearable',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/fitness-tracker.png',
      regularPrice: 85.00,
      salePrice: 70.00,
      onSale: true,
      link: '/product/fitboot-inspire'
    },
    {
      id: 5,
      name: 'SoundPro Wireless Noise Cancelling Headphones',
      feature: 'Audio',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/headphones.png',
      regularPrice: 120.00,
      salePrice: 95.00,
      onSale: true,
      link: '/product/soundpro'
    },
    {
      id: 6,
      name: 'GameStation 5 Console',
      feature: 'Gaming',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/gaming-console.png',
      regularPrice: 499.99,
      salePrice: null,
      onSale: false,
      link: '/product/gamestation'
    },
    {
      id: 7,
      name: 'UltraBook Pro 15" Laptop',
      feature: 'Computer',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/laptop.png',
      regularPrice: 1299.99,
      salePrice: 1099.99,
      onSale: true,
      link: '/product/ultrabook'
    },
    {
      id: 8,
      name: 'SmartHome Hub with Voice Control',
      feature: 'Smart Home',
      image: 'https://primefaces.org/cdn/primeng/images/landing/products/smarthome.png',
      regularPrice: 129.99,
      salePrice: null,
      onSale: false,
      link: '/product/smarthome'
    }
  ];
}