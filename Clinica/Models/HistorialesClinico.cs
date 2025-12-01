using System;
using System.Collections.Generic;

namespace Clinica.Models;

public partial class HistorialesClinico
{
    public int HistorialId { get; set; }

    public int PacienteId { get; set; }

    public DateOnly FechaApertura { get; set; }

    public string? Alergias { get; set; }

    public string? AntecedentesFamiliares { get; set; }

    public virtual ICollection<Atencione> Atenciones { get; set; } = new List<Atencione>();

    public virtual Paciente Paciente { get; set; } = null!;
}
