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

    [HttpGet("GetDetallesProductos/{idProducto}")]
    public IActionResult GetDetallesProductos([FromRoute] int idProducto)
    {
        if (productoRepository.getDetallesProducto(idProducto) == null)
        {
            return NoContent();
        }

        return Ok(productoRepository.getDetallesProducto(idProducto));
    }

    [HttpDelete("DeleteProducto/{idProducto}")]
    public IActionResult DeleteProducto([FromRoute] int idProducto)
    {
        if (productoRepository.deleteProducto(idProducto))
        {
            return Ok("Producto Eliminado :D");
        }
        else
        {
            return BadRequest("No se pudo eliminar el producto :[");
        }
    }
}