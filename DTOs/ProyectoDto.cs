namespace GestionEmployes.DTOs;

public class ProyectoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int DepartamentoId { get; set; }
    public string Departamento {get; set;}= string.Empty;
}

public class CrearProyectoDto
{
    
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int DepartamentoId { get; set; }
}

public class ActualizarProyectoDto
{
    
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}