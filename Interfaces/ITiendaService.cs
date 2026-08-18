using System.Collections.Generic;
using System.Linq;
using API_TIENDA.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_TIENDA.interfaz
{
    public interface ITiendaService<T> where T : class
    {
        Task<List<T>> Getall();
        Task<T> GetById(int Id);
        Task<String> CrearRegistro(T entity);
        Task<String> Update(T entity);
        Task<String> Delete(int Id);
        Task<IEnumerable<T>> GetallForUser();
        Task<String> DeleteForUsers(int Id);
    }
}
