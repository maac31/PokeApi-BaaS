import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize, timeout } from 'rxjs';
import { PokemonsService } from '../../core/servicios/pokemons.service';
import { PaginaPokemons, PokemonResumen } from '../../shared/modelos/pokemons.model';

@Component({
  selector: 'app-pokemons-lista',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './pokemons-lista.component.html',
  styleUrl: './pokemons-lista.component.css'
})
export class PokemonsListaComponent implements OnInit {
  // filtros
  nombreBusqueda = '';
  limit = 20;

  // estado
  cargando = false;
  errorMensaje: string | null = null;
  sinResultados = false;

  // datos
  pagina: PaginaPokemons | null = null;
  resultadoBusqueda: PokemonResumen | null = null;

  constructor(private readonly pokemonsService: PokemonsService) {}

  ngOnInit(): void {
    this.cargarListado(20, 0);
  }

  buscar(): void {
    const nombre = this.nombreBusqueda.trim();
    if (!nombre) {
      this.errorMensaje = 'Escribe un nombre para buscar.';
      return;
    }

    this.cargando = true;
    this.errorMensaje = null;
    this.sinResultados = false;
    this.resultadoBusqueda = null;

    this.pokemonsService.buscarPorNombre(nombre)
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (p) => {
          this.resultadoBusqueda = p;
        },
        error: (err) => {
          if (err?.name === 'TimeoutError') this.errorMensaje = 'La consulta tardó demasiado.';
          else if (err?.status === 404) this.sinResultados = true;
          else if (err?.error?.mensaje) this.errorMensaje = err.error.mensaje;
          else this.errorMensaje = 'Error consultando el backend.';
        }
      });
  }

  limpiarBusqueda(): void {
    this.nombreBusqueda = '';
    this.resultadoBusqueda = null;
    this.errorMensaje = null;
    this.sinResultados = false;
  }

  cargarListado(limit: number, offset: number): void {
    this.cargando = true;
    this.errorMensaje = null;
    this.sinResultados = false;
    this.resultadoBusqueda = null;

    this.pokemonsService.obtenerPokemons(limit, offset)
      .pipe(
        timeout(15000),
        finalize(() => { this.cargando = false; })
      )
      .subscribe({
        next: (data) => {
          this.pagina = data;
          this.sinResultados = (data.resultados?.length ?? 0) === 0;
        },
        error: (err) => {
          if (err?.name === 'TimeoutError') this.errorMensaje = 'La consulta tardó demasiado.';
          else if (err?.error?.mensaje) this.errorMensaje = err.error.mensaje;
          else this.errorMensaje = 'Error consultando el backend.';
          this.pagina = null;
        }
      });
  }

  cambiarLimit(): void {
    this.cargarListado(this.limit, 0);
  }

  anterior(): void {
    if (!this.pagina || this.pagina.anteriorOffset === null) return;
    this.cargarListado(this.limit, this.pagina.anteriorOffset);
  }

  siguiente(): void {
    if (!this.pagina || this.pagina.siguienteOffset === null) return;
    this.cargarListado(this.limit, this.pagina.siguienteOffset);
  }
}
