using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductosMedicos.BLL.Dtos
{
    public class CategoriaDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es requerida")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
