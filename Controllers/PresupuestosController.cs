using System.Security.Principal;
using Microsoft.AspNetCore.Mvc;
namespace Sistema;


[ApiController]
[Route("api/[controller]")]

public class PresupuestosController : ControllerBase
{
    private PresupuestosRepository presupuestoRepo;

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

    /* 
● GET /api/presupuesto: Permite listar los presupuestos existentes.
● DETELE /api/Presupuesto/{id}: Permite eliminar un Presupuesto. */

    [HttpPost("AgregarProducto/{id}/PresupuestoDetalle")]
    public IActionResult AgregarDetalle(int idPresupuesto, int idProducto, int cantidad)
    {
        bool exito = presupuestoRepo.agregarDetalle(idPresupuesto, idProducto, cantidad);
        if (exito)
        {
            return Ok();
        }
        else
        {
            return StatusCode(500, "Algo salió mal al insertar el registro");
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