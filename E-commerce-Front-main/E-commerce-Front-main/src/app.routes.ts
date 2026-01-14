import { Routes } from '@angular/router';
import { AppLayout } from './app/layout/component/app.layout';
import { Dashboard } from './app/pages/dashboard/dashboard';
import { Documentation } from './app/pages/documentation/documentation';
import { Landing } from './app/pages/landing/landing';
import { Notfound } from './app/pages/notfound/notfound';
import { AllProductsComponent } from '../src/app/pages/landing/components/all-products/all-products.component';
import { UserLayoutComponent } from './app/user/user-layout/user-layout.component';
import { OrdersComponent } from './app/admin/orders/orders.component';
import { AdminModule } from './app/admin/admin.module';

export const appRoutes: Routes = [
    { path: '', component: Landing },
    {
      path: 'admin', loadChildren: () => import('./app/admin/admin.module').then(m => m.AdminModule)},

    { path: 'user', component: UserLayoutComponent },
    {
        path: 'dashboard',
        component: AppLayout,
        children: [
            { path: '', component: Dashboard },
            { path: 'uikit', loadChildren: () => import('./app/pages/uikit/uikit.routes') },
            { path: 'documentation', component: Documentation },
            { path: 'pages', loadChildren: () => import('./app/pages/pages.routes') }
        ]
    },
    { path: 'products', component: AllProductsComponent },
    { path: 'products/:category', component: AllProductsComponent },
    {
        path: 'product/:slug',
        loadComponent: () =>
            import('./app/pages/landing/components/Product/product.component').then(
                m => m.ProductComponent
            )
    },
{
        path: 'categories-form',
        loadComponent: () =>
            import('./app/admin/categories-form/categories-form.component').then(
                m => m.CategoryComponent
            )
    },
    {
        path: 'products-admin',
        loadComponent : ()=>import('./app/admin/product-page/product-page.component').then(
            c=>c.ProductPageComponent
        )
    },
    {
        path:'user-managment',
        loadComponent: ()=> import('./app/admin/user-managment/user-managment.component').then(
            c =>c.UserManagmentComponent
        )
    },
    {
        path:'general-settings',
        loadComponent: ()=> import('./app/admin/general-settings/general-settings.component').then(
            c =>c.GeneralSettingsComponent
        )
    },
    { path: 'notfound', component: Notfound },
    { path: 'auth', loadChildren: () => import('./app/pages/auth/auth.routes') },
    { path: '**', redirectTo: '/notfound' }
];
