using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class DTOSPermisos
    {
        public int IdEmpleado { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public DateTime? FechaInicio { get; set; }
        public TimeOnly? HoraInicio { get; set; }
        public TimeOnly? HoraFin { get; set; }
        public string? Motivo { get; set; }
        public int IdStatusPermiso { get; set; }
        public int IdAutorizador { get; set; }
    }
    public class SolicitudGetAllDTO
    {
        public int IdPermiso { get; set; }
        public string? Nombre { get; set; }
        public int IdDepartamento { get; set; }
        public string? NombreDepartamento { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public string? Motivo { get; set; }
        public string? FechaPermiso { get; set; }
        public int IdStatusPermiso { get; set; }
    }
    public class ActualizarStatusDTO
    {
        public int IdPermiso { get; set; }
        public int IdStatusPermiso { get; set; }
        public int IdAutorizador { get; set; }

    }

    public class HistorialPermisoDTO
    {
        public int IdPermiso { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public string? FechaPermiso { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public int IdStatusPermiso { get; set; }

        public string? Descripcion { get; set; }
    }


    public class ActualizarPermiso
    {
        public int IdPermiso { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string? Motivo { get; set; }

    }

    public class PermisoGetById
    {
        public int IdPermiso { get; set; }
        public string? RangoFechaHora { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string? Motivo { get; set; }

    }
}
