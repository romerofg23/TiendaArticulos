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
            EL.Result result = BL.Articulo.GetAll();
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            EL.Result result = BL.Articulo.GetById(id);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpGet("ByTienda/{idTienda}")]
        public IActionResult GetByTienda(int idTienda)
        {
            EL.Result result = BL.Articulo.GetByTienda(idTienda);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPost]
        public IActionResult Add([FromBody] EL.Articulo articulo)
        {
            EL.Result result = BL.Articulo.Add(articulo);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EL.Articulo articulo)
        {
            articulo.IdArticulo = id;
            EL.Result result = BL.Articulo.Update(articulo);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            EL.Result result = BL.Articulo.Delete(id);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPost("Asignar")]
        public IActionResult Asignar([FromQuery] int idArticulo, [FromQuery] int idTienda)
        {
            EL.Result result = BL.Articulo.AsignarArticuloTienda(idArticulo, idTienda);
            if (result.Correct)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}