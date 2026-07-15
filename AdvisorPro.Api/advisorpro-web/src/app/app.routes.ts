import { Routes } from '@angular/router';
import { ClientsList } from './features/clients/clients-list/clients-list';
import { ClientForm } from './features/clients/client-form/client-form';
import { ClientInvestments } from './features/clients/client-investments/client-investments';
import { Login } from './features/auth/login/login';
import { authGuard } from './core/guards/auth.guard';
import { UsersPage } from './features/admin/users-page/users-page';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
    { path: 'login', component: Login },
    { path: '', redirectTo: 'clients', pathMatch: 'full' },
    { path: 'clients', component: ClientsList, canActivate: [authGuard] },
    { path: 'clients/new', component: ClientForm, canActivate: [authGuard] },
    { path: 'clients/:id', component: ClientForm, canActivate: [authGuard] },
    { path: 'clients/:id/investments', component: ClientInvestments, canActivate: [authGuard] },

    { path: 'users', component: UsersPage, canActivate: [adminGuard] },

    { path: '**', redirectTo: 'clients' }
];
