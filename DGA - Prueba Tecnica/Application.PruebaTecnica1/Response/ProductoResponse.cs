

using Application.PruebaTecnica1.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.Response
{
    public class ProductoResponse : ServiceResult
    {
        [Key]
        public int IdProducto { get; set; }
    }
}