using System;
using System.Collections.Generic;

namespace ProductosMedicos.DAL.Entidades;

public partial class Categoria
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    // Navegación inversa: una categoría agrupa muchos productos.
    // Es la contraparte de "FkcategoriaNavigation" en Producto.
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}