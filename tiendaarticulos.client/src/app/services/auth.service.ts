import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly usuarioValido = 'admin';
  private readonly passwordValido = '1234';
  private readonly storageKey = 'usuarioLogueado';

  constructor(private router: Router) { }

  // 🔹 Simula el login
  login(usuario: string, password: string): Observable<boolean> {
    if (usuario === this.usuarioValido && password === this.passwordValido) {
      localStorage.setItem(this.storageKey, 'true');
      return of(true);
    } else {
      return throwError(() => ({ message: 'Usuario o contraseña incorrectos' }));
    }
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.router.navigate(['/login']);
  }

  estaAutenticado(): boolean {
    return localStorage.getItem(this.storageKey) === 'true';
  }
}
