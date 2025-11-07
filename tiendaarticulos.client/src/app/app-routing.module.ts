import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TiendaComponent } from './components/tienda/tienda.component';
import { ArticuloComponent } from './components/articulo/articulo.component';
import { LoginComponent } from './login/login.component';
import { ClienteComponent } from './components/cliente/cliente.component';
import { AuthRoutes } from './auth.routes';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'articulos', component: ArticuloComponent, canActivate: [AuthRoutes] },
  { path: 'articulos', component: TiendaComponent, canActivate: [AuthRoutes] },
  { path: 'cliente', component: ClienteComponent, canActivate: [AuthRoutes] },
  { path: 'tienda', component: TiendaComponent, canActivate: [AuthRoutes] },
  { path: '**', redirectTo: 'login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
