using API_TIENDA.Interfaces;
using API_TIENDA.interfaz;
using API_TIENDA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_TIENDA.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : Controller
    {
        private readonly IGetbyName<Usuario> _context;
        public UserController(IGetbyName<Usuario> context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("all-user")]
         public async Task<ActionResult<IEnumerable<Usuario>>> GetallForUsers()
         {
            try
            {
                var usuarios = await _context.GetallForUser();
                return Ok(usuarios);
            }
            catch (Exception ex) { 
                return BadRequest(ex.Message);
            }
           
            
       }

        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetallUser()
        {
            try {
                var usuarios = await _context.Getall();
                return Ok(usuarios);
            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }
            
        }


        [HttpGet]
        [Route("id:{Id}")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetById(int Id)
        {
            try {
                var user = await _context.GetById(Id);
                if (user == null)
                {
                    return Content($"no se encuentra el id:{Id}");
                }
                return Ok(user);
            } catch (Exception ex){
                return BadRequest(ex.Message); }
            
        }

       [HttpGet]
       [Route("nombre:{Name}")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetByname(String Name)
        {
            try {
                var user = await _context.GetByName(Name);
                if (user == null)
                {
                    return Content($"no se encuentra el Name:{Name}");
                }

                return Ok(user);
            } catch (Exception ex) 
            { 
                return BadRequest(ex.Message); }
           
            
        }


        [HttpPost]
        [Route("crear-usuario")]
        public async Task<ActionResult<Usuario>> IngresaUsuario(Usuario usuario)
        {
            try {
                var res=await _context.CrearRegistro(usuario);
                return Ok(res);
            } catch (Exception ex) { 
                  return BadRequest(ex.Message); }
            
            
        }
        [HttpPut]
        [Route("actualizar-usuario")]
        public async Task<ActionResult<Usuario>> ActualizarUsuario(Usuario usuario)
        {
            try
            {
              
              var res=  await _context.Update(usuario);
                return Content(res);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message); }
           
        }
        [HttpDelete]
        [Route("borrar-for-users")]
        public async Task<ActionResult<Usuario>> BorrarForUsers(int id)
        {
            try
            {
                var res =await _context.DeleteForUsers(id);
                return Content(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }
        [HttpDelete]
        [Route("borrar-usuario")]
        public async Task<ActionResult<Usuario>> BorrarUsuario(int id)
        {

            try
            {
                var res = await _context.Delete(id);
             
                return Content(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }


    }
}
