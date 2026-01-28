# Explorador BaaS — PokeAPI 

Proyecto para demostrar consumo de una API externa distinta (PokeAPI) usando un backend intermedio obligatorio, manejo de estados en UI, y persistencia en MySQL.

## Requisitos
- .NET SDK 8
- Node 24 LTS + npm
- MySQL 8.x

## Estructura 
- `/backend`  -> solución .NET (ASP.NET Core)
- `/frontend` -> Angular
- `/scripts`  -> SQL (creación de esquema y tablas)

---

# Backend (ASP.NET Core)

## Arquitectura por capas
- **ExploradorBaasPokeApi.Api**: Controllers, Swagger, middleware de errores, DI.
- **ExploradorBaasPokeApi.Aplicacion**: DTOs, contratos (interfaces), excepciones.
- **ExploradorBaasPokeApi.Dominio**: Entidades (Pokemon).
- **ExploradorBaasPokeApi.Infraestructura**: HttpClient PokeAPI + DbContext + persistencia MySQL.

## Endpoints propios
- `GET /api/pokemons?limit=20&offset=0`
  - Listado paginado usando `limit` y `offset`.
- `GET /api/pokemons/buscar?nombre=pikachu`
  - Búsqueda por nombre.

## Base de datos (MySQL)

### Script SQL 
Ejecuta:
- `scripts/01_schema.sql`

