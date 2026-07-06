using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductosMedicos.BLL.Dtos;

namespace ProductosMedicos.BLL.Services.Categoria
{
    public interface ICategoriaServicio
    {
        Task<Respuesta<List<CategoriaDto>>> GetCategorias();
        Task<Respuesta<CategoriaDto?>> GetCategoriaById(int id);
        Task<Respuesta<CategoriaDto>> CreateCategoria(CategoriaDto categoria);
        Task<Respuesta<CategoriaDto>> UpdateCategoria(CategoriaDto categoria);
        Task<Respuesta<CategoriaDto>> DeleteCategoria(int id);
    }
}
