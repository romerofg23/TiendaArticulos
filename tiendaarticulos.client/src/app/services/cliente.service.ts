import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Cliente {
  idCliente: number;
  nombre: string;
  apellidos: string;
}

export interface Result {
  correct: boolean;
  errorMessage?: string;
  ex?: any;
  object?: any;
  objects?: any[];
}

@Injectable({
  providedIn: 'root'
})
export class ClienteService {
  private apiUrl = 'http://localhost:34291/api/cliente';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Result> {
    return this.http.get<Result>(this.apiUrl);
  }

  getById(idCliente: number): Observable<Result> {
    return this.http.get<Result>(`${this.apiUrl}/${idCliente}`);
  }

  add(cliente: Cliente): Observable<Result> {
    return this.http.post<Result>(this.apiUrl, cliente);
  }

  update(cliente: Cliente): Observable<Result> {
    return this.http.put<Result>(`${this.apiUrl}/${cliente.idCliente}`, cliente);
  }

  delete(idCliente: number): Observable<Result> {
    return this.http.delete<Result>(`${this.apiUrl}/${idCliente}`);
  }
}
