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

            // Mapeo Producto → ProductoDto (para lecturas)
            // NombreCategoria se llena leyendo la navegación FkcategoriaNavigation.
            CreateMap<DAL.Entidades.Producto, Dtos.ProductoDto>()
                .ForMember(dest => dest.NombreCategoria,
                           opt => opt.MapFrom(src => src.FkcategoriaNavigation != null
                                                    ? src.FkcategoriaNavigation.Nombre
                                                    : string.Empty));

            // Mapeo ProductoDto → Producto (para escrituras)
            
            CreateMap<Dtos.ProductoDto, DAL.Entidades.Producto>()
                .ForMember(dest => dest.FkcategoriaNavigation, opt => opt.Ignore());
        }
    }
}