using System;
using System.Collections.Generic;

namespace Clinica.Models;

public partial class Atencione
{
    public int AtencionId { get; set; }

    public int HistorialId { get; set; }

    public int? CitaId { get; set; }

    public DateTime FechaAtencion { get; set; }

    public string MotivoConsulta { get; set; } = null!;

    public string Diagnostico { get; set; } = null!;

    public string? Tratamiento { get; set; }

    public virtual Cita? Cita { get; set; }

    public virtual HistorialesClinico Historial { get; set; } = null!;
}
