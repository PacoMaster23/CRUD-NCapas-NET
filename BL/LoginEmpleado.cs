using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class LoginEmpleado
    {
        private readonly DL.FbatallaProgramacionNcapasContext _context;

        public LoginEmpleado(DL.FbatallaProgramacionNcapasContext context)
        {
            _context = context;
        }


        public ML.Result Login(ML.LoginEmpleado Login)
        {
            ML.Result result = new ML.Result();

            try
            {
                var nombreUsuario = new SqlParameter("@NombreUsuario", Login.NombreUsuario);
                var passwordHash = new SqlParameter("@PasswordHash", Login.PasswordHash);


                var query = _context.LoginEmpleadoDTO.FromSqlRaw("LoginNomina @NombreUsuario, @PasswordHash", nombreUsuario, passwordHash).AsEnumerable().FirstOrDefault();

                if (query != null)
                {
                    ML.UsuarioNomina usuarioNomina = new ML.UsuarioNomina();
                    usuarioNomina.Puesto = new ML.Puesto();
                    usuarioNomina.Empleado = new ML.Empleado();
                    usuarioNomina.Empleado.Departamento = new ML.Departamento();
                    usuarioNomina.IdUsuario = query.IdUsuario;
                    usuarioNomina.NombreUsuario = query.NombreUsuario;
                    usuarioNomina.PasswordHash = query.PasswordHash;
                    usuarioNomina.Status = query.Status;

                    usuarioNomina.Puesto.Descripcion = query.Puesto;

                    usuarioNomina.Empleado.IdEmpleado = query.IdEmpleado;
                    usuarioNomina.Empleado.Nombre = query.Nombre;
                    usuarioNomina.Empleado.ApellidoPaterno = query.ApellidoPaterno;
                    usuarioNomina.Empleado.ApellidoMaterno = query.ApellidoMaterno;
                    usuarioNomina.Empleado.FechaNacimiento = query.FechaNacimiento;
                    usuarioNomina.Empleado.RFC = query.RFC;
                    usuarioNomina.Empleado.NSS = query.NSS;
                    usuarioNomina.Empleado.CURP = query.CURP;
                    usuarioNomina.Empleado.FechaIngreso = query.FechaIngreso;

                    usuarioNomina.Empleado.Departamento.Descripcion = query.Departamento;

                    usuarioNomina.Empleado.SalarioBase = query.SalarioBase;
                    usuarioNomina.Empleado.NoFaltas = query.NoFaltas;

                    result.Object = usuarioNomina;
                    result.Correct = true;
                }


            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.ErrorMessage = Ex.Message;
                Debug.WriteLine(Ex.Message);
            }




            return result;
        }

    }

}
