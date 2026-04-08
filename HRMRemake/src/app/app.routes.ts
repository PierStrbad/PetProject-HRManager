import { Routes } from '@angular/router';
import { PageNotFoundComponent } from './components/page-not-found/page-not-found.component';
import { PermissionService } from './guard/authentication.guard';

export const routes: Routes = [
    {
        path: '',
        pathMatch: 'full',
        redirectTo: 'login'
    },
    {
        path: 'login',
        pathMatch: 'full',
        title: 'Login',
        loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)    
    },
    { 
        path: 'reset',
        title: 'Reset Password',
        loadComponent: () => import('./components/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent)    
    },
    {

        // Za testno okruženje zakomentiraj canActivate: [PermissionService] kako bi program za testiranje mogao
        // pristupiti svim stranicama tijekom testiranja bez odobrenja

        path: 'home-page',
        title: 'Home',
        // canActivate: [PermissionService],
        loadChildren: () => import('./components/main/main.routes').then(mod => mod.HOMEPAGE_ROUTES)
    },
    { path: '**', title: '404 - Not Found', component: PageNotFoundComponent}
];