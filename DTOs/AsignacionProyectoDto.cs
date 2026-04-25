namespace GestionEmployes.DTOs;

public class AsignacionProyectoDto
{
    public int Id { get; set; }
    public string EmpleadoNombre { get; set; } = string.Empty;
    public int EmpleadoId {get; set;}
    public string ProyectoNombre { get; set; } = string.Empty; 
    public int ProyectoId {get; set;}
    public decimal HorasAsignadas { get; set; }
}


public class CrearAsignacionProyectoDto
{
    public int EmpleadoId {get; set;}
    public int ProyectoId {get; set;}
    public decimal HorasAsignadas {get; set;}
}
public class ActualizarAsignacionProyectoDto
{
    public decimal HorasAsignadas { get; set; } // 👈 solo esto
}