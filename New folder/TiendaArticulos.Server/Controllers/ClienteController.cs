using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TiendaArticulos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = BL.Cliente.GetAll();

            if (result == null)
                return StatusCode(500, "Error interno al obtener los clientes.");

            if (result.Correct)
            {
                var clientes = result.Objects != null
                    ? result.Objects.ConvertAll(o => (EL.Cliente)o)
                    : new List<EL.Cliente>();

                return Ok(clientes);
            }
            else
            {
                return NotFound(new { message = result.ErrorMessage ?? "No se encontraron clientes." });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = BL.Cliente.GetById(id);

            if (result == null)
                return StatusCode(500, "Error interno al obtener el cliente.");

            if (result.Correct && result.Object != null)
            {
                var cliente = (EL.Cliente)result.Object;
                return Ok(cliente);
            }
            else
            {
                return NotFound(new { message = result.ErrorMessage ?? "No se encontró el cliente." });
            }
        }

        [HttpPost]
        public IActionResult Add([FromBody] EL.Cliente cliente)
        {
            if (cliente == null)
                return BadRequest(new { message = "Datos de cliente inválidos." });

            var result = BL.Cliente.Add(cliente);

            if (result == null)
                return StatusCode(500, "Error interno al agregar el cliente.");

            if (result.Correct)
            {
                int newId = 0;
                if (result.Object != null)
                    int.TryParse(result.Object.ToString(), out newId);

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
        public IActionResult Update(int id, [FromBody] EL.Cliente cliente)
        {
            if (cliente == null)
                return BadRequest(new { message = "Datos de cliente inválidos." });

            cliente.IdCliente = id;
            var result = BL.Cliente.Update(cliente);

            if (result == null)
                return StatusCode(500, "Error interno al actualizar el cliente.");

            if (result.Correct)
                return Ok(new { message = result.ErrorMessage });
            else
                return BadRequest(new { message = result.ErrorMessage });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = BL.Cliente.Delete(id);

            if (result == null)
                return StatusCode(500, "Error interno al eliminar el cliente.");

            if (result.Correct)
                return Ok(new { message = result.ErrorMessage });
            else
                return BadRequest(new { message = result.ErrorMessage });
        }
    }
}
