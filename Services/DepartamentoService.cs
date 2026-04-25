namespace GestionEmployes.Services;

using GestionEmployes.DTOs;
using GestionEmployes.Models;
using GestionEmployes.Repositories;

public class DepartamentoService
{
    private readonly IRepository<Departamento> _repo;
    public DepartamentoService(IRepository<Departamento> repo)
    {
        _repo = repo;
    }


    private DepartamentoDto ToDto(Departamento d) => new DepartamentoDto
    {
        Id = d.Id,
        Nombre = d.Nombre,
        Presupuesto = d.Presupuesto
    };

    public async Task<List<DepartamentoDto>> GetAll()
    {
        var departamentos =await _repo.GetAll();
        return departamentos.Select(ToDto).ToList();
    }

    public async Task<DepartamentoDto?> GetById(int id)
    {
        var departamento = await _repo.GetById(id);
        return departamento is null ? null : ToDto(departamento);
    }

    public async Task<(bool success, string error, DepartamentoDto?)> Crear(CrearDepartamentoDto dto)
    {
        if (string.IsNullOrEmpty(dto.Nombre))
        return (false, "El Nombre es requerido", null);

        var departamento = new Departamento
        {
            Nombre = dto.Nombre,
            Presupuesto = dto.Presupuesto
        };
        await _repo.Add(departamento);
        return (true, string.Empty, ToDto(departamento));
    }

    public async Task<bool> Eliminar(int id)
    {
        var departamento = await _repo.GetById(id);
        if (departamento is null) return false;
        
        await _repo.Delete(departamento);
        return true;
    }

    public async Task<DepartamentoDto?> Actualizar(int id, ActualizarDepartamentoDto dto)
    {
        var departamento = await _repo.GetById(id);
        if (departamento is null) return null;

        departamento.Presupuesto = dto.Presupuesto;

        await _repo.SaveChanges();
        return ToDto(departamento);
    }
}