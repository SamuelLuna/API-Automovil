// Controllers/AutomovilController.cs
using AutomovilAPI.Dto;
using AutomovilAPI.Models;
using AutomovilAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutomovilAPI.Controllers
{
    [ApiController]
    [Route("api/v1/automovil")]
    public class AutomovilController : ControllerBase
    {
           private readonly IAutomovilService _service;
    public AutomovilController(IAutomovilService service) => _service = service;

    // POST /api/v1/automovil
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AutomovilCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var entity = new Automovil
        {
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Color = dto.Color,
            Fabricacion = dto.Fabricacion,
            NumeroMotor = dto.NumeroMotor,
            NumeroChasis = dto.NumeroChasis
        };

        var (Success, Error, Created) = await _service.CreateAsync(entity);
        if (!Success) return BadRequest(new { error = Error });

        return CreatedAtAction(nameof(GetById), new { id = Created!.Id }, Created);
    }

    // DELETE /api/v1/automovil/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (Success, Error) = await _service.DeleteAsync(id);
        if (!Success) return NotFound(new { error = Error });
        return Ok(new { message = "Automóvil eliminado" });
    }

    // PUT /api/v1/automovil/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AutomovilUpdateDto dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null) return NotFound(new { error = "Automóvil no encontrado" });

        // Aplicamos los cambios permitiendo campos nulos en dto
        existing.Marca = dto.Marca ?? existing.Marca;
        existing.Modelo = dto.Modelo ?? existing.Modelo;
        existing.Color = dto.Color ?? existing.Color;
        existing.Fabricacion = dto.Fabricacion ?? existing.Fabricacion;
        existing.NumeroMotor = dto.NumeroMotor ?? existing.NumeroMotor;
        existing.NumeroChasis = dto.NumeroChasis ?? existing.NumeroChasis;

        var (Success, Error, Updated) = await _service.UpdateAsync(existing);
        if (!Success) return BadRequest(new { error = Error });
        return Ok(Updated);
    }

    // GET /api/v1/automovil/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var a = await _service.GetByIdAsync(id);
        if (a == null) return NotFound(new { error = "Automóvil no encontrado" });
        return Ok(a);
    }

    // GET /api/v1/automovil/chasis/{numeroChasis}
    [HttpGet("chasis/{numeroChasis}")]
    public async Task<IActionResult> GetByChasis(string numeroChasis)
    {
        var a = await _service.GetByChasisAsync(numeroChasis);
        if (a == null) return NotFound(new { error = "Automóvil no encontrado" });
        return Ok(a);
    }

    // GET /api/v1/automovil
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(list);
    }
}
}
