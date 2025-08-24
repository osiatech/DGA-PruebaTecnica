
using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Producto;
using Domain.DGA.Entities;
using Infraestructure.PruebaTecnica1.Context;
using Infraestructure.PruebaTecnica1.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.PruebaTecnica1.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository productoRepository;
        private readonly PruebaTecnica1Context dbContext;
        private readonly ServiceResult serviceResult;
        private readonly ILogger<ProductoService> logger;
        private readonly IConfiguration configuration; 

        public ProductoService(IProductoRepository productoRepository, PruebaTecnica1Context dbContext, ServiceResult serviceResult)
        {
            this.productoRepository = productoRepository;
            this.dbContext = dbContext;
            this.serviceResult = serviceResult;
        }


        public ServiceResult Delete(ProductoDtoDelete productoDtoDelete)
        {
            try
            {
                Producto producto = new Producto()
                {
                    IdProducto = productoDtoDelete.IdProducto
                };
                this.productoRepository.Delete(producto);
                serviceResult.Data = producto;
                serviceResult.Message = "Producto Deleted Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to Delete a Producto. " +
                    $"\n Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult DeleteProductoByProductoId(int IdProducto)
        {
            try
            {
                var clienteToDelete = this.dbContext.Productos.Find(IdProducto);
                serviceResult.Data = clienteToDelete;
                var cliente = this.productoRepository.DeleteProductoByProductoId(IdProducto);
                serviceResult.Message = "El Producto Was Deleted Successfully.";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to delete a producto. Error Description: {exception.Message}";
                serviceResult.Data = null;
            }
            return serviceResult;
        }


        public ServiceResult GetAll()
        {
            try
            {
                var productos = this.productoRepository.GetEntities().Select(producto => 
                new ProductoDtoGetAll()
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Stock = producto.Stock
                });
                serviceResult.Data = productos;
                serviceResult.Message = "Get All Productos Executed Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to get all productos." +
                    $"\n Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult GetById(int id)
        {
            try
            {
                var productoToGet = this.productoRepository.GetEntity(id);

                ProductoDtoGetAll productoDtoGetAll = new ProductoDtoGetAll()
                {
                    IdProducto = productoToGet.IdProducto,
                    Nombre = productoToGet.Nombre,
                    Descripcion = productoToGet.Descripcion,
                    Precio = productoToGet.Precio,
                    Stock = productoToGet.Stock
                };
                serviceResult.Data = productoDtoGetAll;
                serviceResult.Message = "Producto Found Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to get the Producto. Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult GetProductoByProductoId(int IdProducto)
        {
            try
            {
                var productoToGet = this.productoRepository.GetProductoByProductoId(IdProducto);
                serviceResult.Data = productoToGet;
                serviceResult.Message = "Producto Found Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to get the producto: Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult Save(ProductoDtoSave productoDtoSave)
        {
            try
            {
                Producto productoToSave = new Producto()
                {
                    Nombre = productoDtoSave.Nombre,
                    Descripcion = productoDtoSave.Descripcion,
                    Precio = productoDtoSave.Precio,
                    Stock = productoDtoSave.Stock
                };
                this.productoRepository.Save(productoToSave);
                serviceResult.Data = productoToSave;
                serviceResult.Message = "Producto Saved Successfully :)";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = "Something went wrong when trying to Save a Producto." +
                    $"Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult Update(ProductoDtoUpdate productoDtoUpdate)
        {
            try
            {
                var productoFound = this.dbContext.Productos.Find(productoDtoUpdate.IdProducto);

                Producto productoToUpdate = new Producto()
                {
                    IdProducto = productoDtoUpdate.IdProducto,
                    Nombre = productoDtoUpdate.Nombre,
                    Descripcion = productoDtoUpdate.Descripcion,
                    Precio = productoDtoUpdate.Precio,
                    Stock = productoDtoUpdate.Stock
                };
                this.productoRepository.Update(productoToUpdate);
                serviceResult.Data = productoToUpdate;
                serviceResult.Message = "Producto Updated Successfully.";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = "Something went wrong when trying to update the producto. "+
                    $"Error Description: {exception.Message}";
            }
            return serviceResult;
        }
    }
}
