import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { RippleModule } from 'primeng/ripple';
import { StyleClassModule } from 'primeng/styleclass';
import { ButtonModule } from 'primeng/button';
import { DividerModule } from 'primeng/divider';

import { HeaderComponent} from './components/header/header.component';
import { BestSellersComponent } from './components/best-sellers/best-sellers.component';
import { ShopByCategoryComponent } from './components/shop-by-category/shop-by-category.component';
import { SliderSectionComponent } from './components/SliderSection/SliderSection.component';
import { BannerComponent } from './components/banner/banner.component';
import { BrandsComponent } from './components/brands/brands.component';
import { OnSaleComponent } from './components/on-sale/on-sale.component';
import { FooterComponent } from './components/footer/footer.component';

@Component({
    selector: 'app-landing',
    standalone: true,
    imports: [
        RouterModule,
        RippleModule,
        StyleClassModule,
        ButtonModule,
        DividerModule,
        HeaderComponent,
        BestSellersComponent,
        ShopByCategoryComponent,
        SliderSectionComponent,
        BannerComponent,
        BrandsComponent,
        OnSaleComponent,
        FooterComponent
    ],
    template: `
        <div class="bg-surface-0 dark:bg-surface-900">
            <div id="home" class="landing-wrapper overflow-hidden">
                <app-header></app-header>
                <app-slider-section></app-slider-section>
                <best-sellers></best-sellers>
                <app-banner></app-banner>
                <shop-by-category></shop-by-category>
                <app-brands></app-brands>
                <app-on-sale></app-on-sale>
                <app-footer></app-footer>
            </div>
        </div>
    `
})
export class Landing {}
