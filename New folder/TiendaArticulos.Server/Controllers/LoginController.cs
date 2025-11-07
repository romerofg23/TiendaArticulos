using Microsoft.AspNetCore.Mvc;

namespace TiendaArticulos.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        //[HttpPost]
        //public IActionResult Login([FromBody] EL.Usuario usuario)
        //{
        //    if (usuario == null || string.IsNullOrEmpty(usuario.NombreUsuario) || string.IsNullOrEmpty(usuario.Password))
        //    {
        //        return BadRequest(new { message = "Usuario o contraseña requeridos." });
        //    }

        //    var result = BL.Usuario.Login(usuario.NombreUsuario, usuario.Password);

        //    if (result.Correct && result.Object != null)
        //    {
        //        var user = (EL.Usuario)result.Object;
        //        return Ok(new { token = user.Token, nombre = user.NombreUsuario });
        //    }
        //    else
        //    {
        //        return Unauthorized(new { message = result.ErrorMessage });
        //    }
        //}
    }
}
