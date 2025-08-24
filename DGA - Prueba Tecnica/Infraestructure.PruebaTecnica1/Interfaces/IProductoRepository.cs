

using Domain.DGA.Entities;
using Domain.PruebaTecnica1.Repository;

namespace Infraestructure.PruebaTecnica1.Interfaces
{
    public interface IProductoRepository : IBaseRepository<Producto>
    {
        public abstract List<Producto> GetProductoByProductoId(int IdProducto);
        public abstract int DeleteProductoByProductoId(int IdProducto);
    }
}