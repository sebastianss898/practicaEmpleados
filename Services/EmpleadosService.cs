namespace GestionEmployes.Services;

using GestionEmployes.DTOs;
using GestionEmployes.Models;
using GestionEmployes.Repositories;

public class EmpleadosService
{
    private readonly IRepository<Empleado> _repo;
    private readonly IRepository<Departamento> _deprepo;
    public EmpleadosService(IRepository<Empleado> repo, IRepository<Departamento> deprepo)
    {
        _repo = repo;
        _deprepo = deprepo;
    }


    private EmpleadosDto ToDto(Empleado e) => new EmpleadosDto
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Email = e.Email,
        Salario = e.Salario,
        FechaContrato = e.FechaContrato,
        Departamento = e.Departamento?.Nombre ?? "N/A"
    };

    public async Task<List<EmpleadosDto>> GetAll()
    {
        var empleados = await _repo.GetAll();
        return empleados.Select(ToDto).ToList();
    }

    public async Task<EmpleadosDto?> GetById(int id)
    {
        var empleado = await _repo.GetById(id);
        return empleado is null ? null : ToDto(empleado);
    }

    public async Task<(bool success, string error, EmpleadosDto?)> Crear(CrearEmpleadosDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return (false, "El nombre es requerido", null);

        var departamento = await _deprepo.GetById(dto.DepartamentoId);
        if (departamento is null)
            return (false, "El departamento no existe", null);

        // 🔥 REGLA DE NEGOCIO
        var limite = departamento.Presupuesto * 0.4m;

        if (dto.Salario > limite)
            return (false, $"El salario no puede superar el 40% del presupuesto ({limite})", null);

        var empleado = new Empleado
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Salario = dto.Salario,
            FechaContrato = dto.FechaContrato,
            DepartamentoId = dto.DepartamentoId,
            Departamento = departamento
        };

        await _repo.Add(empleado);

        return (true, string.Empty, ToDto(empleado));
    }

    public async Task<bool> Eliminar(int id)
    {
        var empleado = await _repo.GetById(id);
        if (empleado is null) return false;

        await _repo.Delete(empleado);
        return true;
    }

    public async Task<EmpleadosDto?> Actualizar(int id, ActualizarEmpleadosDto dto)
    {
        var empleado = await _repo.GetById(id);
        if (empleado is null) return null;

        var departamento = await _deprepo.GetById(dto.DepartamentoId);
        if (departamento is null) return null;

        var limite = departamento.Presupuesto * 0.4m;

        if (dto.Salario > limite)
            return null; // o manejar error mejor si quieres

        empleado.Nombre = dto.Nombre;
        empleado.Email = dto.Email;
        empleado.Salario = dto.Salario;
        empleado.DepartamentoId = dto.DepartamentoId;
        empleado.Departamento = departamento;

        await _repo.SaveChanges();

        return ToDto(empleado);
    }
}