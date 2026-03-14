# ProvaTecnica

API REST desenvolupada amb .NET 10, seguint els principis de Clean Architecture.

## Raonament previ

### Enfocament del problema

En llegir l'enunciat, vaig identificar dos reptes principals:

El primer és la **doble persistència**: l'aplicació ha de funcionar tant amb fitxers al sistema de fitxers (`FS`) com amb base de dades (`DB`), canviant únicament un paràmetre de configuració. Això em va portar directament al patró **Repository** combinat amb el **Principi d'Inversió de Dependències**: les capes superiors (controladors, serveis) no saben mai quin backend és actiu, només interactuen amb interfícies del domini. El canvi de persistència es resol íntegrament a la capa d'infraestructura, sense tocar res més.

El segon és l'**arquitectura per capes**: l'enunciat descriu tres entitats amb relacions entre elles (`HotelBooking` referencia `Hotel` i `Client`), cosa que requereix una separació clara de responsabilitats per evitar que la lògica de negoci es barregi amb la persistència o la presentació.

### Arquitectura escollida

He optat per una **Clean Architecture** de quatre capes, que és com estic acostumat a treballar:

```
ProvaTecnica.Api             Capa HTTP — controladors, middleware, configuració DI
ProvaTecnica.Application     Lògica de negoci — serveis, DTOs, validadors, interfícies
ProvaTecnica.Domain          Nucli — entitats, contractes de repositori, model de configuració
ProvaTecnica.Infrastructure  Persistència — implementacions FS i SQLite
```

`Domain` no depèn de res. `Infrastructure` i `Api` depenen cap al `Domain`, mai a l'inrevés. Això garanteix que substituir SQLite per una altra base de dades no requereixi cap canvi fora d'`Infrastructure`.

### Decisions tècniques clau

- **`FileSystemRepositoryBase<T>`**: classe base genèrica que implementa tota la lògica d'FS de l'enunciat (creació de directoris, fitxer `_metadata.json` amb `TOTAL_REGISTRIES` i `LAST_INDEX`, un fitxer JSON per registre). Les classes concretes (`FsHotelRepository`, etc.) només declaren el nom de la carpeta i com llegir/escriure l'`Id`. Compleix el principi DRY i afegir una entitat nova és trivial.

- **`EfRepositoryBase<T>`**: mateixa idea per a EF Core. Les classes concretes són buides en aquest cas.

- **`CancellationToken` a totes les capes**: propagat des del controlador fins al repositori perquè, si un client es desconnecta a mig request, l'operació es pugui cancel·lar i no es malbaratin recursos del servidor. ASP.NET injecta automàticament el token del request quan és un paràmetre d'una acció de controlador.

---

## El projecte

### Posada en marxa

**Requisits:** .NET 10 SDK

```bash
dotnet restore
dotnet run --project ProvaTecnica.Api
```

Scalar s'obre automàticament al navegador predeterminat en mode Development.

### Configuració

Edita `ProvaTecnica.Api/appsettings.json`:

```json
{
  "AppSettings": {
    "DataType": "FS",
    "FsFolder": "data"
  }
}
```

| Clau | Valors | Descripció |
|---|---|---|
| `DataType` | `FS` / `DB` | `FS` = fitxers JSON. `DB` = SQLite via EF Core. |
| `FsFolder` | qualsevol ruta | Carpeta base per als subdirectoris d'entitats. |

### Interfície d'usuari

La interfície d'usuari és **Scalar**, un explorador d'APIs interactiu disponible a `/scalar/v1` en mode Development. S'obre automàticament en arrencar l'aplicació.

L'he escollit per damunt d'un frontend personalitzat a causa del límit de 4 hores, per dedicar més temps a l'arquitectura i al testing.

### Endpoints

**Hotels**
| Mètode | Ruta | Descripció |
|---|---|---|
| GET | /api/hotels | Llista tots |
| GET | /api/hotels/{id} | Obté per id |
| POST | /api/hotels | Crea |
| PUT | /api/hotels/{id} | Modifica |
| DELETE | /api/hotels/{id} | Elimina |

**Clients**
| Mètode | Ruta | Descripció |
|---|---|---|
| GET | /api/clients | Llista tots |
| GET | /api/clients/{id} | Obté per id |
| POST | /api/clients | Crea |
| PUT | /api/clients/{id} | Modifica |
| DELETE | /api/clients/{id} | Elimina |

**HotelBookings**
| Mètode | Ruta | Descripció |
|---|---|---|
| GET | /api/hotelbookings | Llista tots |
| GET | /api/hotelbookings/{id} | Obté per id |
| POST | /api/hotelbookings | Crea |
| PUT | /api/hotelbookings/{id} | Modifica |
| DELETE | /api/hotelbookings/{id} | Elimina |

### Tests

El projecte inclou quatre projectes de test:

| Projecte | Què prova |
|---|---|
| `ProvaTecnica.Api.Tests` | Controladors en aïllament — serveis mocats, verifica tipus de resultat HTTP |
| `ProvaTecnica.Application.Tests` | Serveis amb repositoris mocats + tests de validadors |
| `ProvaTecnica.Infrastructure.Tests` | Repositoris FS contra una carpeta temporal real |
| `ProvaTecnica.IntegrationTests` | Pipeline complet via `WebApplicationFactory` + carpeta FS aïllada per test |

```bash
dotnet test
```

---

## Ús de la IA

Durant el desenvolupament d'aquesta prova tècnica he fet servir IA (Claude d'Anthropic) com a eina de suport, principalment en dues àrees:

**Tests** — La part on la IA ha tingut més pes. Generar tests és una tasca repetitiva i amb patrons molt definits. La IA és especialment útil aquí perquè coneix bé `Moq`, `FluentAssertions` i `xUnit`, i pot generar una suite completa a partir de la signatura dels mètodes. Això ha permès cobrir les quatre capes de test (Api, Application, Infrastructure i Integració) sense dedicar-hi una part desproporcionada del temps disponible.

**README** — La IA ha fet una revisió del que jo he deixat escrit per donar-li un millor format.

**Què he fet jo** — L'arquitectura, les decisions de disseny, la lògica de negoci i tots els ajustos concrets al llarg del desenvolupament.

---

## Millores amb més temps

### Interfície d'usuari amb Angular

La millora més visible seria substituir Scalar per un **frontend Angular** complet.

### Altres millores tècniques

1. **Migracions EF Core** en lloc de `EnsureCreated()` — permet evolucionar l'esquema sense perdre dades en actualitzar l'aplicació.

2. **Paginació** als endpoints de llista (`?page=1&pageSize=20`) — l'enumeració actual de tots els fitxers FS no escala quan hi ha milers de registres.

3. **Seguretat de concurrència en FS** — dos `POST` simultanis podrien corrompre `_metadata.json`. Un `SemaphoreSlim` per carpeta d'entitat ho resoldria.

4. **Validació d'`appsettings` en arrencar** — fallar ràpid amb un missatge clar si `DataType=FS` però `FsFolder` és buit, en lloc de descobrir-ho en el primer request.

5. **Logging estructurat amb Serilog** — escriure logs a fitxer rotatiu a més de la consola.