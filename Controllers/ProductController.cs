using API_TIENDA.Interfaces;
using API_TIENDA.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_TIENDA.Controllers
{
    [ApiController]
    [Route("Product")]
    public class ProductController : Controller
    {
        private readonly IGetbyName<Producto> _contex;

        public ProductController(IGetbyName<Producto> contex)
        {
            _contex = contex;
        }

    }
}
