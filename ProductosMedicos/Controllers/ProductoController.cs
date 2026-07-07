using Microsoft.AspNetCore.Mvc;
using ProductosMedicos.BLL.Dtos;
using ProductosMedicos.BLL.Services.Categoria;
using ProductosMedicos.BLL.Services.Producto;

namespace ProductosMedicos.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoServicio _productoServicio;
        private readonly ICategoriaServicio _categoriaServicio;

        public ProductoController(
            IProductoServicio productoServicio,
            ICategoriaServicio categoriaServicio)
        {
            _productoServicio = productoServicio;
            _categoriaServicio = categoriaServicio;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetProductos()
        {
            var respuesta = await _productoServicio.GetProductos();
            return Json(respuesta);
        }

        public async Task<IActionResult> GetProductoById(int id)
        {
            var respuesta = await _productoServicio.GetProductoById(id);
            return Json(respuesta);
        }

        // Endpoint auxiliar para poblar el combo box de categorías
        // en los formularios de crear/editar producto.
        public async Task<IActionResult> GetCategoriasParaCombo()
        {
            var respuesta = await _categoriaServicio.GetCategorias();
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProducto(ProductoDto producto)
        {
            var respuesta = await _productoServicio.CreateProducto(producto);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProducto(ProductoDto producto)
        {
            var respuesta = await _productoServicio.UpdateProducto(producto);
            return Json(respuesta);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var respuesta = await _productoServicio.DeleteProducto(id);
            return Json(respuesta);
        }
    }
}