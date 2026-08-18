using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_TIENDA.Models;

public partial class Usuario
{
    
    public int IdUsuario { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "El campo debe contener solo letras.")]
    public string Nombre { get; set; } = null!;

    [Required]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(100, ErrorMessage = "El correo electrónico no puede tener más de 100 caracteres.")]
    public string Correo { get; set; } = null!;

    [Required]
    [StringLength(50, ErrorMessage = "La contraseña no puede tener más de 50 caracteres.")]
    public string Contrasena { get; set; } = null!;
 
    [StringLength(200, ErrorMessage = "La dirección no puede tener más de 200 caracteres.")]
    public string? Direccion { get; set; }

    [RegularExpression(@"^\d+$", ErrorMessage = "El número de teléfono debe contener solo dígitos.")]
    [StringLength(10, ErrorMessage = "El número de teléfono no puede tener más de 10 caracteres.")]
    public string? Telefono { get; set; }

    [JsonIgnore]
    public DateTime? FechaRegistro { get; set; }

    [Range(0, 1, ErrorMessage = "El valor de 'IsVisible' debe ser 0 o 1.")]
    [JsonIgnore]
    public int? IsVisible { get; set; }

    [JsonIgnore]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
