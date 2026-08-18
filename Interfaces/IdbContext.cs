using System.Collections.Generic;
using API_TIENDA.Models;
using Microsoft.EntityFrameworkCore;

namespace API_TIENDA.interfaz
{
    public interface IdbContext : IDisposable
    {
            DbSet<Usuario> Usuarios { get; }
            DbSet<Producto> Productos{ get; }
            DbSet<Venta> Ventas { get; }
            Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
            DbSet<TEntity> Set<TEntity>() where TEntity : class;

    }
}
