namespace GestionEmployes.Models;

using System.ComponentModel.DataAnnotations;

public class Proyecto
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int DepartamentoId { get; set; }
    public Departamento? Departamento { get; set; }
}
