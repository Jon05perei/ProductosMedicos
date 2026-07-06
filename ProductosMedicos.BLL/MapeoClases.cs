using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductosMedicos.BLL
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            // Mapeo entre la entidad Categoria y su DTO (ida y vuelta).
            CreateMap<DAL.Entidades.Categoria, Dtos.CategoriaDto>().ReverseMap();

            // NOTA (parte "CRUD Productos"): agregar aquí el mapeo de Producto, por ejemplo:
            // CreateMap<DAL.Entidades.Producto, Dtos.ProductoDto>()
            //     .ForMember(dest => dest.Categoria, opt => opt.MapFrom(src => src.FkcategoriaNavigation))
            //     .ReverseMap()
            //     .ForMember(dest => dest.Fkcategoria, opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Id : src.Fkcategoria));
        }
    }
}
