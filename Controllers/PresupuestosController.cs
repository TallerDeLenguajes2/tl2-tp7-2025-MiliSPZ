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
        }else
        {
            return BadRequest("No se creo correctmanete el presupuesto :[");
        }
    }

}