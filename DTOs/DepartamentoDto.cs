namespace GestionEmployes.DTOs;

public class DepartamentoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
}

public class CrearDepartamentoDto
{
    public string Nombre { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
}

public class ActualizarDepartamentoDto
{
    public decimal Presupuesto { get; set; }
}