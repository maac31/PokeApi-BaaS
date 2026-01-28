import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PaginaPokemons, PokemonResumen } from '../../shared/modelos/pokemons.model';

@Injectable({
  providedIn: 'root'
})
export class PokemonsService {
  private readonly baseUrl = '/api/pokemons';

  constructor(private readonly http: HttpClient) {}

  obtenerPokemons(limit: number, offset: number): Observable<PaginaPokemons> {
    let params = new HttpParams()
      .set('limit', String(limit))
      .set('offset', String(offset));

    return this.http.get<PaginaPokemons>(this.baseUrl, { params });
  }

  buscarPorNombre(nombre: string): Observable<PokemonResumen> {
    const params = new HttpParams().set('nombre', nombre.trim().toLowerCase());
    return this.http.get<PokemonResumen>(`${this.baseUrl}/buscar`, { params });
  }
}
