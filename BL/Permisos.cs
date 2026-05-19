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
    public class Permisos
    {
        private readonly DL.FbatallaProgramacionNcapasContext _context;

        public Permisos(DL.FbatallaProgramacionNcapasContext context)
        {
            _context = context;
        }


        public ML.Result CrearPermiso(ML.Permiso Permiso)
        {
            ML.Result result = new ML.Result();


            try
            {
                var IdEmpleado = new SqlParameter("@IdEmpleado", Permiso.Empleado?.IdEmpleado ?? (object)DBNull.Value);
                var FechaSolicitud = new SqlParameter("@FechaSolicitud", Permiso.FechaSolicitud);
                var FechaInicio = new SqlParameter("@FechaInicio", Permiso.FechaInicio);
                var FechaFin = new SqlParameter("@FechaFin", Permiso.FechaFin);
                var HoraInicio = new SqlParameter("@HoraInicio", Permiso.HoraInicio);
                var HoraFin = new SqlParameter("@HoraFin", Permiso.HoraFin);
                var Motivo = new SqlParameter("@Motivo", Permiso.Motivo ?? (object)DBNull.Value);
                var IdStatusPermiso = new SqlParameter("@IdStatusPermiso", Permiso.StatusPermiso?.IdStatusPermiso);
                var IdAutorizador = new SqlParameter("@IdAutorizador", Permiso.Empleado?.IdEmpleado ?? (object)DBNull.Value);



                var query = _context.Database.ExecuteSqlRaw("CreacionPermiso @IdEmpleado, @FechaSolicitud, @FechaInicio, @FechaFin, @HoraInicio, @HoraFin, @Motivo, @IdStatusPermiso, @IdAutorizador",
                    IdEmpleado, FechaSolicitud, FechaInicio, FechaFin, HoraInicio, HoraFin, Motivo, IdStatusPermiso, IdAutorizador);


                if (query > 0)
                {
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se pudo crear el permiso.";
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


        public ML.Result HistorialPermisos()
        {
            ML.Result result = new ML.Result();

            try
            {
                var query = _context.HistorialPermisoDTO.FromSqlRaw("HistorialPermiso").ToList();

                if (query.Count > 0)
                {
                    result.Objects = new List<object>();

                    foreach (var item in query)
                    {
                        ML.Permiso permiso = new ML.Permiso();
                        permiso.StatusPermiso = new ML.StatusPermiso();

                        permiso.IdPermiso = item.IdPermiso;
                        permiso.FechaSolicitud = Convert.ToDateTime(item.FechaSolicitud);
                        permiso.FechaPermiso = item.FechaPermiso;
                        permiso.HoraInicio = (TimeSpan)item.HoraInicio!;
                        permiso.HoraFin = (TimeSpan)item.HoraFin!;
                        permiso.StatusPermiso.IdStatusPermiso = item.IdStatusPermiso;
                        permiso.StatusPermiso.Descripcion = item.Descripcion;


                        result.Objects.Add(permiso);
                    }
                    result.Correct = true;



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


        public ML.Result ActualizarPermiso(ML.Permiso Permiso)
        {
            ML.Result result = new ML.Result();
            try
            {
                var Id = new SqlParameter("@IdPermiso", Permiso.IdPermiso);
                var FechaSolicitud = new SqlParameter("@FechaSolicitud", Permiso.FechaSolicitud);
                var FechaInicio = new SqlParameter("@FechaInicio", Permiso.FechaInicio);
                var FechaFin = new SqlParameter("@FechaFin", Permiso.FechaFin);
                var HoraInicio = new SqlParameter("@HoraInicio", Permiso.HoraFin);
                var HoraFin = new SqlParameter("@HoraFin", Permiso.HoraFin);
                var Motivo = new SqlParameter("@Motivo", Permiso.Motivo);

                var query = _context.Database.ExecuteSqlRaw("ActualizarPermiso @IdPermiso, @FechaSolicitud, @FechaInicio ,@FechaFin, @HoraInicio, @HoraFin, @Motivo  ", Id, FechaSolicitud, FechaInicio, FechaFin, HoraInicio, HoraFin, Motivo);
                if (query > 0)
                {
                    result.Correct = true;


                }
            }
            catch (Exception E)
            {
                result.Correct = false;
                result.Ex = E;
                result.ErrorMessage = E.Message;
            }

            return result;
        }

        public ML.Result PermisoGetById(int IdPermiso)
        {
            ML.Result result = new ML.Result();

            try
            {
                var Id = new SqlParameter("@IdPermiso", IdPermiso);


                var query = _context.PermisoGetById.FromSqlRaw("PermisoGetById @IdPermiso", Id).AsEnumerable().FirstOrDefault();

                if (query != null)
                {
                    ML.Permiso permiso = new ML.Permiso();
                    permiso.IdPermiso = query.IdPermiso;
                    permiso.RangoFechaHora = permiso.RangoFechaHora = $"{query.FechaInicio:yyyy-MM-dd} to {query.FechaFin:yyyy-MM-dd}";
                    permiso.HoraInicio = (TimeSpan)query.HoraInicio;
                    permiso.HoraFin = (TimeSpan)query.HoraFin;
                    permiso.Motivo = query.Motivo;

                    result.Object = permiso;

                    result.Correct = true;
                }
            }
            catch (Exception ex)
            {

            }


            return result;
        }

    }
}
