

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.DTOs.Producto;
using Frotend.PruebaTecnica1.Models.Responses.Base;
using Frotend.PruebaTecnica1.Models.Responses.Cliente;
using Frotend.PruebaTecnica1.Models.Responses.Producto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Frotend.PruebaTecnica1.Controllers.Cliente
{
    public class ProductoHttpClientController : Controller
    {
        private readonly IProductoService productoService;
        HttpClientHandler httpClientHandler = new HttpClientHandler();


        public ProductoHttpClientController(IProductoService productoService)
        {
            this.productoService = productoService;
        }


        // GET: ProductoHttpClientController
        public ActionResult Index()
        {
            ProductoListResponse productoListResponse = new ProductoListResponse();

            using (var httpClient = new HttpClient(this.httpClientHandler)) //HttpClient nos permite hacer llamadas a servicios Http, por ejemplo al servicio RESTful. Aca utilizamos using debido a que cuando hagamos una peticion (request) el objeto de HttpClient (httpClient) no se quede en memoria, sino que cuando hagamos la operacion (request) se destruya el objeto. ¿PERO POR QUE? -Situacion: imaginemos que tenemos una app, y nuestra app esta siendo utilizada por 10,000 users, lo que ocurriria seria que cada vez que uno de esos user haga un request no hayan 10,000 objetos en memoria, sino que una vez el usuario haga su request y reciba un response por parte del server, el objeto se destruya. So, en C# se utiliza el keyword 'using' para lograr lo ya mencionado.
            {
                var url = "https://localhost:7104/api/Producto/GetAllProductos";


                using (var serverResponse = httpClient.GetAsync(url).Result) // '/Cliente/GetAllClientes' THIS IS THE ENDPOINT.
                {
                    if (serverResponse.IsSuccessStatusCode)
                    {
                        string apiResponse = serverResponse.Content.ReadAsStringAsync().Result;
                        productoListResponse = JsonConvert.DeserializeObject<ProductoListResponse>(apiResponse); // DeserializeObject: Esto lo que hace es que convierte el Json que llega aca a la clase que recibe DeserializeObject


                        if(productoListResponse.Success)
                        {
                            ViewBag.Message = productoListResponse.Message;
                            return View(productoListResponse.Data);
                        }
                        else
                        {
                            productoListResponse.Success = false;
                            productoListResponse.Message = "Error al conectarse a la API";
                            ViewBag.Message = productoListResponse.Message; // ViewBag es una propieda dinamica, a esta se le agrega las propiedades que necesitamos
                            return View(new List<ProductoDtoGetAll>());
                        }
                    }
                }
                return View(productoListResponse.Data);
            }
        }


        // Get: ProductoHttpClientController/Details/2
        public ActionResult Details(int id)
        {
            ProductoDetailsResponse productoDetailsResponse = new ProductoDetailsResponse();


            using (var httpClient = new HttpClient(this.httpClientHandler))
            {
                var url = $"https://localhost:7104/api/Producto/GetProductoById?id={id}";


                using (var serverResponse = httpClient.GetAsync(url).Result)
                {
                    if (serverResponse.IsSuccessStatusCode)
                    {
                        string apiResponse = serverResponse.Content.ReadAsStringAsync().Result;
                        productoDetailsResponse = JsonConvert.DeserializeObject<ProductoDetailsResponse>(apiResponse);

                        if (productoDetailsResponse.Success)
                        {
                            ViewBag.Message = productoDetailsResponse.Message;
                            return View(productoDetailsResponse.Data);
                        }
                    }
                    else
                    {
                        productoDetailsResponse.Message = "Error al Conectarse a la API";
                        ViewBag.Message = productoDetailsResponse.Message;
                        return View();
                    }
                }
            }
            return View(productoDetailsResponse.Data);
        }


        // GET: ProductoHttpClienteController/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: ProductoHttpClienteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductoDtoSave productoDtoSave)
        {
            BaseResponse baseResponse = new BaseResponse();

            try
            {
                using (var httpClient = new HttpClient(this.httpClientHandler))
                {
                    var url = "https://localhost:7104/api/Producto/SaveProducto";

                    StringContent stringContent = new StringContent(JsonConvert.SerializeObject(productoDtoSave), System.Text.Encoding.UTF8, "application/json");


                    using (var serverResponse = httpClient.PostAsync(url, stringContent).Result)
                    {
                        if (serverResponse.IsSuccessStatusCode)
                        {
                            string apiResponse = serverResponse.Content.ReadAsStringAsync().Result;
                            baseResponse = JsonConvert.DeserializeObject<BaseResponse>(apiResponse);


                            if (baseResponse.Success)
                            {
                                ViewBag.Message = baseResponse.Message;
                                return RedirectToAction(nameof(Index));
                            }
                            else
                            {
                                baseResponse.Success = false;
                                baseResponse.Message = "Error al conectarse a la API";
                                ViewBag.Message = baseResponse.Message;
                                return View();
                            }
                        }
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exception)
            {
                ViewBag.Message = baseResponse.Message;
                return View();
            }
        }


        // GET: ProductoHttpController/Edit/2
        public ActionResult Edit(int id)
        {
            ProductoDetailsResponse productoDetailsResponse = new ProductoDetailsResponse();


            using (var httpClient = new HttpClient(this.httpClientHandler))
            {
                var url = $"https://localhost:7104/api/Producto/GetProductoById?id={id}";

                using (var serverResponse = httpClient.GetAsync(url).Result)
                {
                    if (serverResponse.IsSuccessStatusCode)
                    {
                        string apiResponse = serverResponse.Content.ReadAsStringAsync().Result;
                        productoDetailsResponse = JsonConvert.DeserializeObject<ProductoDetailsResponse>(apiResponse);


                        if (productoDetailsResponse.Success)
                        {
                            ViewBag.Message = productoDetailsResponse.Message;
                            return View(productoDetailsResponse.Data);
                        }
                    }
                    else
                    {
                        productoDetailsResponse.Success = false;
                        productoDetailsResponse.Message = "Error al conectarse a la API";
                        ViewBag.Message = productoDetailsResponse.Message;
                        return View();
                    }
                }
            }
            return View(productoDetailsResponse.Data);
        }


        // POST: ProductoHttpClientController
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductoDtoUpdate productoDtoUpdate)
        {
            BaseResponse baseResponse = new BaseResponse();

            try
            {
                using (var httpClient = new HttpClient(this.httpClientHandler))
                {
                    var url = "https://localhost:7104/api/Producto/UpdateProducto";


                    StringContent stringContent = new StringContent(JsonConvert.SerializeObject(productoDtoUpdate), System.Text.Encoding.UTF8, "application/json");


                    using(var serverResponse = httpClient.PutAsync(url, stringContent).Result)
                    {
                        if(serverResponse.IsSuccessStatusCode)
                        {
                            string apiResponse = serverResponse.Content.ReadAsStringAsync().Result;
                            baseResponse = JsonConvert.DeserializeObject<BaseResponse>(apiResponse);


                            if(baseResponse.Success)
                            {
                                ViewBag.Message = baseResponse.Message;
                                return RedirectToAction(nameof(Index));
                            }
                        }
                        else
                        {
                            baseResponse.Success = false;
                            baseResponse.Message = "Error al conectarse a la API";
                            ViewBag.Message = baseResponse.Message;
                        }
                    }

                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Message = baseResponse.Message;
                return View();
            }
        }
    }
}