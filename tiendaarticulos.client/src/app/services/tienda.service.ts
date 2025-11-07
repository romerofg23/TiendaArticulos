import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Tienda {
  idTienda: number;
  sucursal: string;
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
export class TiendaService {
  private apiUrl = 'http://localhost:34291/api/Tienda';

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
  Add(tienda: Tienda): Observable<Result> {
    return this.http.post<Result>(this.apiUrl, tienda);
  }

  // 🔹 UPDATE
  Update(id: number, tienda: Tienda): Observable<Result> {
    return this.http.put<Result>(`${this.apiUrl}/${id}`, tienda);
  }

  // 🔹 DELETE
  Delete(id: number): Observable<Result> {
    return this.http.delete<Result>(`${this.apiUrl}/${id}`);
  }
}
