using API_TIENDA.interfaz;
using API_TIENDA.Models;

namespace API_TIENDA.Interfaces
{
    public interface IGetbyName<T> : ITiendaService<T> where T : class
    {
     
        Task<IEnumerable<T>> GetByName(String name);

    }
}
