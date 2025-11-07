import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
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

  constructor(private authService: AuthService) { }

  onLogin() {
    this.authService.login(this.usuario, this.password).subscribe({
      next: (res) => {
        alert('Login exitoso');
      },
      error: (err) => {
        this.mensajeError = err.error?.message || 'Usuario o contraseña incorrectos';
      }
    });
  }

  onRegister() {
    alert('Función de registro aún no implementada');
  }

  onCancel() {
    this.usuario = '';
    this.password = '';
    this.mensajeError = '';
  }
}
