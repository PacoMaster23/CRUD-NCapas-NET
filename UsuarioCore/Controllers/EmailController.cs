using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using System.Net.Mime;

namespace PL.Controllers
{
    public class EmailController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public EmailController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Enviar(ML.Permiso Permiso, string linkUrl) 
        {

            try
            {

                // Leer configuración del appsettings.json
                string correo = _configuration["CredencialesEmail:Email"] ?? "";
                string password = _configuration["CredencialesEmail:Password"] ?? "";
                string host = _configuration["SmtpSettings:Host"] ?? "";
                int port = int.Parse(_configuration["SmtpSettings:Port"]);
                bool ssl = bool.Parse(_configuration["SmtpSettings:SSL"]);


                // Leer plantilla HTML
                string path = Path.Combine(_env.ContentRootPath, "wwwroot", "css", "Clock.html");
                string pathIMG = Path.Combine(_env.ContentRootPath, "wwwroot", "css");
                string body = System.IO.File.ReadAllText(path);

                body = body.Replace("{{NombreUsuario}}", Permiso.Empleado?.Nombre);
                body = body.Replace("{{FECHA}}", Permiso.RangoFechaHora);
                body = body.Replace("{{LINK}}", linkUrl);

                AlternateView altView = AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html);

                string imageSource = Path.Combine(pathIMG, "IMG", "Clock.png");
                LinkedResource PictureRes = new LinkedResource(imageSource, MediaTypeNames.Image.Png);
                PictureRes.ContentId = "Clock.png";
                altView.LinkedResources.Add(PictureRes);


                using (var smtp = new SmtpClient(host, port))
                {
                    smtp.Credentials = new NetworkCredential(correo, password);
                    smtp.EnableSsl = true;

                    using (var mensaje = new MailMessage())
                    {
                        mensaje.From = new MailAddress(correo, "Francisco");
                        mensaje.To.Add("falfonsob01@outlook.com");
                        mensaje.CC.Add("jguevaraflores3@gmail.com");
                        mensaje.Subject = "Solicitud de Permiso";
                        mensaje.AlternateViews.Add(altView);
                        mensaje.Body = body;
                        mensaje.IsBodyHtml = true;

                        smtp.Send(mensaje);
                    }
                }

                ViewBag.Mensaje = "Correo enviado correctamente";

            }
            catch (Exception ex)
            {
                ViewBag.Message = "Ocurrio un error" + ex.Message;
            }





            return View();
        }
    }
}
