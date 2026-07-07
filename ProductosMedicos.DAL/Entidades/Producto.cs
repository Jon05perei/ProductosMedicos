using System;
using System.Collections.Generic;

namespace ProductosMedicos.DAL.Entidades;

public partial class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int Fkcategoria { get; set; }

    // Navegación al padre: permite acceder a la categoría del producto
    // usando .Include(p => p.FkcategoriaNavigation) desde el repositorio.
    // Se usa "virtual" para permitir lazy loading si algún día se activa.
    public virtual Categoria? FkcategoriaNavigation { get; set; }
}