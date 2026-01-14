import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

interface SaleProduct {
  id: number;
  name: string;
  imageUrl: string;
  originalPrice: number;
  salePrice: number;
  category?: string;
}

@Component({
  selector: 'app-on-sale',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './on-sale.component.html',
  styleUrls: ['./on-sale.component.css']
})
export class OnSaleComponent implements OnInit {
  saleProducts: SaleProduct[] = [];

  constructor() { }

  ngOnInit(): void {
    // In a real app, you'd fetch this data from an API
    this.loadSaleProducts();
  }

  loadSaleProducts(): void {
    // Mock data for development
    this.saleProducts = [
      {
        id: 1,
        name: 'Space Moon Smartwatch With Charger',
        imageUrl: 'assets/products/smartwatch.png',
        originalPrice: 85.00,
        salePrice: 70.00,
        category: 'wearable'
      },
      {
        id: 2,
        name: 'OVE Light Space 5G, 128GB',
        imageUrl: 'assets/products/smartphone.png',
        originalPrice: 85.00,
        salePrice: 70.00,
        category: 'mobile'
      },
      {
        id: 3,
        name: 'Pilates 16" Touch Screen Laptop 24GB Memory',
        imageUrl: 'assets/products/laptop.png',
        originalPrice: 85.00,
        salePrice: 70.00,
        category: 'computers'
      },
      {
        id: 4,
        name: 'Turn5 Portable Bluetooth Speaker',
        imageUrl: 'assets/products/speaker.png',
        originalPrice: 85.00,
        salePrice: 70.00,
        category: 'audio'
      }
    ];
  }
}