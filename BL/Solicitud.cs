using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Solicitud
    {
        private readonly DL.FbatallaProgramacionNcapasContext _context;

        public Solicitud(DL.FbatallaProgramacionNcapasContext context)
        {
            _context = context;
        }


        public ML.Result SolicitudGetAll(ML.Permiso Permiso)
        {
            ML.Result result = new ML.Result();
            try
            {
                var Nombre = new SqlParameter("@Nombre", Permiso.Empleado?.Nombre ?? string.Empty);
                var IdDepartamento = new SqlParameter("@IdDepartamento", Permiso.Empleado?.Departamento?.IdDepartamento ?? (object)DBNull.Value);

                var query = _context.SolicitudGetAllDTO.FromSqlRaw("SolicitudesGetALL @Nombre, @IdDepartamento", Nombre, IdDepartamento).ToList();

                if (query.Count > 0)
                {
                    result.Objects = new List<object>();
                    foreach (var item in query)
                    {
                        ML.Permiso permiso = new ML.Permiso();
                        permiso.Empleado = new ML.Empleado();
                        permiso.Empleado.Departamento = new ML.Departamento();
                        permiso.StatusPermiso = new ML.StatusPermiso();

                        permiso.IdPermiso = item.IdPermiso;
                        permiso.Empleado.Nombre = item.Nombre;
                        permiso.Empleado.Departamento.IdDepartamento = item.IdDepartamento;
                        permiso.Empleado.Departamento.Descripcion = item.NombreDepartamento;
                        permiso.FechaSolicitud = (DateTime)item.FechaSolicitud!;
                        permiso.Motivo = item.Motivo;
                        permiso.FechaPermiso = item.FechaPermiso;
                        permiso.StatusPermiso.IdStatusPermiso = item.IdStatusPermiso;

                        result.Objects.Add(permiso);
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



        public ML.Result CambiarEstado(ML.Permiso Permiso)
        {
            ML.Result result = new ML.Result();

            try
            {
                var IdPermiso = new SqlParameter("@IdPermiso", Permiso.IdPermiso);
                var IdStatusPermiso = new SqlParameter("@IdStatusPermiso", Permiso.StatusPermiso!.IdStatusPermiso);
                var IdAutorizador = new SqlParameter("@@IdEmpleadoAutorizador", Permiso.Empleado!.IdEmpleado ?? (object)DBNull.Value);

                var query = _context.Database.ExecuteSqlRaw("ActualizarStatus @IdPermiso, @IdStatusPermiso, @@IdEmpleadoAutorizador ", IdPermiso, IdStatusPermiso, IdAutorizador);
                if (query > 0)
                {
                    result.Correct = true;
                    result.ErrorMessage = "Solicitud aprobada correctamente.";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

    }
}
