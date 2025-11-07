using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TiendaArticulos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticuloController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var articulos = BL.Articulo.GetAll();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var articulo = BL.Articulo.GetById(id);
            if (articulo == null)
                return NotFound("Artículo no encontrado.");
            return Ok(articulo);
        }

        [HttpGet("ByTienda/{idTienda}")]
        public IActionResult GetByTienda(int idTienda)
        {
            var articulos = BL.Articulo.GetByTienda(idTienda);
            if (articulos == null || articulos.Count == 0)
            {
                return NotFound("No se encontraron artículos para esta tienda.");
            }
            return Ok(articulos);
        }


        [HttpPost]
        public IActionResult Add([FromBody] EL.Articulo articulo)
        {
            if (BL.Articulo.Add(articulo))
                return Ok("Artículo agregado correctamente.");
            return BadRequest("No se pudo agregar el artículo.");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EL.Articulo articulo)
        {
            articulo.IdArticulo = id;
            if (BL.Articulo.Update(articulo))
                return Ok("Artículo actualizado correctamente.");
            return NotFound("No se encontró el artículo para actualizar.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (BL.Articulo.Delete(id))
                return Ok("Artículo eliminado correctamente.");
            return NotFound("No se encontró el artículo para eliminar.");
        }

        [HttpPost("Asignar")]
        public IActionResult Asignar([FromQuery] int idArticulo, [FromQuery] int idTienda)
        {
            if (BL.Articulo.AsignarArticuloTienda(idArticulo, idTienda))
                return Ok("Artículo asignado correctamente a la tienda.");
            return BadRequest("El artículo ya está asignado o no se pudo asignar.");
        }
    }
}
