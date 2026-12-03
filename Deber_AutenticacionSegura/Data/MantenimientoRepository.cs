using System.Data;
using Deber_AutenticacionSegura.Models;
using Microsoft.Data.SqlClient;

namespace Deber_AutenticacionSegura.Data;

public class MantenimientoRepository(IConfiguration configuration)
{
    private SqlConnection Conexion() => new(configuration.GetConnectionString("DefaultConnection"));
    private const string Consulta = """
        SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje,
               m.Estado, m.Observaciones, v.Placa, t.Nombre
        FROM dbo.Mantenimientos m
        JOIN dbo.Vehiculos v ON v.Id = m.IdVehiculo
        JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
        WHERE m.IdUsuario = @usuario
        """;

    public List<Solicitud> Consultar(string usuario, int? id = null)
    {
        using var conexion = Conexion();
        using var cmd = new SqlCommand(Consulta + (id.HasValue ? " AND m.Id = @id" : " ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC"), conexion);
        cmd.Parameters.Add("@usuario", SqlDbType.NVarChar, 450).Value = usuario;
        if (id.HasValue) cmd.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
        conexion.Open();
        using var r = cmd.ExecuteReader();
        var filas = new List<Solicitud>();
        while (r.Read())
        {
            var datos = new Mantenimiento
            {
                Id = r.GetInt32(0), IdVehiculo = r.GetInt32(1), IdTipoMantenimiento = r.GetInt32(2),
                Fecha = DateOnly.FromDateTime(r.GetDateTime(3)), Hora = TimeOnly.FromTimeSpan(r.GetTimeSpan(4)),
                Kilometraje = r.GetInt32(5), Estado = r.GetString(6),
                Observaciones = r.IsDBNull(7) ? null : r.GetString(7)
            };
            filas.Add(new Solicitud(datos, r.GetString(8), r.GetString(9)));
        }
        return filas;
    }

    public Catalogos CargarCatalogos()
    {
        using var conexion = Conexion();
        using var cmd = new SqlCommand("""
            SELECT Id, Placa FROM dbo.Vehiculos ORDER BY Placa;
            SELECT Id, Nombre FROM dbo.TiposMantenimiento ORDER BY Nombre;
            """, conexion);
        conexion.Open();
        using var reader = cmd.ExecuteReader();
        var vehiculos = LeerOpciones(reader);
        reader.NextResult();
        return new Catalogos(vehiculos, LeerOpciones(reader));
    }

    private static List<OpcionCatalogo> LeerOpciones(SqlDataReader reader)
    {
        var opciones = new List<OpcionCatalogo>();
        while (reader.Read()) opciones.Add(new(reader.GetInt32(0), reader.GetString(1)));
        return opciones;
    }

    public bool Guardar(string usuario, Mantenimiento m)
    {
        const string insertar = """
            INSERT INTO dbo.Mantenimientos
            (IdUsuario, IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
            VALUES (@usuario, @vehiculo, @tipo, @fecha, @hora, @km, @estado, @obs)
            """;
        const string editar = """
            UPDATE dbo.Mantenimientos SET IdVehiculo=@vehiculo, IdTipoMantenimiento=@tipo,
                Fecha=@fecha, Hora=@hora, Kilometraje=@km, Estado=@estado, Observaciones=@obs
            WHERE Id=@id AND IdUsuario=@usuario
            """;
        using var conexion = Conexion();
        using var cmd = new SqlCommand(m.Id == 0 ? insertar : editar, conexion);
        cmd.Parameters.Add("@usuario", SqlDbType.NVarChar, 450).Value = usuario;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = m.Id;
        cmd.Parameters.Add("@vehiculo", SqlDbType.Int).Value = m.IdVehiculo;
        cmd.Parameters.Add("@tipo", SqlDbType.Int).Value = m.IdTipoMantenimiento;
        cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = m.Fecha!.Value.ToDateTime(TimeOnly.MinValue);
        cmd.Parameters.Add("@hora", SqlDbType.Time).Value = m.Hora!.Value.ToTimeSpan();
        cmd.Parameters.Add("@km", SqlDbType.Int).Value = m.Kilometraje;
        cmd.Parameters.Add("@estado", SqlDbType.NVarChar, 20).Value = m.Estado;
        cmd.Parameters.Add("@obs", SqlDbType.NVarChar, 500).Value = (object?)m.Observaciones?.Trim() ?? DBNull.Value;
        conexion.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    public bool Eliminar(string usuario, int id)
    {
        using var conexion = Conexion();
        using var cmd = new SqlCommand("DELETE FROM dbo.Mantenimientos WHERE Id=@id AND IdUsuario=@usuario", conexion);
        cmd.Parameters.Add("@usuario", SqlDbType.NVarChar, 450).Value = usuario;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conexion.Open();
        return cmd.ExecuteNonQuery() == 1;
    }
}
