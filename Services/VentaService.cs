using API_TIENDA.DTOs;
using API_TIENDA.Interfaces;
using API_TIENDA.interfaz;
using API_TIENDA.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace API_TIENDA.services
{
    public class VentaService : IGetByIds<Venta> 
    {
        private readonly IdbContext _context;
        private readonly IMapper _mapper;
        public VentaService(IdbContext context, IMapper mapper) { 
            _context = context;
            _mapper = mapper;
        
        }
        public  async Task<String> CrearRegistro(Venta entity)
        {
            
            await _context.Ventas.AddAsync(entity);
            await _context.SaveChangesAsync();
            return "";

        }

        public async Task<String> Delete(int Id)
        {
            var entity = await _context.Ventas.FindAsync(Id);
                _context.Ventas.Remove(entity);
                await _context.SaveChangesAsync();
            return "";
        }

        public async Task<String> DeleteForUsers(int Id)
        {
            var venta = await _context.Ventas.FindAsync(Id);
                venta.IsVisible = 0;
                await _context.SaveChangesAsync();
            return "";
            
        }

        public async Task<List<Venta>> Getall()
        {
            var allelements = await _context.Ventas.ToListAsync();
            return allelements;
        }

        public async Task<IEnumerable<Venta>> GetallForUser()
        {
            var allventas = await _context.Ventas.Where(u => u.IsVisible == 1).ToListAsync();
            return allventas;
        }

        public async Task<Venta> GetById(int Id)
        {
            var entity = await _context.Ventas.AsNoTracking().FirstOrDefaultAsync(u => u.IdVenta == Id);
            return entity;
        }

        public async Task<IEnumerable<Venta>> GetByProductId(int Id)
        {
            var allventas = await _context.Ventas.Where(u => u.IdProducto == Id).ToListAsync();
            return allventas;
        }

        public async Task<IEnumerable<Venta>> GetByUserId(int Id)
        {
            var allventas = await _context.Ventas.Where(u => u.IdUsuario == Id).ToListAsync();
            return allventas;
        }

        public async Task<String> Update(Venta entity)
        {
            _context.Ventas.Update(entity);
            await _context.SaveChangesAsync();
            return "";
        }

        public Venta VentaDTOtoVenta(VentaDTO venta)
        {
            return _mapper.Map<Venta>(venta);
        }
    }
}
