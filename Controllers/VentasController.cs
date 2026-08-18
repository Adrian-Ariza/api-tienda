using API_TIENDA.DTOs;
using API_TIENDA.Interfaces;
using API_TIENDA.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_TIENDA.Controllers
{
    [ApiController]
    [Route("ventas")]
    public class VentasController : Controller
    {
        private readonly IGetByIds<Venta> _context;

        public VentasController(IGetByIds<Venta> context)
        {
            _context = context;
        }
        [HttpGet]
        [Route("all-ventas")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetallForUsers()
        {
            try
            {
            var ventas = await _context.GetallForUser();
            return Ok(ventas);
            }
            catch (Exception ex)
            {
               return BadRequest(ex.Message);
            }
            

        }

        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetallVentas()
        {
            try
            {
                var ventas = await _context.Getall();
                return Ok(ventas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpGet]
        [Route("id:{Id}")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetById(int Id)
        {
            try
            {
            var venta = await _context.GetById(Id);
                if
                    (venta == null)
                {
                    return Content($"no se encuentra el id:{Id}");
                }

                return Ok(venta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpGet]
        [Route("user/id:{Id}")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetByUserId(int Id)
        {
            try
            {
            var venta = await _context.GetByUserId(Id);
            if
                (venta == null)
            {
                return Content($"no se encuentra el user id:{Id}");
            }

            return Ok(venta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpGet]
        [Route("product/id:{Id}")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetByProductId(int Id)
        {
            try
            {
            var venta = await _context.GetByProductId(Id);
            if
                (venta == null)
            {
                return Content($"no se encuentra el product id:{Id}");
            }

            return Ok(venta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }
        [HttpPost]
        [Route("crear-venta")]
        public async Task<ActionResult<Usuario>> IngresaVenta(VentaDTO venta)
        {
            try
            {
                var ventanew = _context.VentaDTOtoVenta(venta);
                await _context.CrearRegistro(ventanew);
                return Ok("Se creo la venta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            

        }
        [HttpPut]
        [Route("actualizar-venta")]
        public async Task<ActionResult<Usuario>> ActualizarVenta(VentaDTO venta)
        {
            try
            {
                if (await _context.GetById(venta.IdVenta) == null)
                {
                    return Content("no se encuentra el usuario");
                }
                var ventanew = _context.VentaDTOtoVenta(venta);
                await _context.Update(ventanew);
                return Content("se actualizo la venta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
           
        }
        [HttpDelete]
        [Route("borrar-for-users")]
        public async Task<ActionResult<Usuario>> BorrarForUsers(int id)
        {
            try
            {
                if(await _context.GetById(id) == null)
                {

                    return Content("no se encontro la venta");
                }
                await _context.DeleteForUsers(id);
                return Content("se borrola venta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpDelete]
        [Route("borrar-venta")]
        public async Task<ActionResult<Usuario>> BorrarVenta(int id)
        {
            try
            {
                if (await _context.GetById(id) == null)
                {

                    return Content("no se encontro la venta");
                }
                await _context.Delete(id);
                return Content("se borrola venta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
          
        }

    }
}
