using System.ComponentModel.DataAnnotations;

namespace Deber_AutenticacionSegura.Models;

public class Mantenimiento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona el vehículo.")]
    public int? IdVehiculo { get; set; }

    [Required(ErrorMessage = "Selecciona el tipo de mantenimiento.")]
    public int? IdTipoMantenimiento { get; set; }

    [Required(ErrorMessage = "Ingresa una fecha válida.")]
    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessage = "Ingresa una hora válida.")]
    public TimeOnly? Hora { get; set; }

    [Required(ErrorMessage = "Ingresa el kilometraje.")]
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje debe ser cero o mayor.")]
    public int? Kilometraje { get; set; }

    [Required(ErrorMessage = "Selecciona el estado.")]
    public string? Estado { get; set; }

    [StringLength(500, ErrorMessage = "Escribe hasta 500 caracteres.")]
    public string? Observaciones { get; set; }
}

public record OpcionCatalogo(int Id, string Nombre);
public record Catalogos(List<OpcionCatalogo> Vehiculos, List<OpcionCatalogo> Tipos);
public record Solicitud(Mantenimiento Datos, string Placa, string Servicio);
