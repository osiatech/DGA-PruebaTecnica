

using Domain.DGA.Entities;
using Infraestructure.PruebaTecnica1.Context;
using Infraestructure.PruebaTecnica1.Core;
using Infraestructure.PruebaTecnica1.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.PruebaTecnica1.Repositories
{
    public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
    {
        private readonly PruebaTecnica1Context dbContext;


        public ProductoRepository(PruebaTecnica1Context dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }


        public int DeleteProductoByProductoId(int IdProducto)
        {
            var productoToDelete = this.dbContext.Productos.Where(producto => producto.IdProducto == IdProducto).ExecuteDelete();
            return productoToDelete;
        }


        public List<Producto> GetProductoByProductoId(int IdProducto)
        {
            var producto = this.dbContext.Productos.Where(producto => producto.IdProducto == IdProducto).ToList();
            return producto;
        }


        public override List<Producto> GetEntities()
        {
            var productos = this.dbContext.Productos.ToList();
            return productos;
        }


        public override void Save(Producto entity)
        {
            this.dbContext.Productos.Add(entity);
            dbContext.SaveChanges();
        }


        public override void Update(Producto entity)
        {
            var productoToUpdate = base.GetEntity(entity.IdProducto);
            productoToUpdate.Nombre = entity.Nombre;
            productoToUpdate.Descripcion = entity.Descripcion;
            productoToUpdate.Precio = entity.Precio;
            productoToUpdate.Stock = entity.Stock;
            dbContext.Productos.Update(productoToUpdate);
            dbContext.SaveChanges();
        }


        public override void Delete(Producto entity)
        {
            var productoToDelete = base.GetEntity(entity.IdProducto);
            productoToDelete.IdProducto = entity.IdProducto;
            this.dbContext.Productos.Remove(productoToDelete);
            this.dbContext.SaveChanges();
        }
    }
}