using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_TIENDA.Models;

public partial class Venta
{
    
    public int IdVenta { get; set; }
    [Required]
    [RegularExpression(@"^\d+$", ErrorMessage = "El id de usuaio debe contener solo dígitos.")]
    public int IdUsuario { get; set; }
    [Required]
    [RegularExpression(@"^\d+$", ErrorMessage = "El id de producto debe contener solo dígitos.")]
    public int IdProducto { get; set; }
    [Required]
    [RegularExpression(@"^\d+$", ErrorMessage = "la cantidad  debe contener solo dígitos.")]
    public int Cantidad { get; set; }
    [Required]
    [RegularExpression(@"^-?\d*(\.\d+)?$", ErrorMessage = "El total  debe contener solo dígitos.")]
    public decimal Total { get; set; }
    [JsonIgnore]
    public DateTime? FechaVenta { get; set; } = null;
    [JsonIgnore]
    [Range(0, 1, ErrorMessage = "El valor de 'IsVisible' debe ser 0 o 1.")]
    public int? IsVisible { get; set; } = null;
    [JsonIgnore]
    public virtual Producto IdProductoNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
