namespace GestionEmployes.Services;

using GestionEmployes.DTOs;
using GestionEmployes.Models;
using GestionEmployes.Repositories;

public class ProyectoService

{
    private readonly IRepository<Proyecto> _repo;
    private readonly IRepository<Departamento> _deprepo;
    public ProyectoService(IRepository<Proyecto> repo, IRepository<Departamento> deprepo)
    {
        _repo = repo;
        _deprepo = deprepo;
    }


    private ProyectoDto ToDto(Proyecto p) => new ProyectoDto
    {
        Id = p.Id,
        Nombre = p.Nombre,
        FechaInicio = p.FechaInicio,
        FechaFin = p.FechaFin,
        Departamento = p.Departamento?.Nombre ?? "N/A"
    };

    public async Task<List<ProyectoDto>> GetAll()
    {
        var proyectos = await _repo.GetAll();
        return proyectos.Select(ToDto).ToList();
    }

    public async Task<ProyectoDto?> GetById(int id)
    {
        var proyecto = await _repo.GetById(id);
        return proyecto is null ? null : ToDto(proyecto);
    }

    public async Task<(bool success, string error, ProyectoDto?)> Crear(CrearProyectoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return (false, "El nombre es requerido", null);

        var departamento = await _deprepo.GetById(dto.DepartamentoId);
        if (departamento is null)
            return (false, "El departamento no existe", null);

    
    
        var proyecto = new Proyecto
        {
        Nombre = dto.Nombre,
        FechaInicio = dto.FechaInicio,
        FechaFin = dto.FechaFin,
        DepartamentoId = dto.DepartamentoId
        };

        await _repo.Add(proyecto);

        return (true, string.Empty, ToDto(proyecto));
    }

    public async Task<bool> Eliminar(int id)
    {
        var proyecto = await _repo.GetById(id);
        if (proyecto is null) return false;

        await _repo.Delete(proyecto);
        return true;
    }

    public async Task<ProyectoDto?> Actualizar(int id, ActualizarProyectoDto dto)
    {
        var proyecto = await _repo.GetById(id);
        if (proyecto is null) return null;

        proyecto.Nombre = dto.Nombre;
        proyecto.FechaInicio = dto.FechaInicio;
        proyecto.FechaFin = dto.FechaFin;
        

        await _repo.SaveChanges();

        return ToDto(proyecto);
    }
}