using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Deber_AutenticacionSegura.Models;
using Deber_AutenticacionSegura.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Deber_AutenticacionSegura.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class MantenimientosController(MantenimientoService servicio) : Controller
{
    private string Usuario => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IActionResult Index() => View(servicio.Listar(Usuario));

    [HttpGet]
    public IActionResult Crear() => Formulario(new Mantenimiento { Fecha = DateOnly.FromDateTime(DateTime.Today), Estado = "Pendiente" });

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var solicitud = servicio.Buscar(Usuario, id);
        return solicitud == null ? NotFound() : Formulario(solicitud.Datos);
    }

    [HttpPost]
    public IActionResult Crear(Mantenimiento datos) => Guardar(0, datos);

    [HttpPost]
    public IActionResult Editar([FromRoute] int id, Mantenimiento datos)
        => id <= 0 ? NotFound() : Guardar(id, datos);

    private IActionResult Guardar(int id, Mantenimiento datos)
    {
        datos.Id = id;
        if (ModelState.IsValid)
        {
            try
            {
                if (!servicio.Guardar(Usuario, datos)) return NotFound();
                TempData["Success"] = id == 0 ? "Mantenimiento registrado." : "Mantenimiento actualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ModelState.AddModelError("", "Los datos cambiaron. Revisa el vehículo y el tipo de mantenimiento.");
            }
        }
        return Formulario(datos);
    }

    private IActionResult Formulario(Mantenimiento datos)
    {
        ViewBag.Catalogos = servicio.Catalogos();
        return View("Formulario", datos);
    }

    [HttpGet]
    public IActionResult Eliminar(int id)
    {
        var solicitud = servicio.Buscar(Usuario, id);
        return solicitud == null ? NotFound() : View(solicitud);
    }

    [HttpPost, ActionName("Eliminar")]
    public IActionResult ConfirmarEliminar(int id)
    {
        if (!servicio.Eliminar(Usuario, id)) return NotFound();
        TempData["Success"] = "Mantenimiento eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
