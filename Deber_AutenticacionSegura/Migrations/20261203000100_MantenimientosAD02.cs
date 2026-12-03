using Deber_AutenticacionSegura.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Deber_AutenticacionSegura.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261203000100_MantenimientosAD02")]
public class MantenimientosAD02 : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        using var stream = typeof(MantenimientosAD02).Assembly.GetManifestResourceStream("AD02.mantenimientos.sql")
            ?? throw new InvalidOperationException("Falta el script SQL de mantenimientos.");
        using var reader = new StreamReader(stream);
        migrationBuilder.Sql(reader.ReadToEnd());
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Mantenimientos");
        migrationBuilder.DropTable("TiposMantenimiento");
        migrationBuilder.DropTable("Vehiculos");
    }
}
