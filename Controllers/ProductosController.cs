using Microsoft.AspNetCore.Mvc;
namespace Sistema;


[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private ProductosRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductosRepository();
    }

    [HttpPost("CreateProducto")]
    public IActionResult AddProducto(Productos producto)
    {
        if (productoRepository.createProducto(producto))
        {
            return Ok("Producto Creado :D");
        }else
        {
            return BadRequest("No se pudo crear el producto :[");
        }
    }

}