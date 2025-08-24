

namespace Frotend.PruebaTecnica1.Models.Responses.Producto
{
    public class ProductoDetailsResponse
    {
        public ProductoDetailsResponse()
        {
            this.Success = Success;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public ProductoViewResult Data { get; set; }
    }
}
