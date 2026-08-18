using System.Transactions;
using API_TIENDA.Interfaces;
using API_TIENDA.interfaz;
using API_TIENDA.Models;
using Microsoft.EntityFrameworkCore;

namespace API_TIENDA.services
{
    public class UserService : IGetbyName<Usuario>
    {
        private readonly IdbContext _context;
       

        public UserService(IdbContext context) 
        {
            _context = context;
           
        }
      
        public async Task<String> DeleteForUsers(int Id)
        {
            var user = await _context.Usuarios.FindAsync(Id);
            if (user == null)
            {
                return "no se encuentra el usuario";
            }
            var vuser = await _context.Ventas.CountAsync(v => v.IdUsuario == Id);
            if (vuser>0)
            {

                return "Usuario no se puede borrar";
            }
            user.IsVisible = 0;
            await _context.SaveChangesAsync();
            return "Usuario borrado de forma exitosa";
            
            
        }

        public  async Task<IEnumerable<Usuario>> GetallForUser()
        {
            var allusers = await _context.Usuarios.Where(u => u.IsVisible == 1).ToListAsync();
            return allusers;
        }

        public async Task<IEnumerable<Usuario>> GetByName(string name)
        {
            var user = await _context.Usuarios.Where(u => u.Nombre == name).ToListAsync();
            return user;
        }

        public async Task<List<Usuario>> Getall()
        {
            var allelements = await _context.Usuarios.ToListAsync();
            return allelements;
        }
        public async Task<Usuario> GetById(int Id)
        {
            var entity = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.IdUsuario == Id);
            return entity;
        }

        public async Task<String> CrearRegistro(Usuario entity)
        {
          
            if (entity == null)
            {
                return "no se ingresaron datos";
                
            }
            var entitysearch =  await _context.Usuarios.FindAsync(entity.IdUsuario);
            if (entitysearch == null )
            {
                if (await _context.Usuarios.CountAsync(u => u.Correo == entity.Correo) == 0)
                {
                    await _context.Usuarios.AddAsync(entity);
                    await _context.SaveChangesAsync();
                    return "se creo el usuario";
                }
                return "no se creo el usuario, correo ya existe";
            }
        
            return "no se creo el usuario";
           
        }
        public async Task<String> Update(Usuario entity)
        {
            if (entity == null)
            {
                return "no se ingresaron datos";

            }
            var entitysearch = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.IdUsuario == entity.IdUsuario);
            if (entitysearch == null)
            {
                return "no se encontro el usuario";
               
            }
            if (await _context.Usuarios.CountAsync(u => u.Correo == entity.Correo) > 0 & entitysearch.IdUsuario == entity.IdUsuario)
            {
                _context.Usuarios.Update(entity);
                await _context.SaveChangesAsync();
                return "se actualizo el usuario";
            }
            return "no se actualizo el usuario, correo ya existe";
        }
        public async Task<String> Delete(int Id)
        {
                var entity = await _context.Usuarios.FindAsync(Id);
               
            if (entity == null)
            {
                return "no se encuentra el usuario";
            }
            var vuser = await _context.Ventas.CountAsync(v => v.IdUsuario == Id);
            if (vuser > 0)
            {

                return "Usuario no se puede borrar";
            }
            _context.Usuarios.Remove(entity);
            await _context.SaveChangesAsync();
            return "Usuario borrado de forma exitosa";


        }
    }
}
