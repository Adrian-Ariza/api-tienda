using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_TIENDA.Models;

public partial class Producto
{
    
    public int IdProducto { get; set; }
    [Required]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "El campo debe contener solo letras.")]
    public string NombreProducto { get; set; } = null!;
    [Required]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "El campo debe contener solo letras.")]
    public string? Descripcion { get; set; }
    [Required]
    [RegularExpression(@"^-?\d*(\.\d+)?$", ErrorMessage = "El total  debe contener solo dígitos.")]
    public decimal Precio { get; set; }
    [Required]
    [RegularExpression(@"^\d+$", ErrorMessage = "El total  debe contener solo dígitos.")]
    public int Stock { get; set; }
    [JsonIgnore]
    public DateTime? FechaCreacion { get; set; }
    [JsonIgnore]
    [Range(0, 1, ErrorMessage = "El valor de 'IsVisible' debe ser 0 o 1.")]
    public int? IsVisible { get; set; }
    [JsonIgnore]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
