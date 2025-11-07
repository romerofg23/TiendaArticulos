import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClienteService, Cliente, Result } from '../../services/cliente.service';

@Component({
  selector: 'app-cliente',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './cliente.component.html',
  styleUrls: ['./cliente.component.css']
})
export class ClienteComponent implements OnInit {
  clientes: Cliente[] = [];
  nuevoCliente: Cliente = { idCliente: 0, nombre: '', apellidos: '' };
  clienteSeleccionado: Cliente | null = null;
  editando: boolean = false;
  mensaje: string = '';
  cargando: boolean = false;

  constructor(private clienteService: ClienteService) { }

  ngOnInit(): void {
    this.obtenerClientes();
  }

  obtenerClientes(): void {
    this.cargando = true;
    this.clienteService.getAll().subscribe({
      next: (result: Result) => {
        if (result.correct && result.objects) {
          this.clientes = result.objects as Cliente[];
        } else {
          this.mensaje = result.errorMessage || 'Error al obtener los clientes.';
        }
        this.cargando = false;
      },
      error: () => {
        this.mensaje = 'Error de conexión con el servidor.';
        this.cargando = false;
      }
    });
  }

  agregarCliente(): void {
    this.clienteService.add(this.nuevoCliente).subscribe({
      next: (result: Result) => {
        if (result.correct) {
          this.mensaje = 'Cliente agregado correctamente.';
          this.obtenerClientes();
          this.nuevoCliente = { idCliente: 0, nombre: '', apellidos: '' };
        } else {
          this.mensaje = result.errorMessage || 'Error al agregar el cliente.';
        }
      },
      error: () => this.mensaje = 'Error de conexión con el servidor.'
    });
  }

  editarCliente(cliente: Cliente): void {
    this.editando = true;
    this.clienteSeleccionado = { ...cliente };
  }

  actualizarCliente(): void {
    if (this.clienteSeleccionado) {
      this.clienteService.update(this.clienteSeleccionado).subscribe({
        next: (result: Result) => {
          if (result.correct) {
            this.mensaje = 'Cliente actualizado correctamente.';
            this.cancelarEdicion();
            this.obtenerClientes();
          } else {
            this.mensaje = result.errorMessage || 'Error al actualizar el cliente.';
          }
        },
        error: () => this.mensaje = 'Error de conexión con el servidor.'
      });
    }
  }

  eliminarCliente(idCliente: number): void {
    if (confirm('¿Seguro que deseas eliminar este cliente?')) {
      this.clienteService.delete(idCliente).subscribe({
        next: (result: Result) => {
          if (result.correct) {
            this.mensaje = 'Cliente eliminado correctamente.';
            this.obtenerClientes();
          } else {
            this.mensaje = result.errorMessage || 'Error al eliminar el cliente.';
          }
        },
        error: () => this.mensaje = 'Error de conexión con el servidor.'
      });
    }
  }

  cancelarEdicion(): void {
    this.editando = false;
    this.clienteSeleccionado = null;
  }
}
