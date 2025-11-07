using Microsoft.AspNetCore.Mvc;
using BL;
using EL;
using System.Collections.Generic;

namespace SL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        // ✅ GET: api/cliente
        [HttpGet]
        public IActionResult GetAll()
        {
            Result result = BL.Cliente.GetAll();

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        // ✅ GET: api/cliente/{id}
        [HttpGet("{idCliente}")]
        public IActionResult GetById(int idCliente)
        {
            Result result = BL.Cliente.GetById(idCliente);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        // ✅ POST: api/cliente
        [HttpPost]
        public IActionResult Add([FromBody] EL.Cliente cliente)
        {
            if (cliente == null)
            {
                return BadRequest(new Result
                {
                    Correct = false,
                    ErrorMessage = "El objeto cliente es nulo."
                });
            }

            Result result = BL.Cliente.Add(cliente);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        // ✅ PUT: api/cliente/{idCliente}
        [HttpPut("{idCliente}")]
        public IActionResult Update(int idCliente, [FromBody] EL.Cliente cliente)
        {
            if (cliente == null)
            {
                return BadRequest(new Result
                {
                    Correct = false,
                    ErrorMessage = "El objeto cliente es nulo."
                });
            }

            cliente.IdCliente = idCliente;
            Result result = BL.Cliente.Update(cliente);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        // ✅ DELETE: api/cliente/{idCliente}
        [HttpDelete("{idCliente}")]
        public IActionResult Delete(int idCliente)
        {
            Result result = BL.Cliente.Delete(idCliente);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        // ✅ POST: api/cliente/comprar/{idCliente}
        [HttpPost("comprar/{idCliente}")]
        public IActionResult ComprarArticulos(int idCliente, [FromBody] List<EL.Articulo> articulos)
        {
            if (articulos == null || articulos.Count == 0)
            {
                return BadRequest(new Result
                {
                    Correct = false,
                    ErrorMessage = "Debe incluir al menos un artículo para comprar."
                });
            }

            Result result = BL.Cliente.ComprarArticulos(idCliente, articulos);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
    }
}
