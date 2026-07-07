using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductosMedicos.BLL.Dtos;

namespace ProductosMedicos.BLL.Services.Producto
{
    public interface IProductoServicio
    {
        Task<Respuesta<List<ProductoDto>>> GetProductos();
        Task<Respuesta<ProductoDto?>> GetProductoById(int id);
        Task<Respuesta<ProductoDto>> CreateProducto(ProductoDto producto);
        Task<Respuesta<ProductoDto>> UpdateProducto(ProductoDto producto);
        Task<Respuesta<ProductoDto>> DeleteProducto(int id);
    }
}