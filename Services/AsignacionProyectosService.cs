namespace GestionEmployes.Services;

using System.Reflection.Metadata.Ecma335;
using GestionEmployes.DTOs;
using GestionEmployes.Models;
using GestionEmployes.Repositories;

public class AsignacionProyectosService
{
    private readonly IRepository<AsignacionProyecto> _repo;

    public AsignacionProyectosService(IRepository<AsignacionProyecto> repo)
    {
        _repo = repo;
    }

    private AsignacionProyectoDto ToDto(AsignacionProyecto asp) => new AsignacionProyectoDto
    {
        Id = asp.Id,
        EmpleadoNombre = asp.Empleado?.Nombre ?? "N/A",
        EmpleadoId = asp.EmpleadoId,
        ProyectoNombre = asp.Proyecto?.Nombre ?? "N/A",
        ProyectoId = asp.ProyectoId,
        HorasAsignadas = asp.HorasAsignadas
    };

    public async Task<List<AsignacionProyectoDto>> GetAll()
    {
        var asignacion = await _repo.GetAll();
        return asignacion.Select(ToDto).ToList();
    }

    public async Task<AsignacionProyectoDto?> GetById(int id)
    {
        var asignacion = await _repo.GetById(id);
        return asignacion is null ? null : ToDto(asignacion);
    }

    public async Task<(bool success, string error, AsignacionProyectoDto?)> Crear(CrearAsignacionProyectoDto dto)
    {
        if (dto.HorasAsignadas <= 0)
            return (false, "Las horas asignadas deben ser mayores a 0", null);

        var asignacion = new AsignacionProyecto
        {
            EmpleadoId = dto.EmpleadoId,
            ProyectoId = dto.ProyectoId,
            HorasAsignadas = dto.HorasAsignadas
        };

        await _repo.Add(asignacion);

        return (true, string.Empty, ToDto(asignacion));
    }
    public async Task<bool> Eliminar(int id)
    {
        var asignacion = await _repo.GetById(id);
        if (asignacion is null) return false;

        await _repo.Delete(asignacion);
        return true;
    }


    public async Task<AsignacionProyectoDto?> Actualizar(int id, ActualizarAsignacionProyectoDto dto)
    {
        var asignacion = await _repo.GetById(id);
        if (asignacion is null) return null;

        asignacion.HorasAsignadas = dto.HorasAsignadas;
        await _repo.SaveChanges();

        return ToDto(asignacion);
    }

}