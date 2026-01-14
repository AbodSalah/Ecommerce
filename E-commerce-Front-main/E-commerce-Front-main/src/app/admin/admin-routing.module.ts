import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { OrdersComponent } from './orders/orders.component';
import { CategoryComponent } from './categories-form/categories-form.component';
import { ProductPageComponent } from './product-page/product-page.component';
import { OrderDetailsComponent } from './order-details/order-details.component';
import { PromotionsComponent } from './promotions/promotions.component';
import { ProductComponent } from '../pages/landing/components/Product/product.component';
import { UserManagmentComponent } from './user-managment/user-managment.component';
import { GeneralSettingsComponent } from './general-settings/general-settings.component';

const routes: Routes = [
    {
        path: '',
        component: AdminLayoutComponent,
        children: [
            { path: 'orders', component: OrdersComponent },
            { path: 'categories', component: CategoryComponent },
            { path: 'products', component: ProductPageComponent },
            { path: 'users', component: UserManagmentComponent },
            { path: 'settings', component: GeneralSettingsComponent },


            //{ path: '', redirectTo: 'orders', pathMatch: 'full' }
            { path: 'admin/orders/:id', component: OrderDetailsComponent },
            { path: 'promotions', component: PromotionsComponent }
        ]
    }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class AdminRoutingModule {}
