import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  usuario: string = '';
  password: string = '';
  mensajeError: string = '';

  constructor(private authService: AuthService, private router: Router) { }

  onLogin() {
    this.authService.login(this.usuario, this.password).subscribe({
      next: () => {
        this.router.navigate(['/articulos']);
      },
      error: (err) => {
        this.mensajeError = err.message || 'Usuario o contraseña incorrectos';
      }
    });
  }

  onCancel() {
    this.usuario = '';
    this.password = '';
    this.mensajeError = '';
  }

  onRegister() {
    this.router.navigate(['/registro']); 
  }
}
