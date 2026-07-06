using System;
using System.Collections.Generic;

namespace ProductosMedicos.DAL.Entidades;

public partial class Categoria
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    // NOTA (parte "CRUD Productos"): al crear la entidad Producto, agregar aquí la navegación
    // inversa (una categoría agrupa muchos productos):
    // public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
