namespace GestionEmployes.Controllers;

using Microsoft.AspNetCore.Mvc;

using GestionEmployes.DTOs;
using GestionEmployes.Services;

[ApiController]
[Route("/empleados")]

public class EmpleadoController : ControllerBase

{
    public readonly EmpleadosService _services;

    public EmpleadoController (EmpleadosService service)
    {
        _services = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()=>
        Ok(await _services.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var empleado =await _services.GetById(id);
        return empleado is null ? NotFound() : Ok(empleado);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearEmpleadosDto dto)
    {
        var (success, error, empleado) = await _services.Crear(dto);
        if (!success) return BadRequest(error);
        return Created($"/empleado/{empleado!.Id}", empleado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _services.Eliminar(id);
        return eliminado ? NoContent() : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarEmpleadosDto dto)
    {
        var empleado = await _services.Actualizar(id, dto);
        return empleado is null ? NotFound() : Ok(empleado);
    }

}