using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class LoginEmpleadoDTO
    {
        //TABLA USUARIO
        public int IdUsuario { get; set; }
        public string? NombreUsuario { get; set; }
        public string? PasswordHash { get; set; }
        public bool? Status { get; set; }

        //FIN TABLA USUARIO

        //TABLA PUESTO
        public string? Puesto { get; set; }
        //TABLA PUESTO




        //TABLA EMPLEADOS//
        public int IdEmpleado { get; set; }
        public string? Nombre { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? RFC { get; set; }
        public string? NSS { get; set; }
        public string? CURP { get; set; }
        public DateTime FechaIngreso { get; set; }


        //DEPARTAMENTO
        public string? Departamento { get; set; }
        //FIN DEPARTAMENTO
        public decimal? SalarioBase { get; set; }
        public int NoFaltas { get; set; }









    }
}
