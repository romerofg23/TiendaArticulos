using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TiendaArticulos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiendaController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = BL.Tienda.GetAll();

            if (result == null)
                return StatusCode(500, "Error interno al obtener tiendas.");

            if (result.Correct)
            {
                var tiendas = result.Objects != null
                    ? result.Objects.ConvertAll(o => (EL.Tienda)o)
                    : new List<EL.Tienda>();

                return Ok(tiendas);
            }
            else
            {
                return NotFound(new { message = result.ErrorMessage ?? "No se encontraron tiendas." });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = BL.Tienda.GetById(id);

            if (result == null)
                return StatusCode(500, "Error interno al obtener la tienda.");

            if (result.Correct && result.Object != null)
            {
                var tienda = (EL.Tienda)result.Object;
                return Ok(tienda);
            }
            else
            {
                return NotFound(new { message = result.ErrorMessage ?? "No se encontró la tienda." });
            }
        }


        [HttpPost]
        public IActionResult Add([FromBody] EL.Tienda tienda)
        {
            if (tienda == null)
                return BadRequest(new { message = "Datos de tienda inválidos." });

            var result = BL.Tienda.Add(tienda);

            if (result == null)
                return StatusCode(500, "Error interno al agregar la tienda.");

            if (result.Correct)
            {
                int newId = 0;
                if (result.Object != null)
                {
                    int.TryParse(result.Object.ToString(), out newId);
                }

                if (newId > 0)
                {
                    return CreatedAtAction(nameof(GetById), new { id = newId }, new { id = newId, message = result.ErrorMessage });
                }
                else
                {
                    return Ok(new { message = result.ErrorMessage });
                }
            }
            else
            {
                return BadRequest(new { message = result.ErrorMessage });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EL.Tienda tienda)
        {
            if (tienda == null)
                return BadRequest(new { message = "Datos de tienda inválidos." });

            tienda.IdTienda = id;
            var result = BL.Tienda.Update(tienda);

            if (result == null)
                return StatusCode(500, "Error interno al actualizar la tienda.");

            if (result.Correct)
                return Ok(new { message = result.ErrorMessage });
            else
                return BadRequest(new { message = result.ErrorMessage });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = BL.Tienda.Delete(id);

            if (result == null)
                return StatusCode(500, "Error al eliminar la tienda.");

            if (result.Correct)
                return Ok(new { message = result.ErrorMessage });
            else
                return BadRequest(new { message = result.ErrorMessage });
        }
    }
}
