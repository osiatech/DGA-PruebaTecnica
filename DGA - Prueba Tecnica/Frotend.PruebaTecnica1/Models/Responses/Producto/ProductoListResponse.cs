

namespace Frotend.PruebaTecnica1.Models.Responses.Producto
{
    public class ProductoListResponse
    {
        public ProductoListResponse()
        {
            this.Success = true;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public List<ProductoViewResult> Data { get; set; }
    }

    public class ProductoViewResult
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}