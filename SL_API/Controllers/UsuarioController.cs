using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace SL_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        private readonly BL.Usuario _context;

        public UsuarioController(BL.Usuario context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize]
        [Route("AgregarUsuario/")] //FUNCIONANDO
        public IActionResult Add([FromBody] ML.Usuario Usuario)
        {
            // Fix: Convert the base64 string to a byte array before assigning it to Usuario.Imagen  
            Usuario.Imagen = Convert.FromBase64String(Usuario.ImagenBase64!);
            Usuario.ImagenBase64 = "";

            ML.Result resultAdd = _context.Add(Usuario);

            if (resultAdd.Correct)
            {
                return Ok("Usuario Agregado Correctamente");
            }
            else
            {
                return BadRequest("Ocurrio un error");
            }
        }


        [Authorize]
        [HttpPost]
        [Route("ActualizarUsuario/{IdUsuario}")] //FUNCIONANDO
        public IActionResult Editar(int IdUsuario, [FromBody] ML.Usuario Usuario)
        {
            Usuario.IdUsuario = IdUsuario;

            // Fix: Convert the base64 string to a byte array before assigning it to Usuario.Imagen  
            Usuario.Imagen = Convert.FromBase64String(Usuario.ImagenBase64!);
            //Usuario.ImagenBase64 = "";

            ML.Result resultActualizar = _context.Update(Usuario);

            if (resultActualizar.Correct)
            {
                return Ok("Se actualizo correctamente");
            }
            else
            {
                return BadRequest("Ocurrio un Error al Actualizar");
            }
        }


        [HttpDelete]
        [Authorize]
        [Route("EliminarUsuario/{IdUsuario}")] //FUNCIONANDO JUNTO CON JWT
        public IActionResult Eliminar(int IdUsuario)
        {
            ML.Result resultEliminar = _context.Delete(IdUsuario);

            if (resultEliminar.Correct)
            {
                return Ok("Se elimino correctamente");
            }
            else
            {
                return BadRequest("Ocurrio un error");
            }
        }

        [Authorize]
        [HttpGet]
        [Route("UsuarioGetById/{IdUsuario}")] //FUNCIONANDO JUNTO CON JWT
        public IActionResult GetById(int IdUsuario)
        {
            ML.Result resultGetById = _context.GetById(IdUsuario);
            ML.Usuario Usuario = new ML.Usuario();


            if (resultGetById.Correct)
            {

                return Ok(resultGetById);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Authorize]
        [Route("GetAll")]
        public IActionResult GetAll([FromBody] ML.Usuario Usuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            usuario.Nombre = "";
            usuario.ApellidoPaterno = "";
            usuario.ApellidoMaterno = "";
            usuario.Rol.IdRol = 0;


            ML.Result resultGetall = _context.GetAll(usuario);

            if (resultGetall.Correct)
            {
                return Ok(resultGetall);
            }
            else
            {
                return NotFound();
            }


        }//FUNCIONANDO JUNTO CON JWT


    }
}
