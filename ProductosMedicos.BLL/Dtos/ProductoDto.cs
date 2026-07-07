using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductosMedicos.BLL.Dtos
{
    public class ProductoDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        public int Fkcategoria { get; set; }

        
        public string? NombreCategoria { get; set; }
    }
}