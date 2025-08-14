

using System.ComponentModel.DataAnnotations;

namespace Domain.DGA.Entities
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }
        public DateOnly Fecha { get; set; }
        public Cliente Cliente { get; set; }
        public List<Producto> ProductosList { get; set; }
        public double Total { get; set; }
    }
}
