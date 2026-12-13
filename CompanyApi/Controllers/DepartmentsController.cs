using CompanyApi.Dtos;
using CompanyApi.Mappings;
using CompanyApi.Models;
using CompanyApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyApi.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize(Roles = Roles.All)]
public class DepartmentsController : ControllerBase
{
    private readonly CompanyContext _db;
    public DepartmentsController(CompanyContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetAll() =>
        await _db.Departments.AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(MappingExtensions.ToDepartmentResponse)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentResponseDto>> GetById(int id)
    {
        var department = await FindDtoAsync(id);
        return department is null ? NotFound() : department;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DepartmentResponseDto>> Create(DepartmentRequestDto dto)
    {
        var department = new Department();
        dto.ApplyTo(department);
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, await FindDtoAsync(department.Id));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DepartmentResponseDto>> Update(int id, DepartmentRequestDto dto)
    {
        var department = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department is null) return NotFound();

        dto.ApplyTo(department);
        await _db.SaveChangesAsync();
        return Ok(await FindDtoAsync(id));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var department = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department is null) return NotFound();

        if (await _db.Employees.AnyAsync(e => e.DepartmentId == id))
            return Conflict(new { message = "Cannot delete a department that still has employees." });

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private Task<DepartmentResponseDto?> FindDtoAsync(int id) =>
        _db.Departments.AsNoTracking()
            .Where(d => d.Id == id)
            .Select(MappingExtensions.ToDepartmentResponse)
            .FirstOrDefaultAsync();
}
