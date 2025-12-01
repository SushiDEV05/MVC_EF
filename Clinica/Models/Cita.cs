using System;
using System.Collections.Generic;

namespace Clinica.Models;

public partial class Cita
{
    public int CitaId { get; set; }

    public int PacienteId { get; set; }

    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public virtual ICollection<Atencione> Atenciones { get; set; } = new List<Atencione>();

    public virtual Paciente Paciente { get; set; } = null!;
}
