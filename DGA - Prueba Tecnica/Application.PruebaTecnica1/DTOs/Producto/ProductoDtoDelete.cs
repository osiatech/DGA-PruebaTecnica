

using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.DTOs.Producto
{
    public class ProductoDtoDelete
    {
        [Key]
        public int IdProducto { get; set; }
    }
}