using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{

    public class Login
    {

        private readonly DL.FbatallaProgramacionNcapasContext _context;

        public Login(DL.FbatallaProgramacionNcapasContext context)
        {
            _context = context;
        }
        public ML.Result LOGIN(ML.Login Login)
        {
            ML.Result result = new ML.Result();

            try
            {
                var Email = new SqlParameter("@Email", Login.Email ?? (object)DBNull.Value);
                var Password = new SqlParameter("@Password", Login.Password ?? (object)DBNull.Value);

                var query = _context.LOGINNDTO.FromSqlRaw("LOGINN @Email, @Password", Email, Password).AsEnumerable().FirstOrDefault();

                if (query != null)
                {
                    ML.Usuario usuario = new ML.Usuario();
                    usuario.Rol = new ML.Rol();
                    usuario.Direccion = new ML.Direccion();
                    usuario.Direccion.Colonia = new ML.Colonia();
                    usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                    usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();

                    usuario.IdUsuario = query.IdUsuario;
                    usuario.UserName = query.UserName;
                    usuario.Nombre = query.UsuarioNombre;
                    usuario.ApellidoPaterno = query.ApellidoPaterno;
                    usuario.ApellidoMaterno = query.ApellidoMaterno;
                    usuario.Email = query.Email;
                    usuario.Password = query.Password;
                    usuario.Sexo = query.Sexo;
                    usuario.Telefono = query.Telefono;
                    usuario.Celular = query.Celular;
                    usuario.FechaNacimiento = Convert.ToString(query.FechaNacimiento);
                    usuario.CURP = query.CURP;
                    usuario.Imagen = query.Imagen ?? new byte[0];

                    usuario.Rol.IdRol = query.IdRol ?? 0;
                    usuario.Rol.Nombre = query.RolNombre ?? "";

                    usuario.Direccion.IdDireccion = query.IdDireccion ?? 0;
                    usuario.Direccion.Calle = query.Calle ?? "";
                    usuario.Direccion.NumeroInterior = query.NumeroInterior ?? "";
                    usuario.Direccion.NumeroExterior = query.NumeroExterior ?? "";

                    usuario.Direccion.Colonia.IdColonia = query.IdColonia ?? 0;
                    usuario.Direccion.Colonia.Nombre = query.ColoniaNombre ?? "";

                    usuario.Direccion.Colonia.Municipio.IdMunicipio = query.IdMunicipio ?? 0;
                    usuario.Direccion.Colonia.Municipio.Nombre = query.MunicipioNombre ?? "";

                    usuario.Direccion.Colonia.Municipio.Estado.IdEstado = query.IdEstado ?? 0;
                    usuario.Direccion.Colonia.Municipio.Estado.Nombre = query.EstadoNombre ?? "";

                    result.Object = usuario;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Usuario o contraseña incorrectos";
                }
                result.Correct = true;
            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
                result.Ex = Ex;
            }

            return result;
        }
    }
}
