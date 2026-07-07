using AutoMapper;
using ProductosMedicos.BLL.Dtos;
using ProductosMedicos.DAL.Entidades;
using ProductosMedicos.DAL.Repositorios.Generico;

namespace ProductosMedicos.BLL.Services.Categoria
{
    public class CategoriaServicio : ICategoriaServicio
    {
        private readonly IMapper _mapper;
        private readonly IRepositorioGenerico<DAL.Entidades.Categoria> _repositorioGenerico;
        private readonly IRepositorioGenerico<DAL.Entidades.Producto> _repositorioProducto;

        public CategoriaServicio(
            IMapper mapper,
            IRepositorioGenerico<DAL.Entidades.Categoria> repositorioGenerico,
            IRepositorioGenerico<DAL.Entidades.Producto> repositorioProducto)
        {
            _mapper = mapper;
            _repositorioGenerico = repositorioGenerico;
            _repositorioProducto = repositorioProducto;
        }

        public async Task<Respuesta<List<CategoriaDto>>> GetCategorias()
        {
            var respuesta = new Respuesta<List<CategoriaDto>>();
            var lista = await _repositorioGenerico.ObtenerTodosAsync();
            respuesta.Dato = _mapper.Map<List<CategoriaDto>>(lista);
            return respuesta;
        }

        public async Task<Respuesta<CategoriaDto?>> GetCategoriaById(int id)
        {
            var respuesta = new Respuesta<CategoriaDto?>();
            var entidad = await _repositorioGenerico.ObtenerPorIdAsync(id);
            if (entidad == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Categoría no encontrada";
                respuesta.codigo = 404;
                respuesta.Dato = null;
                return respuesta;
            }
            respuesta.Dato = _mapper.Map<CategoriaDto>(entidad);
            return respuesta;
        }

        public async Task<Respuesta<CategoriaDto>> CreateCategoria(CategoriaDto categoria)
        {
            var respuesta = new Respuesta<CategoriaDto>();

            // nombre unico
            var existente = await _repositorioGenerico.BuscarAsync(
                c => c.Nombre.ToLower() == categoria.Nombre.ToLower());
            if (existente != null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Ya existe una categoría con ese nombre";
                respuesta.codigo = 400;
                return respuesta;
            }

            var entidad = _mapper.Map<DAL.Entidades.Categoria>(categoria);
            _repositorioGenerico.AgregarAsync(entidad);

            if (!await _repositorioGenerico.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo crear la categoría";
                respuesta.codigo = 500;
                return respuesta;
            }

            respuesta.Dato = categoria;
            return respuesta;
        }

        public async Task<Respuesta<CategoriaDto>> UpdateCategoria(CategoriaDto categoria)
        {
            var respuesta = new Respuesta<CategoriaDto>();

            var entidad = await _repositorioGenerico.ObtenerPorIdAsync(
                categoria.Id!.Value, asNoTracking: false);
            if (entidad == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Categoría no encontrada";
                respuesta.codigo = 404;
                return respuesta;
            }

            // nombre unico
            var duplicado = await _repositorioGenerico.BuscarAsync(
                c => c.Nombre.ToLower() == categoria.Nombre.ToLower() && c.Id != categoria.Id);
            if (duplicado != null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Ya existe otra categoría con ese nombre";
                respuesta.codigo = 400;
                return respuesta;
            }

            entidad.Nombre = categoria.Nombre;
            entidad.Descripcion = categoria.Descripcion;
            _repositorioGenerico.ActualizarAsync(entidad);

            if (!await _repositorioGenerico.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo actualizar la categoría";
                respuesta.codigo = 500;
                return respuesta;
            }

            respuesta.Dato = categoria;
            return respuesta;
        }

        public async Task<Respuesta<CategoriaDto>> DeleteCategoria(int id)
        {
            var respuesta = new Respuesta<CategoriaDto>();

            // Regla de negocio: no se puede eliminar una categoría que tenga
            // productos asociados. Se protege la integridad referencial y se
            // evita que SQLite lance FOREIGN KEY constraint failed.
            var tieneProductos = await _repositorioProducto.BuscarAsync(p => p.Fkcategoria == id);
            if (tieneProductos != null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se puede eliminar la categoría porque tiene productos asociados";
                respuesta.codigo = 400;
                return respuesta;
            }

            _repositorioGenerico.EliminarAsync(id);

            if (!await _repositorioGenerico.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo eliminar la categoría";
                respuesta.codigo = 404;
            }

            return respuesta;
        }
    }
}