namespace GestionEmployes.Models;

using System.ComponentModel.DataAnnotations;

public class Empleado
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public decimal Salario { get; set; }

    public DateTime FechaContrato { get; set; }

    public int DepartamentoId { get; set; }

    public Departamento? Departamento { get; set; }
}