import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PokemonsLista } from './pokemons-lista';

describe('PokemonsLista', () => {
  let component: PokemonsLista;
  let fixture: ComponentFixture<PokemonsLista>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PokemonsLista]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PokemonsLista);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
