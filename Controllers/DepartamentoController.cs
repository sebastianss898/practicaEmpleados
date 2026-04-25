namespace GestionEmployes.Controllers;

using Microsoft.AspNetCore.Mvc;

using GestionEmployes.DTOs;
using GestionEmployes.Services;

[ApiController]
[Route("/departamentos")]

public class DepartamentoController : ControllerBase
{
    private readonly DepartamentoService _services;

    public DepartamentoController (DepartamentoService service)
    {
        _services = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()=>
        Ok(await _services.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var departamento =await _services.GetById(id);
        return departamento is null ? NotFound() : Ok(departamento);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearDepartamentoDto dto)
    {
        var (success, error, departamento) = await _services.Crear(dto);
        if (!success) return BadRequest(error);
        return Created($"/departamentos/{departamento!.Id}", departamento);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _services.Eliminar(id);
        return eliminado ? NoContent() : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarDepartamentoDto dto)
    {
        var departamento = await _services.Actualizar(id, dto);
        return departamento is null ? NotFound() : Ok(departamento);
    }

}