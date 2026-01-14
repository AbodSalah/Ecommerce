import { Component, OnInit, ViewChild, ElementRef, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { SliderModule } from 'primeng/slider';
import { InputTextModule } from 'primeng/inputtext';
import { TagModule } from 'primeng/tag';
// Import the header component - adjust the path as needed based on your project structure
import { HeaderComponent } from '../header/header.component';

interface Product {
    id: number;
    name: string;
    image: string;
    price: number;
    originalPrice?: number;
    category: string;
    onSale: boolean;
    link: string;
}

interface SortOption {
    name: string;
    value: string;
}

@Component({
    selector: 'app-all-products',
    standalone: true,
    imports: [
        CommonModule,
        RouterModule,
        FormsModule,
        ButtonModule,
        SliderModule,
        InputTextModule,
        TagModule,
        HeaderComponent // Add HeaderComponent to imports
    ],
    templateUrl: './all-products.component.html',
    styleUrls: ['./all-products.component.css']
})
export class AllProductsComponent implements OnInit {
    products: Product[] = [];
    filteredProducts: Product[] = [];
    categories: string[] = [];
    selectedCategories: string[] = [];
    priceRange: [number, number] = [0, 2000];

    sortOptions: SortOption[] = [
        { name: 'Recommended', value: 'recommended' },
        { name: 'Newest', value: 'newest' },
        { name: 'Price (low to high)', value: 'price_asc' },
        { name: 'Price (high to low)', value: 'price_desc' },
        { name: 'Name A-Z', value: 'name_asc' },
        { name: 'Name Z-A', value: 'name_desc' }
    ];

    selectedSortOption: SortOption = this.sortOptions[0];
    searchQuery: string = '';

    ngOnInit() {
        // Load mock products
        this.products = [
            {
                id: 1,
                name: 'Space Tablet 10.4" Wi-Fi 32GB',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/tablet-silver.png',
                price: 70,
                originalPrice: 85,
                category: 'Tablets',
                onSale: true,
                link: '/product/tablet-space'
            },
            {
                id: 2,
                name: 'Ocean Pro 11 - 12.3" Touch Screen',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/tablet-blue.png',
                price: 70,
                originalPrice: 85,
                category: 'Tablets',
                onSale: true,
                link: '/product/ocean-pro'
            },
            {
                id: 3,
                name: 'Shel 50" Class LED 4K UHD Smart TV',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/tv.png',
                price: 499.99,
                category: 'TV & Home Cinema',
                onSale: false,
                link: '/product/shel-tv'
            },
            {
                id: 4,
                name: 'Fitboot Inspire Fitness Tracker With Heart Rate',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/fitness-tracker.png',
                price: 70,
                originalPrice: 85,
                category: 'Wearable Tech',
                onSale: true,
                link: '/product/fitboot-inspire'
            },
            {
                id: 5,
                name: 'SoundPro Wireless Noise Cancelling Headphones',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/headphones.png',
                price: 95,
                originalPrice: 120,
                category: 'Audio',
                onSale: true,
                link: '/product/soundpro'
            },
            {
                id: 6,
                name: 'GameStation 5 Console',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/gaming-console.png',
                price: 499.99,
                category: 'Gaming',
                onSale: false,
                link: '/product/gamestation'
            },
            {
                id: 7,
                name: 'UltraBook Pro 15" Laptop',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/laptop.png',
                price: 1099.99,
                originalPrice: 1299.99,
                category: 'Computers',
                onSale: true,
                link: '/product/ultrabook'
            },
            {
                id: 8,
                name: 'SmartHome Hub with Voice Control',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/smarthome.png',
                price: 129.99,
                category: 'Smart Home',
                onSale: false,
                link: '/product/smarthome'
            },
            {
                id: 9,
                name: 'Premium Wireless Earbuds',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/earbuds.png',
                price: 89.99,
                originalPrice: 129.99,
                category: 'Audio',
                onSale: true,
                link: '/product/wireless-earbuds'
            },
            {
                id: 10,
                name: '4K Action Camera',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/camera.png',
                price: 249.99,
                category: 'Drones & Cameras',
                onSale: false,
                link: '/product/action-camera'
            },
            {
                id: 11,
                name: 'Smart Watch Series 5',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/smartwatch.png',
                price: 299.99,
                originalPrice: 349.99,
                category: 'Wearable Tech',
                onSale: true,
                link: '/product/smartwatch-5'
            },
            {
                id: 12,
                name: 'Bluetooth Portable Speaker',
                image: 'https://primefaces.org/cdn/primeng/images/landing/products/speaker.png',
                price: 59.99,
                category: 'Audio',
                onSale: false,
                link: '/product/bluetooth-speaker'
            }
        ];

        // Extract unique categories
        this.categories = [...new Set(this.products.map((product) => product.category))];
        const dronesIndex = this.categories.indexOf('Drones & Cameras');
        if (dronesIndex !== -1) {
            this.categories.splice(dronesIndex + 1, 0, 'Sale');
        } else {
            this.categories.push('Sale');
        }
        // Initialize filtered products
        this.applyFilters();
    }

    applyFilters() {
        let filtered = [...this.products];

        // Filter by search query
        if (this.searchQuery) {
            const query = this.searchQuery.toLowerCase();
            filtered = filtered.filter((product) => product.name.toLowerCase().includes(query) || product.category.toLowerCase().includes(query));
        }

        if (this.selectedCategories.length > 0) {
            if (this.selectedCategories.includes('Sale')) {
                // If Sale is selected, include all on-sale products
                const otherCategories = this.selectedCategories.filter((c) => c !== 'Sale');

                if (otherCategories.length > 0) {
                    // If other categories are also selected, show products that are either:
                    // 1. In the selected categories, OR
                    // 2. On sale
                    filtered = filtered.filter((product) => otherCategories.includes(product.category) || product.onSale);
                } else {
                    // If only Sale is selected, show all on-sale products
                    filtered = filtered.filter((product) => product.onSale);
                }
            } else {
                // Normal category filtering if Sale is not selected
                filtered = filtered.filter((product) => this.selectedCategories.includes(product.category));
            }
        }

        // Filter by price range
        filtered = filtered.filter((product) => product.price >= this.priceRange[0] && product.price <= this.priceRange[1]);

        // Apply sorting
        switch (this.selectedSortOption.value) {
            case 'newest':
                // For mock data, we'll just reverse the order to simulate "newest"
                filtered = [...filtered].reverse();
                break;
            case 'price_asc':
                filtered.sort((a, b) => a.price - b.price);
                break;
            case 'price_desc':
                filtered.sort((a, b) => b.price - a.price);
                break;
            case 'name_asc':
                filtered.sort((a, b) => a.name.localeCompare(b.name));
                break;
            case 'name_desc':
                filtered.sort((a, b) => b.name.localeCompare(a.name));
                break;
            // 'recommended' is default, no sorting needed
        }

        this.filteredProducts = filtered;
    }

    toggleCategory(category: string) {
        if (this.selectedCategories.includes(category)) {
            this.selectedCategories = this.selectedCategories.filter((c) => c !== category);
        } else {
            this.selectedCategories.push(category);
        }
        this.applyFilters();
    }

    onPriceRangeChange() {
        this.applyFilters();
    }

    @ViewChild('sortButton') sortButton!: ElementRef;
    showSortMenu = false;

    @HostListener('document:click', ['$event'])
    clickOutside(event: Event) {
        if (this.showSortMenu && !this.sortButton.nativeElement.contains(event.target)) {
            this.showSortMenu = false;
        }
    }

    toggleSortMenu() {
        this.showSortMenu = !this.showSortMenu;
    }

    selectSortOption(option: SortOption) {
        this.selectedSortOption = option;
        this.showSortMenu = false;
        this.applyFilters();
    }

    onSearch() {
        this.applyFilters();
    }

    resetFilters() {
        this.selectedCategories = [];
        this.priceRange = [0, 2000];
        this.searchQuery = '';
        this.selectedSortOption = this.sortOptions[0];
        this.applyFilters();
    }
}
