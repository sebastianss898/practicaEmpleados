namespace GestionEmployes.Models;

using System.ComponentModel.DataAnnotations;

public class Departamento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
}
