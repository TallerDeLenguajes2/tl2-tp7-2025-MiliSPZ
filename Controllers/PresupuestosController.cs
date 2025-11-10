using System.Security.Principal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
namespace Sistema;


[ApiController]
[Route("api/[controller]")]

public class PresupuestosController : ControllerBase
{
    private PresupuestosRepository presupuestoRepo;
    private string? connectionString;

    public PresupuestosController()
    {
        presupuestoRepo = new PresupuestosRepository();
    }

    [HttpPost("CreatePresupuesto")]
    public IActionResult AddPresupuesto(Presupuestos presupuesto)
    {
        if (presupuestoRepo.createPresupuesto(presupuesto))
        {
            return Ok("Se creo correctmanete el presupuesto :D");
        }
        else
        {
            return BadRequest("No se creo correctmanete el presupuesto :[");
        }
    }

    [HttpPost("{idPresupuesto}/ProductoDetalle/{idProducto}/{cantidad}")]
    public IActionResult AgregarProductoADetalle([FromRoute] int idPresupuesto, [FromRoute] int idProducto, [FromRoute] int cantidad)
    {
        if (presupuestoRepo.agregarDetalle(idPresupuesto, idProducto, cantidad))
        {
            return Ok($"Se agrego el producto {idProducto} al presupuesto {idPresupuesto}");
        }
        else
        {
            return BadRequest($"No se pudo agregar correctamnete el producto {idProducto} al presupuesto {idPresupuesto}");
        }
    }

    [HttpGet("GetDetallesPresupuesto/{id}")]
    public IActionResult GetDetallesPresupuesto(int id)
    {
        if (presupuestoRepo.getDetallesPresupuesto(id) == null)
        {
            return NoContent();
        }

        return Ok(presupuestoRepo.getDetallesPresupuesto(id));
    }

    [HttpGet("GetPresupuestos")]
    public IActionResult GetPresupuestos()
    {
        if (presupuestoRepo.getPresupuestos == null)
        {
            return NoContent();
        }

        return Ok(presupuestoRepo.getPresupuestos());
    }
    
    [HttpDelete("DeletePresupuesto/{id}")]
    public IActionResult DeletePresupuesto(int id)
    {
        if (presupuestoRepo.deletePresupuesto(id))
        {
            return Ok("Presupuesto Eliminado :D");
        }
        else
        {
            return BadRequest("No se pudo eliminar el Presupuesto :[");
        }
    }
}