using API_TIENDA.DTOs;
using API_TIENDA.interfaz;
using API_TIENDA.Models;

namespace API_TIENDA.Interfaces
{
    public interface IGetByIds<T> : ITiendaService<T> where T : class
    {
        Task<IEnumerable<T>> GetByUserId(int Id);
        Task<IEnumerable<T>> GetByProductId(int Id);
        T VentaDTOtoVenta(VentaDTO venta);

    }
}
