using DL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO.Pipes;
using System.Net.Http;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace PL.Controllers
{
    public class UsuarioMigrationController : Controller
    {
        private readonly BL.Usuario _context;
        private readonly BL.Estado _contextEstado;
        private readonly BL.Rol _contextRol;
        private readonly BL.Municipio _contextMunicipio;
        private readonly BL.Colonia _contextColonia;
        public UsuarioMigrationController(BL.Usuario context, BL.Estado contextEstado, BL.Municipio contextmunicipio, BL.Colonia contextColonia, BL.Rol contextRol)
        {
            _context = context;
            _contextEstado = contextEstado;
            _contextRol = contextRol;
            _contextMunicipio = contextmunicipio;
            _contextColonia = contextColonia;
        }//INYECCION DE DEPENDENCIAS

        public IActionResult Index()
        {
            return View();
        }

        public string ObtenerRol(string token)
        {
            var handlre = new JwtSecurityTokenHandler();
            var jwToken = handlre.ReadJwtToken(token);

            var rolClaim = jwToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            return rolClaim?.Value!;

        }
        //ESTE METODO TRAE EL TIPO DE CLAIM O ROL QUE TENGA Y LO REGRESA COMO STRING PARA POSTERIORMENTE EVALUARLO


        [HttpGet]
        [Authorize]
        public IActionResult TablaGetAll()
        {
            ML.Usuario user = new ML.Usuario();
            user.Rol = new ML.Rol();
            user.Direccion ??= new ML.Direccion();
            user.Direccion.Colonia ??= new ML.Colonia();
            user.Direccion.Colonia.Municipio ??= new ML.Municipio();
            user.Direccion.Colonia.Municipio.Estado ??= new ML.Estado();

            string token = HttpContext.Request.Cookies["session"]!;
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Login");
            }


            string rol = ObtenerRol(token);

            ViewBag.Rol = rol;

            ML.Result resultRol = _contextRol.GetAllRol();
            if (resultRol.Correct)
            {
                user.Rol.Roles = resultRol.Objects;
            }


            ML.Result resultGetAll = GetAllJWTREST(user);

            return View(resultGetAll);
        }//FUNCIONANDO GETALL Y CON TOKEN

        [HttpGet]
        public IActionResult Delete(int IdUsuario)
        {
            //ML.Result resultDelete = _context.Delete(IdUsuario);

            string token = HttpContext.Request.Cookies["session"]!;

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Login");
            }

            DeleteJWTREST(IdUsuario);


            return RedirectToAction("TablaGetAll");
        }//FUNCIONANDO DELETE Y CON TOKEN


        [HttpGet]
        public IActionResult Formulario(int IdUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();
            usuario.Direccion = new ML.Direccion();
            usuario.Direccion.Colonia = new ML.Colonia();
            usuario.Direccion.Colonia.Municipio = new ML.Municipio();
            usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();


            //MOSTRAR ROLES EN DDL
            ML.Result resultRol = _contextRol.GetAllRol();
            if (resultRol.Correct)
            {
                usuario.Rol.Roles = resultRol.Objects;
            }
            //

            //MOSTRAR ESTADOS EN DDL
            ML.Result resultEstado = _contextEstado.GetAllEstado();
            if (resultEstado.Correct)
            {
                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstado.Objects;
            }
            //


            //MOSTRAR ROLES, ESTADOS , MUNICIPOS, COLONIAS CUANDO SE HACE CON UN GETBYID
            if (IdUsuario > 0)
            {
                //ML.Result resultId = _context.GetById(IdUsuario);
                //usuario = (ML.Usuario)resultId.Object!;

                ML.Result resultId = GetByIdJWTREST(IdUsuario);
                usuario = (ML.Usuario)resultId.Object!;




                usuario.Rol!.Roles = resultRol.Objects;

                usuario.Direccion!.Colonia!.Municipio!.Estado!.Estados = resultEstado.Objects;




                //MUNICIPIOS
                if (usuario.Direccion.Colonia.Municipio.Estado.IdEstado > 0)
                {
                    ML.Result resultMunicipio = _contextMunicipio.GetByIdEstado(usuario.Direccion!.Colonia!.Municipio!.Estado!.IdEstado!.Value);
                    if (resultMunicipio.Correct)
                    {
                        usuario.Direccion.Colonia.Municipio.Municipios = resultMunicipio.Objects;
                    }
                }

                //COLONIAS

                if (usuario.Direccion.Colonia.Municipio.IdMunicipio > 0)
                {
                    ML.Result resultColonia = _contextColonia.ColoniaGetByIdMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio.Value);
                    if (resultColonia.Correct)
                    {
                        usuario.Direccion.Colonia.Colonias = resultColonia.Objects;
                    }
                }


            }

            return View(usuario); ;
        }

        [HttpPost]
        public IActionResult Formulario(ML.Usuario Usuario, IFormFile ImgInputFile)
        {

            if (ModelState.IsValid)
            {
                if (ImgInputFile != null && ImgInputFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        ImgInputFile.CopyTo(memoryStream);
                        Usuario.Imagen = memoryStream.ToArray(); // Aquí se guarda la imagen como bytes
                        Usuario.ImagenBase64 = Convert.ToBase64String(Usuario.Imagen);
                    }
                }

                ML.Result resultRoles = _contextRol.GetAllRol();
                if (resultRoles.Correct)
                {
                    Usuario.Rol!.Roles = resultRoles.Objects;
                }

                ML.Result resultEstado = _contextEstado.GetAllEstado();

                if (resultEstado.Correct)
                {
                    Usuario.Direccion!.Colonia!.Municipio!.Estado!.Estados = resultEstado.Objects;
                }


                if (Usuario.IdUsuario > 0)
                {
                    //ML.Result resultUpdate = _context.Update(Usuario);

                    UpdateJWTREST(Usuario);
                }
                else
                {
                    //ML.Result resultAdd = _context.Add(Usuario);
                    AddJWTREST(Usuario);

                    return RedirectToAction("TablaGetAll");

                }
            }




            return View(Usuario);
        }//

        [HttpGet]
        public IActionResult MunicipioGetByIdEstado(int idEstado)
        {
            ML.Result result = _contextMunicipio.GetByIdEstado(idEstado);

            return Json(result);


        }
        [HttpGet]
        public IActionResult ColoniaGetByIdMunicipio(int IdMunicipio)
        {
            ML.Result resultColonia = _contextColonia.ColoniaGetByIdMunicipio(IdMunicipio);
            return Json(resultColonia);
        }





        ////////////////////////////////////////////////////METODOS REST  CON JWT ////////////////////////////////////////////////////////////////////////////
        [NonAction]
        public ML.Result GetAllJWTREST(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<object>();
            try
            {
                using (var cliente = new HttpClient())
                {
                    cliente.BaseAddress = new Uri("http://localhost:5252/api/Usuario/");
                    //cliente.BaseAddress = new Uri("http://localhost:2030/api/Usuario/");




                    string token = HttpContext.Request.Cookies["session"]!;
                    if (!string.IsNullOrEmpty(token))
                    {
                        cliente.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }
                    else
                    {
                        return result;
                    }

                    var response = cliente.PostAsJsonAsync("GetAll", Usuario);
                    response.Wait();

                    var responsetask = response.Result;

                    if (responsetask.IsSuccessStatusCode)
                    {
                        var readTask = responsetask.Content.ReadAsAsync<ML.Result>();

                        readTask.Wait();

                        foreach (var item in readTask.Result.Objects!)
                        {
                            ML.Usuario usuario = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Usuario>(item.ToString()!);
                            result.Objects.Add(usuario);
                        }


                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        var readTask = responsetask.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        //result.ErrorMessage = readTask.Result.ErrorMessage;
                    }
                }
            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
                result.Ex = Ex;
            }

            return result;
        }

        [NonAction]
        public IActionResult DeleteJWTREST(int IdUsuario)
        {
            ML.Result result = new ML.Result();
            ML.Usuario usuario = new ML.Usuario();
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5252/api/Usuario/");
                    //client.BaseAddress = new Uri("http://localhost:2030/api/Usuario/");


                    string token = HttpContext.Request.Cookies["session"]!;

                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


                    var postTask = client.DeleteAsync("EliminarUsuario/" + IdUsuario);
                    postTask.Wait();

                    var responseResult = postTask.Result;
                    if (responseResult.IsSuccessStatusCode)
                    {
                        result = _context.GetAll(usuario);
                        return RedirectToAction("TablaGetAll", result);
                    }
                }
                result = _context.GetAll(usuario);
                return View("TablaGetAll", result);

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }


            return View("TablaGetAll", result);
        }

        [NonAction]
        public ML.Result GetByIdJWTREST(int IdUsuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5252/api/Usuario/");
                    //client.BaseAddress = new Uri("http://localhost:2030/api/Usuario/");

                    string token = HttpContext.Request.Cookies["session"];
                    if (!string.IsNullOrEmpty(token))
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }
                    else
                    {
                        return result;
                    }


                    var response = client.GetAsync("UsuarioGetById/" + IdUsuario);
                    response.Wait();

                    var responseResult = response.Result;
                    if (responseResult.IsSuccessStatusCode)
                    {
                        var readTask = responseResult.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        ML.Usuario usuario = new ML.Usuario();
                        usuario = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Usuario>(readTask.Result.Object.ToString());

                        result.Object = usuario;

                        result.Correct = true;
                    }
                }
            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
                result.Ex = Ex;
            }

            return result;
        }


        [NonAction]
        public IActionResult UpdateJWTREST(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5252/api/Usuario/");
                    //client.BaseAddress = new Uri("http://localhost:2030/api/Usuario/");


                    string token = HttpContext.Request.Cookies["session"]!;

                    if (!string.IsNullOrEmpty(token))
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }


                    var response = client.PostAsJsonAsync<ML.Usuario>($"ActualizarUsuario/{Usuario.IdUsuario}", Usuario);
                    response.Wait();

                    var responseResult = response.Result;

                    if (responseResult.IsSuccessStatusCode)
                    {
                        return RedirectToAction("TablaGetAll");


                    }
                }

                return View("TablaGetAll");

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }



            return RedirectToAction("TablaGetAll");
        } //FUNCIONANDO PERO SI NO LLEVA IMAGEN LA BORRA


        [NonAction]
        public IActionResult AddJWTREST(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();

            try
            {

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5252/api/Usuario/");
                    //client.BaseAddress = new Uri("http://localhost:2030/api/Usuario/");


                    string token = HttpContext.Request.Cookies["session"]!;

                    if (!string.IsNullOrEmpty(token))
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }

                    var response = client.PostAsJsonAsync<ML.Usuario>("AgregarUsuario", Usuario);
                    response.Wait();

                    var responseResult = response.Result;

                    if (responseResult.IsSuccessStatusCode)
                    {
                        return RedirectToAction("TablaGetAll");
                    }
                }
            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
                result.Ex = Ex;
            }



            return View("TablaGetAll");

        } //FUNCIONANDO PERO SI NO LLEVA IMAGEN LA GUARDA

        //////////////////////////////////////////////////// FIN METODOS REST ////////////////////////////////////////////////////////////////////////////

    }
}
