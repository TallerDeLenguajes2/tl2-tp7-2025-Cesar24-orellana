using System.Security.AccessControl;
using Microsoft.AspNetCore.Mvc;

namespace taller2_2025.Controlers;

[ApiController]
[Route("[controller]")]
public class ProductosController : ControllerBase
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpPost("CrearProducto")]
    public IActionResult CrearProducto([FromBody] Productos producto)
    {
        try
        {
            productoRepository.CreaProducto(producto);
            return Ok("Producto fue creado con exito");
        }
        catch (Exception ex)
        {
            return BadRequest($"No fue posible crear el producto {ex.Message}");
        }
    }

    [HttpPut("ModificarPorducto")]
    public IActionResult ModificarProducto(int id, [FromBody] Productos producto)
    {
        
    }
}
