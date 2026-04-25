namespace GestionEmployes.DTOs;

public class EmpleadosDto
{
    public int Id {get; set;}
    public string Nombre {get; set;}= string.Empty;
    public string Email {get; set;}= string.Empty;
    public decimal Salario {get; set;}
    public DateTime FechaContrato {get; set;}
    public string Departamento {get; set;}= string.Empty;
}

public class CrearEmpleadosDto
{
    public string Nombre {get; set;}= string.Empty;
    public string Email {get; set;}= string.Empty;
    public decimal Salario {get; set;}
    public DateTime FechaContrato {get; set;}
    public int DepartamentoId {get; set;}
}
public class ActualizarEmpleadosDto
{
    public string Nombre {get; set;}= string.Empty;
    public string Email {get; set;}= string.Empty;
    public decimal Salario {get; set;}
    public int DepartamentoId {get; set;}
}

