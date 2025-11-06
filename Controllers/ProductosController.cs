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
        }
        else
        {
            return BadRequest("No se pudo crear el producto :[");
        }
    }

    /* Crear un Controlador de Producto(ProductoController) que incluya los endpoints para:

● GET /api/Producto: Permite listar los Productos existentes.
● GET /api/Producto/{Id}: Obtener detalles de un Productos por su ID.
● DELETE /api/Producto: Eliminar un Producto por ID */

    [HttpPut("EditProducto/{idProducto:int}")]
    public IActionResult EditarProducto([FromRoute] int idProducto, [FromBody] Productos producto)
    {

        var productoEncontrado = productoRepository.getDetallesProducto(idProducto);
        if (productoEncontrado is null) return NotFound("No se encontró el producto");

        productoEncontrado.descripcion = producto.descripcion;
        productoEncontrado.precio = producto.precio;

        var ok = productoRepository.updateProducto(productoEncontrado);
        return ok ? Ok("Producto modificado :D") : BadRequest("El producto no se ha podido modificar :[");
    }


    [HttpGet("GetProductos")]
    public IActionResult GetProductos()
    {
        if (productoRepository.getProductos == null)
        {
            return NoContent();
        }

        return Ok(productoRepository.getProductos());
    }
}