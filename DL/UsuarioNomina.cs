using System;
using System.Collections.Generic;

namespace DL;

public partial class UsuarioNomina
{
    public int IdUsuario { get; set; }

    public int? IdEmpleado { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool? Status { get; set; }

    public int? IdPuesto { get; set; }

    public virtual Puesto? IdPuestoNavigation { get; set; }
}
