using System.ComponentModel.DataAnnotations;

namespace API_TIENDA.DTOs
{
    public class VentaDTO
    {
        public int IdVenta { get; set; }
        public int IdUsuario { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
      
    }
}
