using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductosMedicos.BLL.Dtos;
using ProductosMedicos.DAL.Entidades;
using ProductosMedicos.DAL.Repositorios.Generico;

namespace ProductosMedicos.BLL.Services.Categoria
{
    // ESQUELETO: la estructura y las dependencias ya están listas.
    // Falta implementar la lógica de negocio de cada método (ver TODO).
    // Referencia de patrón: el servicio devuelve siempre un Respuesta<T>, usa AutoMapper
    // para mapear Dto <-> entidad y el repositorio genérico para persistir.
    public class CategoriaServicio : ICategoriaServicio
    {
        private readonly IMapper _mapper;
        private readonly IRepositorioGenerico<DAL.Entidades.Categoria> _repositorioGenerico;

        public CategoriaServicio(IMapper mapper, IRepositorioGenerico<DAL.Entidades.Categoria> repositorioGenerico)
        {
            _mapper = mapper;
            _repositorioGenerico = repositorioGenerico;
        }

        public Task<Respuesta<List<CategoriaDto>>> GetCategorias()
        {
            // TODO: obtener todas las categorías del repositorio, mapear a List<CategoriaDto>
            //       y devolverlas dentro de un Respuesta<List<CategoriaDto>>.
            throw new NotImplementedException();
        }

        public Task<Respuesta<CategoriaDto?>> GetCategoriaById(int id)
        {
            // TODO: buscar la categoría por id; si no existe, devolver Respuesta con esCorrecto=false
            //       y codigo 404; si existe, mapear a CategoriaDto.
            throw new NotImplementedException();
        }

        public Task<Respuesta<CategoriaDto>> CreateCategoria(CategoriaDto categoria)
        {
            // TODO: validar (categoría no nula, nombre requerido, regla de negocio de nombre único),
            //       mapear a entidad, agregar con el repositorio y guardar cambios.
            throw new NotImplementedException();
        }

        public Task<Respuesta<CategoriaDto>> UpdateCategoria(CategoriaDto categoria)
        {
            // TODO: validar, recuperar la entidad existente (con tracking), actualizar sus campos,
            //       guardar cambios y devolver el resultado.
            throw new NotImplementedException();
        }

        public Task<Respuesta<CategoriaDto>> DeleteCategoria(int id)
        {
            // TODO: eliminar la categoría por id con el repositorio y guardar cambios;
            //       si falla, devolver Respuesta con esCorrecto=false y codigo 404.
            throw new NotImplementedException();
        }
    }
}
