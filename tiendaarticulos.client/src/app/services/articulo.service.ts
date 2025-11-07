import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Articulo {
  idArticulo: number;
  codigo: string;
  descripcion: string;
  precio: number;
  stock: number;
  idTienda?: number;
  nombreTienda?: string;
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
export class ArticuloService {
  private apiUrl = 'http://localhost:34291/api/Articulo';
  constructor(private http: HttpClient) { }

  // 🔹 GET ALL
  GetAll(): Observable<Result> {
    return this.http.get<Result>(this.apiUrl);
  }

  // 🔹 GET BY ID
  GetById(id: number): Observable<Result> {
    return this.http.get<Result>(`${this.apiUrl}/${id}`);
  }

  // 🔹 ADD
  Add(articulo: Articulo): Observable<Result> {
    return this.http.post<Result>(this.apiUrl, articulo);
  }

  // 🔹 UPDATE
  Update(id: number, articulo: Articulo): Observable<Result> {
    return this.http.put<Result>(`${this.apiUrl}/${id}`, articulo);
  }

  // 🔹 DELETE
  Delete(id: number): Observable<Result> {
    return this.http.delete<Result>(`${this.apiUrl}/${id}`);
  }
}


