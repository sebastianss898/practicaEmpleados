namespace GestionEmployes.Models;

using System.ComponentModel.DataAnnotations;

public class AsignacionProyecto
{
    public int Id {get; set;}
    public int EmpleadoId {get; set;}
    public Empleado? Empleado {get; set;}
    [Required]
    public int ProyectoId {get; set;}
    public Proyecto? Proyecto {get; set;}
    public decimal HorasAsignadas {get; set;}
}