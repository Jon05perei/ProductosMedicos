using AutoMapper;
using ProductosMedicos.BLL.Dtos;
using ProductosMedicos.DAL.Entidades;
using ProductosMedicos.DAL.Repositorios.Generico;

namespace ProductosMedicos.BLL.Services.Producto
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly IMapper _mapper;
        private readonly IRepositorioGenerico<DAL.Entidades.Producto> _repositorioProducto;
        private readonly IRepositorioGenerico<DAL.Entidades.Categoria> _repositorioCategoria;

        public ProductoServicio(
            IMapper mapper,
            IRepositorioGenerico<DAL.Entidades.Producto> repositorioProducto,
            IRepositorioGenerico<DAL.Entidades.Categoria> repositorioCategoria)
        {
            _mapper = mapper;
            _repositorioProducto = repositorioProducto;
            _repositorioCategoria = repositorioCategoria;
        }

        public async Task<Respuesta<List<ProductoDto>>> GetProductos()
        {
            var respuesta = new Respuesta<List<ProductoDto>>();

            // Incluimos la Categoría relacionada para evitar N+1 queries.
            var lista = await _repositorioProducto.ObtenerTodosAsync(
                asNoTracking: true,
                includes: p => p.FkcategoriaNavigation!);

            respuesta.Dato = _mapper.Map<List<ProductoDto>>(lista);
            return respuesta;
        }

        public async Task<Respuesta<ProductoDto?>> GetProductoById(int id)
        {
            var respuesta = new Respuesta<ProductoDto?>();

            var entidad = await _repositorioProducto.ObtenerPorIdAsync(
                id,
                asNoTracking: true,
                includes: p => p.FkcategoriaNavigation!);

            if (entidad == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Producto no encontrado";
                respuesta.codigo = 404;
                respuesta.Dato = null;
                return respuesta;
            }

            respuesta.Dato = _mapper.Map<ProductoDto>(entidad);
            return respuesta;
        }

        public async Task<Respuesta<ProductoDto>> CreateProducto(ProductoDto producto)
        {
            var respuesta = new Respuesta<ProductoDto>();

            // Regla de negocio: la categoría seleccionada debe existir.
            var categoria = await _repositorioCategoria.ObtenerPorIdAsync(producto.Fkcategoria);
            if (categoria == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "La categoría seleccionada no existe";
                respuesta.codigo = 400;
                return respuesta;
            }

            // Regla de negocio: no permitir dos productos con el mismo nombre.
            var existente = await _repositorioProducto.BuscarAsync(
                p => p.Nombre.ToLower() == producto.Nombre.ToLower());
            if (existente != null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Ya existe un producto con ese nombre";
                respuesta.codigo = 400;
                return respuesta;
            }

            var entidad = _mapper.Map<DAL.Entidades.Producto>(producto);
            _repositorioProducto.AgregarAsync(entidad);

            if (!await _repositorioProducto.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo crear el producto";
                respuesta.codigo = 500;
                return respuesta;
            }

            respuesta.Dato = producto;
            return respuesta;
        }

        public async Task<Respuesta<ProductoDto>> UpdateProducto(ProductoDto producto)
        {
            var respuesta = new Respuesta<ProductoDto>();

            var entidad = await _repositorioProducto.ObtenerPorIdAsync(
                producto.Id!.Value, asNoTracking: false);
            if (entidad == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Producto no encontrado";
                respuesta.codigo = 404;
                return respuesta;
            }

            // Regla de negocio: la categoría seleccionada debe existir.
            var categoria = await _repositorioCategoria.ObtenerPorIdAsync(producto.Fkcategoria);
            if (categoria == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "La categoría seleccionada no existe";
                respuesta.codigo = 400;
                return respuesta;
            }

            // Regla de negocio: nombre único (excluyendo al propio producto que se edita).
            var duplicado = await _repositorioProducto.BuscarAsync(
                p => p.Nombre.ToLower() == producto.Nombre.ToLower() && p.Id != producto.Id);
            if (duplicado != null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Ya existe otro producto con ese nombre";
                respuesta.codigo = 400;
                return respuesta;
            }

            entidad.Nombre = producto.Nombre;
            entidad.Precio = producto.Precio;
            entidad.Fkcategoria = producto.Fkcategoria;
            _repositorioProducto.ActualizarAsync(entidad);

            if (!await _repositorioProducto.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo actualizar el producto";
                respuesta.codigo = 500;
                return respuesta;
            }

            respuesta.Dato = producto;
            return respuesta;
        }

        public async Task<Respuesta<ProductoDto>> DeleteProducto(int id)
        {
            var respuesta = new Respuesta<ProductoDto>();
            _repositorioProducto.EliminarAsync(id);

            if (!await _repositorioProducto.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo eliminar el producto";
                respuesta.codigo = 404;
            }

            return respuesta;
        }
    }
}