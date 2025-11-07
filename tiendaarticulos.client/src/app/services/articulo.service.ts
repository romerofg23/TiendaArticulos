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

@Injectable({
  providedIn: 'root'
})
export class ArticuloService {
  private apiUrl = 'https://localhost:5001/api/Articulo';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Articulo[]> {
    return this.http.get<Articulo[]>(this.apiUrl);
  }

  getByTienda(idTienda: number): Observable<Articulo[]> {
    return this.http.get<Articulo[]>(`${this.apiUrl}/ByTienda/${idTienda}`);
  }

  create(articulo: Articulo): Observable<any> {
    return this.http.post(this.apiUrl, articulo);
  }

  update(id: number, articulo: Articulo): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, articulo);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
