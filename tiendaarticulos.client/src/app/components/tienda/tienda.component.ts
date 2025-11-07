import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TiendaService, Tienda, Result } from '../../services/tienda.service';

@Component({
  selector: 'app-tienda',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tienda.component.html',
  styleUrls: ['./tienda.component.css']
})
export class TiendaComponent implements OnInit {
  tiendas: Tienda[] = [];
  nuevaTienda: Tienda = { idTienda: 0, sucursal: '' };
  tiendaSeleccionada: Tienda = { idTienda: 0, sucursal: '' };
  editando: boolean = false;

  constructor(private tiendaService: TiendaService) { }

  ngOnInit(): void {
    this.GetAll();
  }

  // ✅ Obtener todas las tiendas
  GetAll(): void {
    this.tiendaService.GetAll().subscribe({
      next: (data) => {
        console.log('Respuesta backend:', data);

        if (data.correct && Array.isArray(data.objects)) {
          this.tiendas = [...(data.objects as Tienda[])];
        } else {
          console.warn('No se recibieron tiendas válidas:', data);
          this.tiendas = [];
        }
      },
      error: (err) => {
        console.error('Error al obtener tiendas:', err);
        this.tiendas = [];
      }
    });
  }

  // ✅ Agregar tienda
  agregarTienda(): void {
    if (!this.nuevaTienda.sucursal.trim()) {
      alert('Por favor ingresa el nombre de la sucursal.');
      return;
    }

    this.tiendaService.Add(this.nuevaTienda).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('✅ Tienda agregada correctamente.');
          this.GetAll();
          this.nuevaTienda = { idTienda: 0, sucursal: '' };
        } else {
          alert(data.errorMessage || '❌ No se pudo agregar la tienda.');
        }
      },
      error: (err) => {
        console.error('Error al agregar tienda:', err);
        alert('Error de conexión con el servidor.');
      }
    });
  }

  // ✅ Editar tienda
  editarTienda(tienda: Tienda): void {
    this.editando = true;
    this.tiendaSeleccionada = { ...tienda };
  }

  // ✅ Actualizar tienda
  actualizarTienda(): void {
    if (!this.tiendaSeleccionada.idTienda) {
      alert('Selecciona una tienda válida para actualizar.');
      return;
    }

    this.tiendaService.Update(this.tiendaSeleccionada.idTienda, this.tiendaSeleccionada).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('✅ Tienda actualizada correctamente.');
          this.GetAll();
          this.cancelarEdicion();
        } else {
          alert(data.errorMessage || 'No se pudo actualizar la tienda.');
        }
      },
      error: (err) => {
        console.error('Error al actualizar tienda:', err);
      }
    });
  }

  // ✅ Eliminar tienda
  eliminarTienda(id: number): void {
    if (!confirm('¿Seguro que deseas eliminar esta tienda?')) return;

    this.tiendaService.Delete(id).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('✅ Tienda eliminada correctamente.');
          this.GetAll();
        } else {
          alert(data.errorMessage || 'No se pudo eliminar la tienda.');
        }
      },
      error: (err) => {
        console.error('Error al eliminar tienda:', err);
      }
    });
  }

  // ✅ Cancelar edición
  cancelarEdicion(): void {
    this.editando = false;
    this.tiendaSeleccionada = { idTienda: 0, sucursal: '' };
  }
}
