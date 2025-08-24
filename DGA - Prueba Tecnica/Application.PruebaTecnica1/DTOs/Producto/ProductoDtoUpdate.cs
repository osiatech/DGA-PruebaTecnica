

using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.DTOs.Producto
{
    public class ProductoDtoUpdate : ProductoDtoBase
    {
        [Key]
        public int IdProducto { get; set; }
    }
}