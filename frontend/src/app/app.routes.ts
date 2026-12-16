
import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { TasksComponent } from './components/tasks/tasks.component';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [

  {
    path: 'login',
    component: LoginComponent
  },

  {
    path: '',
    component: TasksComponent,
    canActivate: [authGuard]
  },

  {
    path: '**',
    redirectTo: ''
  }

];
