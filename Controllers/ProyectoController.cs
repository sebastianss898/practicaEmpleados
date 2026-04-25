namespace GestionEmployes.Controllers;

using Microsoft.AspNetCore.Mvc;

using GestionEmployes.DTOs;
using GestionEmployes.Services;

[ApiController]
[Route("/proyectos")]

public class ProyectoController : ControllerBase
{
    private readonly ProyectoService _services;

    public ProyectoController (ProyectoService service)
    {
        _services = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()=>
        Ok(await _services.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var proyecto =await _services.GetById(id);
        return proyecto is null ? NotFound() : Ok(proyecto);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearProyectoDto dto)
    {
        var (success, error, proyecto) = await _services.Crear(dto);
        if (!success) return BadRequest(error);
        return Created($"/proyecto/{proyecto!.Id}", proyecto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var proyecto = await _services.Eliminar(id);
        return proyecto ? NoContent() : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarProyectoDto dto)
    {
        var proyecto = await _services.Actualizar(id, dto);
        return proyecto is null ? NotFound() : Ok(proyecto);
    }
}

