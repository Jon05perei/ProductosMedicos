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

        public Task<IActionResult> GetCategorias()
        {
       
            throw new NotImplementedException();
        }

        public Task<IActionResult> CreateCategoria(CategoriaDto categoria)
        {
    
            throw new NotImplementedException();
        }

        public Task<IActionResult> GetCategoriaById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IActionResult> UpdateCategoria(CategoriaDto categoria)
        {
          
            throw new NotImplementedException();
        }

        public Task<IActionResult> DeleteCategoria(int id)
        {
         
            throw new NotImplementedException();
        }
    }
}
