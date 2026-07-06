using Microsoft.AspNetCore.Mvc;
using ProductosMedicos.BLL.Dtos;
using ProductosMedicos.BLL.Services.Categoria;

namespace ProductosMedicos.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoriaServicio _categoriaServicio;

        public CategoriaController(ICategoriaServicio categoriaServicio)
        {
            _categoriaServicio = categoriaServicio;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetCategorias()
        {
            var respuesta = await _categoriaServicio.GetCategorias();
            return Json(respuesta);
        }

        public async Task<IActionResult> GetCategoriaById(int id)
        {
            var respuesta = await _categoriaServicio.GetCategoriaById(id);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoria(CategoriaDto categoria)
        {
            var respuesta = await _categoriaServicio.CreateCategoria(categoria);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategoria(CategoriaDto categoria)
        {
            var respuesta = await _categoriaServicio.UpdateCategoria(categoria);
            return Json(respuesta);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var respuesta = await _categoriaServicio.DeleteCategoria(id);
            return Json(respuesta);
        }
    }
}