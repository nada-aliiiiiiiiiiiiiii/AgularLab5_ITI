import { Routes } from '@angular/router';
import { Login } from './Componets/auth/login/login';
import { authGuard } from './Guards/auth-guard';

export const routes: Routes =
    [
        //Auth
        { path: 'auth/login', component: Login },

        //Dashboard
        {
            path: 'dashboard',
            loadComponent: () => import('./Componets/dashboard/dashboard').then(m => m.Dashboard),
            canActivate: [authGuard]
        },

        // Students CRUD (guarded)
        {
            path: 'students',
            loadComponent: () => import('./Componets/student/list/list').then(m => m.List),
            canActivate: [authGuard]
        },
        {
            path: 'students/add',
            loadComponent: () => import('./Componets/student/add/add').then(m => m.Add),
            canActivate: [authGuard]
        },
        {
            path: 'students/edit/:id',
            loadComponent: () => import('./Componets/student/edit/edit').then(m => m.Edit),
            canActivate: [authGuard]
        },


        // Departments CRUD (guarded)
        {
            path: 'departments',
            loadComponent: () => import('./Componets/Department/list/list').then(m => m.List),
            canActivate: [authGuard]
        },
        {
            path: 'departments/add',
            loadComponent: () => import('./Componets/Department/add/add').then(m => m.Add),
            canActivate: [authGuard]
        },
        {
            path: 'departments/edit/:id',
            loadComponent: () => import('./Componets/Department/edit/edit').then(m => m.Edit),
            canActivate: [authGuard]
        },

        // Redirect to login by default
        { path: '', redirectTo: '/auth/login', pathMatch: 'full' },

        // 404 fallback
        { path: '**', redirectTo: '/auth/login' }
    ];
