import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/bugs/components/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'bugs',
    loadComponent: () => import('./features/bugs/components/bug-list/bug-list.component').then(m => m.BugListComponent)
  },
  {
    path: 'bugs/new',
    loadComponent: () => import('./features/bugs/components/bug-form/bug-form.component').then(m => m.BugFormComponent)
  },
  {
    path: 'bugs/edit/:id',
    loadComponent: () => import('./features/bugs/components/bug-form/bug-form.component').then(m => m.BugFormComponent)
  },
  { path: '**', redirectTo: 'dashboard' }
];
