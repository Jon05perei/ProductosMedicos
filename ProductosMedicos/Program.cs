using Microsoft.EntityFrameworkCore;
using ProductosMedicos.BLL;
using ProductosMedicos.BLL.Services.Categoria;
using ProductosMedicos.DAL.Data;
using ProductosMedicos.DAL.Repositorios.Generico;
using ProductosMedicos.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddControllersWithViews();

// Registro del DbContext de EF Core (SQLite). La cadena de conexión está en appsettings.json.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Inyección de dependencias ----

// Repositorio genérico (genérico abierto): sirve para cualquier entidad, incluida Categoria y (luego) Producto.
builder.Services.AddScoped(typeof(IRepositorioGenerico<>), typeof(RepositorioGenerico<>));

// Servicios de negocio
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();
// NOTA (parte "CRUD Productos"): registrar aquí el servicio de productos:
// builder.Services.AddScoped<IProductoServicio, ProductoServicio>();

// Servicios de terceros
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

var app = builder.Build();

// Configuración del pipeline de HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ---- Middlewares ----
// Manejador global de excepciones (captura cualquier error no controlado y responde en JSON).
app.UseMiddleware<MiddlewareGlobalExceptionHandler>();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
