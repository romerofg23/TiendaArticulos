using System;
using System.Security.Claims;
using System.Text;
using DL;
using EL;

namespace BL
{
    public class Usuario
    {
        private static readonly string SecretKey = "p3mnb7fr5lso29i8drl3qw923djw3y4h";

        //public static EL.Result Login(string nombreUsuario, string password)
        //{
        //    EL.Result result = new EL.Result();

        //    try
        //    {
        //        using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
        //        {
        //            var user = (from u in context.
        //                        where u.NombreUsuario == nombreUsuario && u.Password == password
        //                        select new ML.Usuario
        //                        {
        //                            IdUsuario = u.IdUsuario,
        //                            NombreUsuario = u.NombreUsuario
        //                        }).FirstOrDefault();

        //            if (user != null)
        //            {
        //                user.Token = GenerateJwtToken(user);
        //                result.Object = user;
        //                result.Correct = true;
        //            }
        //            else
        //            {
        //                result.Correct = false;
        //                result.ErrorMessage = "Usuario o contraseña incorrectos.";
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Correct = false;
        //        result.ErrorMessage = ex.Message;
        //        result.Ex = ex;
        //    }

        //    return result;
        //}

        //private static string GenerateJwtToken(EL.Usuario usuario)
        //{
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes(SecretKey);

        //    var tokenDescriptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(new[]
        //        {
        //            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
        //            new Claim(ClaimTypes.Name, usuario.NombreUsuario ?? "")
        //        }),
        //        Expires = DateTime.UtcNow.AddHours(2),
        //        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        //    };

        //    var token = tokenHandler.CreateToken(tokenDescriptor);
        //    return tokenHandler.WriteToken(token);
        //}
    }
}
