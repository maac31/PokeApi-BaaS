import { Routes } from '@angular/router';
import { PokemonsListaComponent } from './pages/pokemons-lista/pokemons-lista.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'pokemons' },
  { path: 'pokemons', component: PokemonsListaComponent },
  { path: '**', redirectTo: 'pokemons' }
];
