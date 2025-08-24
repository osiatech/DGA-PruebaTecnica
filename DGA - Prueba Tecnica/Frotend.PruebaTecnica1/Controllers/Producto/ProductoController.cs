

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Producto;
using Microsoft.AspNetCore.Mvc;

namespace Frotend.PruebaTecnica1.Controllers.Producto
{
    public class ProductoController : Controller
    {
        private readonly IProductoService productoService;

        public ProductoController(IProductoService productoService)
        {
            this.productoService = productoService;
        }


        // Get: ProductoController
        public ActionResult Index()
        {
            var serviceResult = productoService.GetAll();

            if (!serviceResult.Success)
            {
                ViewBag.Messages = serviceResult.Message;
                return View();
            }
            else
            {
                return View(serviceResult.Data);
            }
        }


        // Get: ProductoController/Details/2
        public ActionResult Details(int id)
        {
            var serviceResult = productoService.GetById(id);

            if (!serviceResult.Success)
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
            else
            {
                return View(serviceResult.Data);
            }
        }


        // Get: ProductoController/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: ProductoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductoDtoSave productoDtoSave)
        {
            ServiceResult serviceResult = new ServiceResult();

            try
            {
                serviceResult = productoService.Save(productoDtoSave);

                if (!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }


        // GET: ProductoController/Edit/5
        public ActionResult Edit(int id)
        {
            var serviceResult = productoService.GetById(id);

            try
            {
                if (!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }
                else
                {
                    var data = (ProductoDtoGetAll)serviceResult.Data;

                    ProductoDtoUpdate productoDtoUpdate = new ProductoDtoUpdate()
                    {
                        IdProducto = data.IdProducto,
                        Nombre = data.Nombre,
                        Descripcion = data.Descripcion,
                        Precio = data.Precio,
                        Stock = data.Stock
                    };

                    return View(productoDtoUpdate);
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }


        // POST: ProductoController/Edit2
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductoDtoUpdate productoDtoUpdate)
        {
            var serviceResult = productoService.Update(productoDtoUpdate);

            try
            {
                if (!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }
    }
}
