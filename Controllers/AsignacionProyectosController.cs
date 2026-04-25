namespace GestionEmployes.Controllers;

using Microsoft.AspNetCore.Mvc;

using GestionEmployes.DTOs;
using GestionEmployes.Services;

[ApiController]
[Route("/asignacion")]

public class AsignacionProyectosController : ControllerBase
{
    private readonly AsignacionProyectosService _services;

    public AsignacionProyectosController (AsignacionProyectosService service)
    {
        _services = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()=>
        Ok(await _services.GetAll());

    public async Task<IActionResult> GetById(int id)
    {
        var asignacion =await _services.GetById(id);
        return asignacion is null ? NotFound() : Ok(asignacion);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearAsignacionProyectoDto dto)
    {
        var (success, error, asignacion) = await _services.Crear(dto);
        if (!success) return BadRequest(error);
        return Created($"/asignacion/{asignacion!.Id}", asignacion);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var asignacion = await _services.Eliminar(id);
        return asignacion ? NoContent() : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarAsignacionProyectoDto dto)
    {
        var asignacion = await _services.Actualizar(id, dto);
        return asignacion is null ? NotFound() : Ok(asignacion);
    }
}
