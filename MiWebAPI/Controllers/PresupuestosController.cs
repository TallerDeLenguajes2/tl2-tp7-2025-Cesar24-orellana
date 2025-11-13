
using System.Security.AccessControl;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class PresupuestosController : Controller
{
    private readonly PresupuestosRepository PresuRepo;

    public PresupuestosController()
    {
        PresuRepo = new PresupuestosRepository();
    }

    [HttpPost("AltaPresupuesto")]
    public IActionResult AltaPresupuesto([FromBody] Presupuestos NuevoPresupuesto)
    {
        PresuRepo.Create(NuevoPresupuesto);
        return Ok("Presupuesto creado con exito");
    }

    [HttpPost("AgregarProducto")]
    public IActionResult AgregarProducto(int Id, [FromBody] PresupuestosDetalle detalle)
    {
        PresuRepo.AddProductoAPresupuestos(detalle.productos.IdProducto, Id, detalle.Cantidad);
        return Ok("Producto agregado con exito");
    }

    [HttpGet("DetallePresupuesto")]
    public ActionResult<Presupuestos> DetallePresupuesto(int Id)
    {
        var detalles = PresuRepo.Detalle(Id);
        if (detalles == null) return NotFound($"Presupuesto de id:{Id} no fue encontrado");

        return Ok(detalles);
    }

    [HttpGet("ListarPresupuestos")]
    public ActionResult<List<Presupuestos>> ListarPresupuestos()
    {
        var ListaPresupuesto = PresuRepo.GetAll();
        if (ListaPresupuesto == null) return BadRequest("No se pudo cargar la lista");
        return Ok(ListaPresupuesto);
    }

    [HttpDelete("EliminarPresupuesto")]
    public IActionResult EliminarPresupuesto(int Id)
    {
        try
        {
            bool check = PresuRepo.Delete(Id);
            if (!check) return NotFound($"El presupuesto de id:{Id} no fue encontrado");
            return Ok("Presupuesto Eliminado");
        }
        catch (Exception ex)
        {

            return BadRequest($"No se pudo eliminar el presupuesto : {ex.Message}");
        }
    }
}