# Práctica II — Base + Arquitectura (con esqueleto de CRUD Categorías)

Sistema de **productos médicos** con arquitectura por capas (ASP.NET Core MVC + EF Core + SQLite).
Este entregable contiene **dos cosas**:

1. **Base + arquitectura — COMPLETA y funcional.** Es el cimiento sobre el que trabajan las
   otras dos partes del equipo.
2. **CRUD Categorías — ESQUELETO (sin lógica).** Las clases y su estructura están creadas y
   conectadas a la base; falta que el compañero encargado implemente los cuerpos (marcados con `TODO`).

---

## 1. Arquitectura (3 capas)

```
ProductosMedicos.slnx
├─ ProductosMedicos.DAL   → Acceso a datos (EF Core + SQLite)
├─ ProductosMedicos.BLL   → Lógica de negocio (servicios, DTOs, AutoMapper)
└─ ProductosMedicos       → Presentación (MVC: controladores, vistas, wwwroot)
```

Flujo: **Vista/JS → Controlador → Servicio (BLL) → Repositorio genérico (DAL) → SQLite**,
usando DTOs entre capas y AutoMapper para el mapeo entidad ⇄ DTO.

---

## 2. Qué está IMPLEMENTADO (la base)

Capa de datos (DAL):
- **Repositorio genérico** `IRepositorioGenerico<T>` / `RepositorioGenerico<T>` — CRUD reutilizable
  con `IQueryable`, `AsNoTracking` e `includes` opcionales. Sirve para cualquier entidad.
- **`ApplicationDbContext`** configurado (SQLite) con el `DbSet<Categoria>` y su mapeo.
- **Base SQLite** `ProductosMedicos.db` incluida, con la tabla `Categoria` y datos de ejemplo.

Capa de negocio (BLL):
- **`Respuesta<T>`** — envoltura estándar de respuesta (esCorrecto, mensaje, Dato, codigo).
- **`MapeoClases`** — perfil base de AutoMapper con el mapeo de `Categoria`.

Capa de presentación (Web):
- **`Program.cs`** — inyección de dependencias lista: `DbContext` (SQLite), repositorio genérico
  (genérico abierto), servicio de categorías y AutoMapper.
- **Manejador global de excepciones** `MiddlewareGlobalExceptionHandler` + `ExceptionResponse`
  (captura errores no controlados y responde en JSON).
- **Layout y navegación**, vistas base (Inicio, Error), `wwwroot` con Bootstrap, jQuery,
  DataTables y SweetAlert (vía CDN), y `site.css` / `site.js`.

> La base **compila y corre por sí sola**. Al entrar a `/Categoria`, las acciones aún lanzan
> `NotImplementedException` (esqueleto) — que además el manejador global convierte en una
> respuesta 501 controlada. Eso confirma que el pipeline funciona de punta a punta.

---

## 3. Qué es ESQUELETO — CRUD Categorías (para el compañero encargado)

Se entregan estas piezas ya **creadas y conectadas**. Lo que falta es rellenar los `TODO`.

| Archivo | Estado |
|---------|--------|
| `DAL/Entidades/Categoria.cs` | **Completo** (estructura de la entidad) |
| `BLL/Dtos/CategoriaDto.cs` | **Completo** (contrato de datos + validaciones) |
| `BLL/Services/Categoria/ICategoriaServicio.cs` | **Completo** (el contrato / firmas) |
| `BLL/Services/Categoria/CategoriaServicio.cs` | **Esqueleto** — implementar los 5 métodos (TODO) |
| `Controllers/CategoriaController.cs` | **Esqueleto** — implementar las acciones (TODO) |
| `Views/Categoria/Index.cshtml` | **Esqueleto** — armar tabla + modales (TODO) |
| `Views/Categoria/_Crear.cshtml` | **Esqueleto** — armar formulario del modal (TODO) |
| `Views/Categoria/_Editar.cshtml` | **Esqueleto** — armar formulario del modal (TODO) |
| `wwwroot/js/categoria.js` | **Esqueleto** — implementar los métodos del módulo (TODO) |
| `wwwroot/css/categoria.css` | **Completo** (estilos listos para usar) |

El servicio ya tiene inyectados `IMapper` y `IRepositorioGenerico<Categoria>`, así que solo hay
que escribir la lógica de cada operación (Get, GetById, Create, Update, Delete) siguiendo el
patrón `Respuesta<T>`.

---

## 4. Qué le toca a la tercera parte — CRUD Productos

Esta parte **no está incluida** (es de otro compañero). Para integrarla sobre esta base:

1. **Entidad** `DAL/Entidades/Producto.cs` con su llave foránea `Fkcategoria` y navegación
   `FkcategoriaNavigation` hacia `Categoria`.
2. En `Categoria.cs`, **descomentar** la navegación inversa `ICollection<Producto> Productos`.
3. En `ApplicationDbContext.cs`, **agregar** `DbSet<Producto>` y configurar la **relación**
   (FK) en `OnModelCreating` (hay una nota con el ejemplo exacto).
4. `BLL`: `ProductoDto`, `IProductoServicio` + `ProductoServicio`, y el **mapeo** en `MapeoClases`
   (hay una nota con el ejemplo).
5. `Web`: `ProductoController` (que carga las categorías para el **combo box**), las vistas con
   el combo de categoría, `producto.js`, y **descomentar** el enlace "Productos" del `_Layout`.
6. Registrar `IProductoServicio` en `Program.cs` (hay una nota).
7. Crear la tabla `Producto` en la base (migración o SQL).

Todos los puntos de enganche están señalados en el código con comentarios `// NOTA (parte "CRUD Productos")`.

---

## 5. Cómo ejecutar

Requisitos: **.NET 10 SDK**.

```bash
dotnet restore
dotnet build
dotnet run --project ProductosMedicos
```

- La base de datos `ProductosMedicos.db` ya viene incluida en `ProductosMedicos.DAL/`.
- La cadena de conexión (en `appsettings.json`) usa una **ruta relativa**:
  `Data Source=../ProductosMedicos.DAL/ProductosMedicos.db`. Si al ejecutar no
  encuentra la base, ajústala a la ruta de tu equipo.
- Alternativa con migraciones EF Core (si prefieren generar el esquema):
  `dotnet ef migrations add InitialCreate` y `dotnet ef database update`.
```
```
