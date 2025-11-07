import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TiendaService, Tienda } from '../../services/tienda.service';

@Component({
  selector: 'app-tienda',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tienda.component.html',
  styleUrls: ['./tienda.component.css']
})
export class TiendaComponent implements OnInit {
  tienda: Tienda = { idTienda: 0, sucursal: '' };
  tiendas: Tienda[] = [];

  constructor(private tiendaService: TiendaService) { }

  ngOnInit(): void {
    this.cargarTiendas();
  }

  cargarTiendas(): void {
    this.tiendaService.getAll().subscribe({
      next: (data) => (this.tiendas = data),
      error: (err) => console.error('Error al cargar tiendas', err)
    });
  }

  guardar(): void {
    if (this.tienda.idTienda === 0) {
      this.tiendaService.create(this.tienda).subscribe(() => {
        alert('Tienda agregada correctamente');
        this.cargarTiendas();
        this.tienda = { idTienda: 0, sucursal: '' };
      });
    } else {
      this.tiendaService.update(this.tienda.idTienda, this.tienda).subscribe(() => {
        alert('Tienda actualizada correctamente');
        this.cargarTiendas();
        this.tienda = { idTienda: 0, sucursal: '' };
      });
    }
  }

  editar(tienda: Tienda): void {
    this.tienda = { ...tienda };
  }

  eliminar(id: number): void {
    if (confirm('¿Deseas eliminar esta tienda?')) {
      this.tiendaService.delete(id).subscribe(() => {
        alert('Tienda eliminada');
        this.cargarTiendas();
      });
    }
  }
}
