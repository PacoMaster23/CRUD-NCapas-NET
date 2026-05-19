using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SL_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginEmpleadosController : ControllerBase
    {


        private readonly BL.LoginEmpleado _loginEmpleado;
        public LoginEmpleadosController(BL.LoginEmpleado loginEmpleado)
        {
            _loginEmpleado = loginEmpleado;
        }


        [HttpPost]
        public IActionResult Login([FromBody] ML.LoginEmpleado login)
        {
            ML.Result resultLogin = _loginEmpleado.Login(login);
            if (!resultLogin.Correct || resultLogin.Objects != null)
            {
                return Unauthorized(new { mensaje = "Usuario o contrasena incorrectos" });
            }
            var token = GenerateJwtToken((ML.UsuarioNomina)resultLogin.Object!);
            return Ok(new { token });
        }


        private string GenerateJwtToken(ML.UsuarioNomina usuario)
        {

            var claims = new[]
            {
            new Claim(ClaimTypes.Role, usuario.Puesto!.Descripcion!),
            new Claim ("IdEmpleado", usuario.Empleado.IdEmpleado.ToString())
            //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("A3wbefkKnXylMeM8NNTb58FOhUn6c57aqVBdYTI69nMNJYnlZT1yXcktbQXqQc7qdZkuwA0mt8fA22WUlxE8TbMboosA8Bsi"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "yourdomain.com",
                audience: "yourdomain.com",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
