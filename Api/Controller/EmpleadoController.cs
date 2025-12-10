using PracticaDDD.Application.Interfaces;
using PracticaDDD.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace PracticaDDD.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class EmpleadoController : ControllerBase
{
    private readonly IEmpleadoService _service;

    public EmpleadoController(IEmpleadoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var emp = await _service.GetById(id);
        return emp == null ? NotFound() : Ok(emp);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Empleado emp)
    {
        var nuevo = await _service.Add(emp);
        return CreatedAtAction(nameof(Get), new { id = nuevo.CodEmpleado }, nuevo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Empleado emp)
    {
        if (id != emp.CodEmpleado) return BadRequest();
        return Ok(await _service.Update(emp));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool eliminado = await _service.Delete(id);
        return eliminado ? Ok() : NotFound();
    }
}
