using API_TIENDA.Interfaces;
using API_TIENDA.interfaz;
using API_TIENDA.Models;

namespace API_TIENDA.Services
{
    public class ProductService : IGetbyName<Producto>
    {
        private readonly IdbContext _context;
        public ProductService(IdbContext context) { 
            _context = context;
        }

        public Task<string> CrearRegistro(Producto entity)
        {
            throw new NotImplementedException();
        }

        public Task<string> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<string> DeleteForUsers(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Producto>> Getall()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Producto>> GetallForUser()
        {
            throw new NotImplementedException();
        }

        public Task<Producto> GetById(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Producto>> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public Task<string> Update(Producto entity)
        {
            throw new NotImplementedException();
        }
    }
}
