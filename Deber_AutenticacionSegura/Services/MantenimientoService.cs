using System.ComponentModel.DataAnnotations;
using Deber_AutenticacionSegura.Data;
using Deber_AutenticacionSegura.Models;

namespace Deber_AutenticacionSegura.Services;

public class MantenimientoService(MantenimientoRepository repository)
{
    public static readonly IReadOnlyList<string> Estados = Array.AsReadOnly(new[] { "Pendiente", "En proceso", "Completado", "Cancelado" });

    public List<Solicitud> Listar(string usuario) => repository.Consultar(usuario);
    public Solicitud? Buscar(string usuario, int id) => repository.Consultar(usuario, id).SingleOrDefault();
    public Catalogos Catalogos() => repository.CargarCatalogos();
    public bool Eliminar(string usuario, int id) => repository.Eliminar(usuario, id);

    public bool Guardar(string usuario, Mantenimiento datos)
    {
        Validator.ValidateObject(datos, new ValidationContext(datos), true);
        var catalogos = Catalogos();
        if (!catalogos.Vehiculos.Any(v => v.Id == datos.IdVehiculo))
            throw new ValidationException("El vehículo seleccionado ya no está disponible.");
        if (!catalogos.Tipos.Any(t => t.Id == datos.IdTipoMantenimiento))
            throw new ValidationException("El tipo de mantenimiento seleccionado ya no está disponible.");
        if (!Estados.Contains(datos.Estado))
            throw new ValidationException("Selecciona uno de los estados disponibles.");
        return repository.Guardar(usuario, datos);
    }
}
