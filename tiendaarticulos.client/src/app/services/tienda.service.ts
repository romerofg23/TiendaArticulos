import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Tienda {
  idTienda: number;
  sucursal: string;
}

@Injectable({
  providedIn: 'root'
})
export class TiendaService {
  private apiUrl = 'https://localhost:5001/api/Tienda';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Tienda[]> {
    return this.http.get<Tienda[]>(this.apiUrl);
  }

  getById(id: number): Observable<Tienda> {
    return this.http.get<Tienda>(`${this.apiUrl}/${id}`);
  }

  create(tienda: Tienda): Observable<any> {
    return this.http.post(this.apiUrl, tienda);
  }

  update(id: number, tienda: Tienda): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, tienda);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
