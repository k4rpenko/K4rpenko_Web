import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { App } from './pages/app/app';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: ':id', component: App },
];
