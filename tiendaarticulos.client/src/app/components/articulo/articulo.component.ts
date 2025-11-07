import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArticuloService, Articulo } from '../../services/articulo.service';

@Component({
  selector: 'app-articulo',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './articulo.component.html',
  styleUrls: ['./articulo.component.css']
})
export class ArticuloComponent implements OnInit {
  articulos: Articulo[] = [];
  nuevoArticulo: Articulo = { idArticulo: 0, codigo: '', descripcion: '', precio: 0, stock: 0 };
  articuloSeleccionado: Articulo = { idArticulo: 0, codigo: '', descripcion: '', precio: 0, stock: 0 };
  editando: boolean = false;

  constructor(private articuloService: ArticuloService) { }

  ngOnInit(): void {
    this.GetAll();
  }

  // ✅ Obtener todos los artículos
  GetAll(): void {
    this.articuloService.GetAll().subscribe({
      next: (data) => {
        console.log('Respuesta backend:', data);

        // 🔹 Validamos que realmente sea un arreglo
        if (data.correct && Array.isArray(data.objects)) {
          this.articulos = [...(data.objects as Articulo[])];
        } else {
          console.warn('No se recibieron artículos válidos:', data);
          this.articulos = [];
        }
      },
      error: (err) => {
        console.error('Error al obtener artículos:', err);
        this.articulos = [];
      }
    });
  }

  // ✅ Agregar nuevo artículo
  agregarArticulo(): void {
    if (!this.nuevoArticulo.codigo || !this.nuevoArticulo.descripcion) {
      alert('Completa todos los campos antes de agregar.');
      return;
    }

    this.articuloService.Add(this.nuevoArticulo).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('✅ Artículo agregado correctamente.');
          this.GetAll();
          this.nuevoArticulo = { idArticulo: 0, codigo: '', descripcion: '', precio: 0, stock: 0 };
        } else {
          alert(data.errorMessage || '❌ No se pudo agregar el artículo.');
        }
      },
      error: (err) => {
        console.error('Error al agregar artículo:', err);
        alert('Error de conexión con el servidor.');
      }
    });
  }

  // ✅ Editar artículo (abrir modo edición)
  editarArticulo(articulo: Articulo): void {
    this.editando = true;
    this.articuloSeleccionado = { ...articulo };
  }

  // ✅ Actualizar artículo
  actualizarArticulo(): void {
    if (!this.articuloSeleccionado.idArticulo) {
      alert('Selecciona un artículo válido para actualizar.');
      return;
    }

    this.articuloService.Update(this.articuloSeleccionado.idArticulo, this.articuloSeleccionado).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('Artículo actualizado correctamente.');
          this.GetAll();
          this.cancelarEdicion();
        } else {
          alert(data.errorMessage || 'No se pudo actualizar el artículo.');
        }
      },
      error: (err) => {
        console.error('Error al actualizar artículo:', err);
      }
    });
  }

  // ✅ Eliminar artículo
  eliminarArticulo(id: number): void {
    if (!confirm('¿Seguro que deseas eliminar este artículo?')) return;

    this.articuloService.Delete(id).subscribe({
      next: (data) => {
        if (data.correct) {
          alert('Artículo eliminado correctamente.');
          this.GetAll();
        } else {
          alert(data.errorMessage || 'No se pudo eliminar el artículo.');
        }
      },
      error: (err) => {
        console.error('Error al eliminar artículo:', err);
      }
    });
  }

  // ✅ Cancelar edición
  cancelarEdicion(): void {
    this.editando = false;
    this.articuloSeleccionado = { idArticulo: 0, codigo: '', descripcion: '', precio: 0, stock: 0 };
  }


}
