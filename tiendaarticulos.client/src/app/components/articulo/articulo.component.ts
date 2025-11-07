import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArticuloService, Articulo } from '../../services/articulo.service';
import { TiendaService, Tienda } from '../../services/tienda.service';

@Component({
  selector: 'app-articulo',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './articulo.component.html',
  styleUrls: ['./articulo.component.css']
})
export class ArticuloComponent implements OnInit {
  tiendas: Tienda[] = [];
  articulos: Articulo[] = [];
  idTiendaSeleccionada: number = 0;

  constructor(
    private tiendaService: TiendaService,
    private articuloService: ArticuloService
  ) { }

  ngOnInit(): void {
    this.cargarTiendas();
  }

  cargarTiendas(): void {
    this.tiendaService.getAll().subscribe({
      next: (data) => (this.tiendas = data),
      error: (err) => console.error('Error al cargar tiendas', err)
    });
  }

  onTiendaChange(): void {
    if (this.idTiendaSeleccionada > 0) {
      this.articuloService.getByTienda(this.idTiendaSeleccionada).subscribe({
        next: (data) => (this.articulos = data),
        error: (err) => {
          console.error('Error al cargar artículos', err);
          this.articulos = [];
        }
      });
    } else {
      this.articulos = [];
    }
  }
}
