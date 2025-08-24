

using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Producto;

namespace Application.PruebaTecnica1.Contracts
{
    public interface IProductoService : IBaseService<ProductoDtoSave, ProductoDtoUpdate, ProductoDtoDelete>
    {
        public abstract ServiceResult GetProductoByProductoId(int IdProducto);
        public abstract ServiceResult DeleteProductoByProductoId(int IdProducto);
    }
}