using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PL.Controllers
{
    public class LoginEmpleadosController : Controller
    {
        private readonly BL.LoginEmpleado _loginEmpleado;

        public LoginEmpleadosController(BL.LoginEmpleado loginEmpleado)
        {
            _loginEmpleado = loginEmpleado;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult Login(ML.LoginEmpleado login)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (var client = new HttpClient())
                {
                    //client.BaseAddress = new Uri("http://localhost:5252/api/");
                    client.BaseAddress = new Uri("http://localhost:2030/swagger");

                    var response = client.PostAsJsonAsync("api/LoginEmpleados", login);
                    response.Wait();
                    var taskResult = response.Result;

                    if (taskResult.IsSuccessStatusCode)
                    {
                        var readTask = taskResult.Content.ReadAsStringAsync();

                        //string token = readTask.Result;  --ESTO LO GUARDA COMO JSON--

                        var json = readTask.Result;
                        var data = JsonConvert.DeserializeObject<dynamic>(json); //  > TODO ESTO LO GUARDA COMO STRING
                        string token = data!.token;                                  // EN ESTA LINEA LO HACE


                        HttpContext.Response.Cookies.Append("session", token,
                            new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTime.Now.AddMinutes(15) });
                        return RedirectToAction("CardsGetAll", "Empleados");

                            //Response.Cookies.Append("rol", rol, new CookieOptions
                            //{
                            //});
                        //HttpContext.Session.SetString("JWToken", token);


                        //result.Correct = true;

                        //foreach (var item in readTask.Result.Objects)
                        //{
                        //    ML.Usuario usuario = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Usuario>(item.ToString());
                        //    result.Objects.Add(usuario);
                        //    //return usuario;
                        //}
                        //var json = readTask.Result;
                        //var data = JsonConvert.DeserializeObject<ML.Result>(json.ToString());

                        //string token = data.token;
                        //return RedirectToAction("TablaGetAll", "UsuarioMigration");

                    }
                    else
                    {
                        ViewBag.message = "Usuario o contrasena incorrectos";
                        return View();
                    }

                }
                //return RedirectToAction("TablaGetAll", "UsuarioMigration");
            }
            catch (Exception e)
            {
                result.Correct = false;
                //result.ErrorMessage = e.Message;
                ViewBag.Message = "Erro al Iniciar Sesion " + e.Message;
                return View();
            }


            //return RedirectToAction("TablaGetAll", "UsuarioMigration");



        }


    }
}
