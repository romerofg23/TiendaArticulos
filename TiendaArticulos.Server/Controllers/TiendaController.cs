using Microsoft.AspNetCore.Mvc;

namespace TiendaArticulos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiendaController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            EL.Result result = BL.Tienda.GetAll();
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            EL.Result result = BL.Tienda.GetById(id);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPost]
        public IActionResult Add([FromBody] EL.Tienda tienda)
        {
            EL.Result result = BL.Tienda.Add(tienda);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EL.Tienda tienda)
        {
            tienda.IdTienda = id;
            EL.Result result = BL.Tienda.Update(tienda);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            EL.Result result = BL.Tienda.Delete(id);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}
