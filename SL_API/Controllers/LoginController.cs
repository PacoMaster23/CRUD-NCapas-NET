using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SL_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly BL.Login _context;

        public LoginController(BL.Login context)
        {
            _context = context;
        }


        [HttpPost]
        //[Route("Login")]
        public IActionResult Login([FromBody] ML.Login login)
        {


            ML.Result resultLogin = _context.LOGIN(login);

            if (!resultLogin.Correct || resultLogin.Objects != null)
            {

                return Unauthorized(new { mensaje = "Usuario o contrasena incorrectos" });


            }
            var token = GenerateJwtToken((ML.Usuario)resultLogin.Object!);


            return Ok(new { token });

        }


        private string GenerateJwtToken(ML.Usuario usuario)
        {

            var claims = new[]
            {
            new Claim(ClaimTypes.Role, usuario.Rol!.Nombre!)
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
