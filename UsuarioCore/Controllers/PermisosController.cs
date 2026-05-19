using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PL.Controllers
{

    public class PermisosController : Controller
    {

        private readonly BL.Departamento _context;
        private readonly BL.Empleado _contextEmpleados;
        private readonly BL.Solicitud _contextSolicitud;
        private readonly PL.Controllers.EmailController _contextEmail;
        private readonly BL.Permisos _contextPermisos;

        public PermisosController(BL.Departamento context, BL.Empleado contextEmpleados, BL.Solicitud contextSolicitud, PL.Controllers.EmailController contextEmail, BL.Permisos contextPermisos)
        {
            _context = context;
            _contextEmpleados = contextEmpleados;
            _contextSolicitud = contextSolicitud;
            _contextEmail = contextEmail;
            _contextPermisos = contextPermisos;

        }
        public IActionResult Index()
        {
            return View();
        }

        [NonAction]
        public string ObtenerRol(string token)
        {
            var handlre = new JwtSecurityTokenHandler();
            var jwToken = handlre.ReadJwtToken(token);

            var rolClaim = jwToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            return rolClaim?.Value!;

        }

        [NonAction]
        public int ObtenerId(string token)
        {
            var handlre = new JwtSecurityTokenHandler();
            var jwToken = handlre.ReadJwtToken(token);

            var idClaim = jwToken.Claims.FirstOrDefault(c => c.Type == "IdEmpleado");
            int IdEmpleado = idClaim != null ? int.Parse(idClaim.Value) : 0;

            return IdEmpleado;

        }

        [HttpGet]
        public IActionResult Permisos(int IdPermiso)
        {


            string token = HttpContext.Request.Cookies["session"] ?? "";
            if (string.IsNullOrEmpty(token))
            {
                RedirectToAction("Login", "LoginEmpleados");
            }

            string rol = ObtenerRol(token);
            ViewBag.Rol = rol;

            int IdEmpleado = ObtenerId(token);
            ML.Permiso permiso = new ML.Permiso();
            permiso.Empleado = new ML.Empleado();
            permiso.Empleado.IdEmpleado = IdEmpleado;


            if (IdPermiso > 0)
            {
                ML.Result resultId = GetById(IdPermiso);
                permiso = (ML.Permiso)resultId.Object!;
                permiso.Empleado = new ML.Empleado();
                permiso.Empleado.IdEmpleado = IdEmpleado;

            }






            return View(permiso);
        }

        [HttpPost]
        public IActionResult Permisos(ML.Permiso Permiso)
        {
            Permiso.Empleado = new ML.Empleado();
            Permiso.StatusPermiso = new ML.StatusPermiso();
            Permiso.StatusPermiso.IdStatusPermiso = 1;

            if (Permiso.IdPermiso > 0)
            {
                if (!string.IsNullOrEmpty(Permiso.RangoFechaHora))
                {
                    var fechas = Permiso.RangoFechaHora.Split(" to ");

                    if (fechas.Length == 2)
                    {
                        Permiso.FechaInicio = DateTime.Parse(fechas[0]);
                        Permiso.FechaFin = DateTime.Parse(fechas[1]);
                    }
                    else
                    {
                        Permiso.FechaInicio = DateTime.Parse(fechas[0]);
                        Permiso.FechaFin = DateTime.Parse(fechas[0]);
                    }
                }
                Permiso.FechaSolicitud = DateTime.Today;

                try
                {
                    using (var client = new HttpClient())
                    {
                        //client.BaseAddress = new Uri("http://localhost:5252/api/");
                        client.BaseAddress = new Uri("http://localhost:2030/swagger");




                        string token = HttpContext.Request.Cookies["session"]!;
                        if (!string.IsNullOrEmpty(token))
                        {
                            //var handler = new JwtSecurityTokenHandler();
                            //var jwtToken = handler.ReadJwtToken(token);
                            //var idClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "IdEmpleado");
                            //if (idClaim != null)
                            //{
                            //    //Permiso.Empleado = new ML.Empleado();
                            //    //Permiso.Empleado.IdEmpleado = int.Parse(idClaim.Value);

                            //    int idEmpleado = int.Parse(idClaim.Value);
                            //    Permiso.Empleado = new ML.Empleado();
                            //    Permiso.Empleado.IdEmpleado = idEmpleado;


                            //    ML.Result resultgetbyid = _contextEmpleados.GetByIdEmpleado(idEmpleado);

                            //    if (resultgetbyid.Correct)
                            //    {
                            //        ML.Empleado empleadoBD = (ML.Empleado)resultgetbyid.Object!;
                            //        Permiso.Empleado.Nombre = empleadoBD?.Nombre;
                            //    }
                            //}

                            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                        }
                        else
                        {
                            ViewBag.Message = "Necesitas Autorizacion";
                            return View(Permiso);
                        }


                        var postTask = client.PutAsJsonAsync<ML.Permiso>($"EmpleadosAPI/ActualizarPermiso/{Permiso.IdPermiso}", Permiso);
                        postTask.Wait();

                        var result = postTask.Result;

                        if (result.IsSuccessStatusCode)
                        {

                            string linkUrl = $"{Request.Scheme}://{Request.Host}/Empleados/CardsGetAll";
                            _contextEmail.Enviar(Permiso, linkUrl);

                            ViewBag.Message = "Permiso Actualizado con exito!";
                            return View(Permiso);
                        }
                        else
                        {
                            ViewBag.Message = "Ocurrio un error para actualizar tu permiso";
                            return View(Permiso);
                        }
                    }



                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Ocurrio un erro al procesar tu solicitud" + ex.Message;
                    return View(Permiso);
                }





            }
            else
            {
                if (!string.IsNullOrEmpty(Permiso.RangoFechaHora))
                {
                    var fechas = Permiso.RangoFechaHora.Split(" al ");

                    if (fechas.Length == 2)
                    {
                        Permiso.FechaInicio = DateTime.Parse(fechas[0]);
                        Permiso.FechaFin = DateTime.Parse(fechas[1]);
                    }
                    else
                    {
                        Permiso.FechaInicio = DateTime.Parse(fechas[0]);
                        Permiso.FechaFin = DateTime.Parse(fechas[0]);
                    }
                }

                Permiso.FechaSolicitud = DateTime.Today;

                try
                {
                    using (var client = new HttpClient())
                    {
                        //client.BaseAddress = new Uri("http://localhost:5252/api/");
                        client.BaseAddress = new Uri("http://localhost:2030/swagger");




                        string token = HttpContext.Request.Cookies["session"]!;
                        if (!string.IsNullOrEmpty(token))
                        {
                            var handler = new JwtSecurityTokenHandler();
                            var jwtToken = handler.ReadJwtToken(token);
                            var idClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "IdEmpleado");
                            if (idClaim != null)
                            {
                                //Permiso.Empleado = new ML.Empleado();
                                //Permiso.Empleado.IdEmpleado = int.Parse(idClaim.Value);

                                int idEmpleado = int.Parse(idClaim.Value);
                                Permiso.Empleado = new ML.Empleado();
                                Permiso.Empleado.IdEmpleado = idEmpleado;


                                ML.Result resultgetbyid = _contextEmpleados.GetByIdEmpleado(idEmpleado);

                                if (resultgetbyid.Correct)
                                {
                                    ML.Empleado empleadoBD = (ML.Empleado)resultgetbyid.Object!;
                                    Permiso.Empleado.Nombre = empleadoBD?.Nombre;
                                }
                            }

                            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                        }
                        else
                        {
                            ViewBag.Message = "Necesitas Autorizacion";
                            return View(Permiso);
                        }


                        var postTask = client.PostAsJsonAsync<ML.Permiso>("EmpleadosAPI/CrearPermiso", Permiso);
                        postTask.Wait();

                        var result = postTask.Result;

                        if (result.IsSuccessStatusCode)
                        {

                            string linkUrl = $"{Request.Scheme}://{Request.Host}/Empleados/CardsGetAll";
                            _contextEmail.Enviar(Permiso, linkUrl);

                            ViewBag.Message = "Permiso Creado con exito!";
                            return View(Permiso);
                        }
                        else
                        {
                            ViewBag.Message = "Ocurrio un error para crear tu permiso";
                            return View(Permiso);
                        }
                    }



                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Ocurrio un erro al procesar tu solicitud" + ex.Message;
                    return View(Permiso);
                }
            }
        }

        [HttpGet]
        public IActionResult TablaSolicitudes()
        {
            ML.Permiso permiso = new ML.Permiso();
            permiso.Permisos = new List<object>();
            permiso.Empleado = new ML.Empleado();
            permiso.Empleado.Departamento = new ML.Departamento();
            permiso.StatusPermiso = new ML.StatusPermiso();

            permiso.Empleado.Nombre = permiso.Empleado.Nombre ?? "";
            permiso.Empleado.Departamento.IdDepartamento = permiso.Empleado.Departamento.IdDepartamento ?? 0;

            //permiso.StatusPermiso.IdStatusPermiso = permiso.StatusPermiso.IdStatusPermiso ?? 1;


            string token = HttpContext.Request.Cookies["session"] ?? "";
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "LoginEmpleados");
            }

            ML.Result resultFltro = _contextSolicitud.SolicitudGetAll(permiso);
            if (resultFltro.Correct)
            {
                permiso.Permisos = resultFltro.Objects;
            }


            ML.Result resultDepto = _context.GetAllDepartamentos();
            if (resultDepto.Correct)
            {
                permiso.Empleado.Departamento.Departamentos = resultDepto.Objects;

                //if (resultDepto.Correct)
                //{
                //    resultDepto.Objects = permiso.Permisos;

                //}

            }

            //ML.Result getallEmpleados = _contextEmpleados.EmpleadosGetAll(permiso.Empleado);
            //if (getallEmpleados.Correct)
            //{
            //    permiso.Empleado.Empleados = getallEmpleados.Objects;


            //}

            string rol = ObtenerRol(token);

            return View(permiso);
        }

        [HttpPost]
        public IActionResult TablaSolicitudes(ML.Permiso Permiso)
        {

            Permiso.StatusPermiso = new ML.StatusPermiso();
            Permiso.Empleado ??= new ML.Empleado();
            Permiso.Empleado.Departamento ??= new ML.Departamento();

            string token = HttpContext.Request.Cookies["session"] ?? "";
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "LoginEmpleados");
            }

            ML.Result busquedaOpen = _contextSolicitud.SolicitudGetAll(Permiso);
            if (busquedaOpen.Correct)
            {
                Permiso.Permisos = busquedaOpen.Objects;
            }



            ML.Result resultDepto = _context.GetAllDepartamentos();
            if (resultDepto.Correct)
            {
                Permiso.Empleado.Departamento.Departamentos = resultDepto.Objects;

                //if (resultDepto.Correct)
                //{
                //    resultDepto.Objects = permiso.Permisos;

                //}

            }

            //ML.Result getallEmpleados = _contextEmpleados.EmpleadosGetAll(Permiso.Empleado);
            //if (getallEmpleados.Correct)
            //{
            //    Permiso.Empleado.Empleados = getallEmpleados.Objects;


            //}



            return View(Permiso);
        }

        [HttpGet]
        public IActionResult CambiarEstado(int IdPermiso, int IdStatusPermiso)
        {

            var token = HttpContext.Request.Cookies["session"] ?? "";
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "LoginEmpleados");
            }

            var Rol = ObtenerRol(token);
            ViewBag.Rol = Rol;

            var IdEmplado = ObtenerId(token);
            if (IdEmplado == 0)
            {
                return RedirectToAction("Login", "LoginEmpleados");
            }



            ML.Permiso Permiso = new ML.Permiso();
            Permiso.StatusPermiso = new ML.StatusPermiso();
            Permiso.IdPermiso = IdPermiso;
            Permiso.StatusPermiso.IdStatusPermiso = IdStatusPermiso;
            Permiso.Empleado = new ML.Empleado();
            Permiso.Empleado.IdEmpleado = IdEmplado;

            ML.Result result = _contextSolicitud.CambiarEstado(Permiso);

            if (result.Correct)
            {
                TempData["Message"] = "Estado actualizado correctamente.";
            }

            return RedirectToAction("TablaSolicitudes");
        }


        [HttpGet]
        public IActionResult HistorialPermisos()
        {

            string token = HttpContext.Request.Cookies["session"] ?? "";
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "LoginEmpleados");
            }
            string rol = ObtenerRol(token);
            ViewBag.Rol = rol;
            ML.Permiso permiso = new ML.Permiso();
            ML.Result resultHistorial = _contextPermisos.HistorialPermisos();



            if (resultHistorial.Correct)
            {
                permiso.Permisos = resultHistorial.Objects;
            }

            return View(permiso);
        }



        public ML.Result GetById(int IdPermiso)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (var client = new HttpClient())
                {
                    //client.BaseAddress = new Uri("http://localhost:5252/api/");
                    client.BaseAddress = new Uri("http://localhost:2030/swagger");


                    string token = HttpContext.Request.Cookies["session"]!;

                    if (!string.IsNullOrEmpty(token))
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    }


                    var task = client.GetAsync($"EmpleadosAPI/PermisoGetById/{IdPermiso}");
                    task.Wait();

                    var taskResult = task.Result;

                    if (taskResult.IsSuccessStatusCode)
                    {
                        var readTask = taskResult.Content.ReadFromJsonAsync<ML.Result>();
                        readTask.Wait();
                        ML.Permiso permiso = new ML.Permiso();

                        permiso = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Permiso>(readTask.Result.Object.ToString());
                        result.Object = permiso;
                        result.Correct = true;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }


            return result;

        }
    }
}
