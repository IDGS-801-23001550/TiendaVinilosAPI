using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVinilosAPI.Models;

namespace TiendaVinilosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VinilosController : ControllerBase
    {
        private readonly BdtiendaVinilesContext _baseDatos;

        public VinilosController(BdtiendaVinilesContext baseDatos) 
        {
            _baseDatos = baseDatos;
        }

        //Metodo Get
        [HttpGet]
        [Route("Viniles")]
        public async Task<IActionResult> Lista() 
        {
            var listaViniles = await _baseDatos.Productos.Include(p => p.IdCategoriaNavigation).ToListAsync();
            return Ok(listaViniles);
        }

        //Metodo POST
        [HttpPost]
        [Route("AgregarVinil")]
        public async Task<IActionResult> Agregar([FromBody] Producto request) 
        {
            await _baseDatos.Productos.AddAsync(request);
            await _baseDatos.SaveChangesAsync();
            return Ok(request);
        }

        //Metodo PUT
        [HttpPut]
        [Route("ModificarVinil/{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] Producto request)
        {
            var vinilModificar = await _baseDatos.Productos.FindAsync(id);

            if (vinilModificar == null)
            {
                return BadRequest("No existe el vinil con el id: " + id);
            }

            vinilModificar.Nombre = request.Nombre;
            vinilModificar.Descripcion = request.Descripcion;
            vinilModificar.Precio = request.Precio;
            vinilModificar.Imagen = request.Imagen;
            vinilModificar.IdCategoria = request.IdCategoria;

            try
            {
                await _baseDatos.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(vinilModificar);
        }

        //Metodo DELETE
        [HttpDelete]
        [Route("EliminarVinil/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var vinilEliminar = await _baseDatos.Productos.FindAsync(id);

            if (vinilEliminar == null)
            {
                return BadRequest("No existe el vinil con el id: " + id);
            }

            _baseDatos.Productos.Remove(vinilEliminar);
            await _baseDatos.SaveChangesAsync();
            return Ok();
        }

    }
}
