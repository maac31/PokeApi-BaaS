export interface PokemonResumen {
  id: number;
  nombre: string;
}

export interface PaginaPokemons {
  totalRegistros: number;
  limit: number;
  offset: number;
  siguienteOffset: number | null;
  anteriorOffset: number | null;
  resultados: PokemonResumen[];
}
