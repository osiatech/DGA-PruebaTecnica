

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.DTOs.Producto;
using Microsoft.AspNetCore.Mvc;

namespace API.PruebaTecnica1.Controllers.Producto
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService productoService;


        public ProductoController(IProductoService productoService) // DIP
        {
            this.productoService = productoService;
        }


        [HttpGet("GetAllProductos")]
        public IActionResult GetAllProductos()
        {
            var serviceResult = this.productoService.GetAll();
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpGet("GetProductoById")]
        public IActionResult GetProductoById(int id)
        {
            var serviceResult = this.productoService.GetById(id);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpGet("GetProductoByProductoId")]
        public IActionResult GetProductoByProductoId(int id)
        {
            var serviceResult = this.productoService.GetProductoByProductoId(id);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpPost("SaveProducto")]
        public IActionResult SaveProducto([FromBody] ProductoDtoSave productoDtoSave)
        {
            var serviceResult = productoService.Save(productoDtoSave);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpDelete("DeleteProductoByProductoId")]
        public IActionResult DeleteProductoByProductoId(int id)
        {
            var serviceResult = this.productoService.DeleteProductoByProductoId(id);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpDelete("DeleteProductoById")]
        public IActionResult DeleteProductoById(ProductoDtoDelete productoDtoDelete)
        {
            var serviceResult = productoService.Delete(productoDtoDelete);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }


        [HttpPut("UpdateProducto")]
        public IActionResult UpdateProducto([FromBody] ProductoDtoUpdate productoDtoUpdate)
        {
            var serviceResult = this.productoService.Update(productoDtoUpdate);
            if(!serviceResult.Success) { return BadRequest(serviceResult); }
            else { return Ok(serviceResult); }
        }
    }
}
