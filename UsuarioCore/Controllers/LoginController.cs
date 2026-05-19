using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PL.Controllers
{
    public class LoginController : Controller
    {
        private readonly BL.Login _context;

        public LoginController(BL.Login context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        public IActionResult Login(ML.Login login)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5252/");
                    //client.BaseAddress = new Uri("http://localhost:2030/swagger");


                    var response = client.PostAsJsonAsync("api/Login", login);
                    response.Wait();
                    var taskResult = response.Result;

                    if (taskResult.IsSuccessStatusCode)
                    {
                        var readTask = taskResult.Content.ReadAsStringAsync();

                        //string token = readTask.Result;  --ESTO LO GUARDA COMO JSON--

                        var json = readTask.Result;
                        var data = JsonConvert.DeserializeObject<dynamic>(json); //  > TODO ESTO LO GUARDA COMO STRING
                        string token = data!.token;                                  // EN ESTA LINEA LO HACE
                        string rol = data.rol;

                        HttpContext.Response.Cookies.Append("session", token,
                            new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTime.Now.AddMinutes(15) });

                        //HttpContext.Response.Cookies.Append("rol", rol,
                        //    new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTime.Now.AddMinutes(15) });

                        return RedirectToAction("TablaGetAll", "UsuarioMigration");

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
                        ViewBag.message = "Usario o contrasena incorrectos";
                        return View();
                    }

                }
                //return RedirectToAction("TablaGetAll", "UsuarioMigration");
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
                ViewBag.Message = "Erro al Iniciar Sesion ";
                return View();
            }



        }


        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("session");

            return RedirectToAction("Login");
        }

    }
}
