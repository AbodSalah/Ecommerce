import { Routes } from '@angular/router';
import { Access } from './access';
import { Login } from '../auth/log-in/log-in.component';
import { Signup } from '../auth/sign-up/sign-up.component';
import { ForgetPassword } from './forget-password/forget-password.component';
import { ResetPassword } from './reset-password/reset-password.component';
import { Error } from './error';

export default [
    { path: 'access', component: Access },
    { path: 'error', component: Error },
    { path: 'login', component: Login },
    { path: 'signup', component: Signup },
    { path: 'forgot-password' , component:ForgetPassword},
    { path: 'reset-password', component: ResetPassword }

] as Routes;
