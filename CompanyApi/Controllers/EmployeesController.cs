using CompanyApi.Dtos;
using CompanyApi.Mappings;
using CompanyApi.Models;
using CompanyApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyApi.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize(Roles = Roles.All)]
public class EmployeesController : ControllerBase
{
    private readonly CompanyContext _db;
    public EmployeesController(CompanyContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAll() =>
        await _db.Employees.AsNoTracking()
            .OrderBy(e => e.Id)
            .Select(MappingExtensions.ToEmployeeResponse)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> GetById(int id)
    {
        var employee = await FindDtoAsync(id);
        return employee is null ? NotFound() : employee;
    }

    [HttpGet("department/{departmentId:int}")]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetByDepartment(int departmentId)
    {
        if (!await _db.Departments.AnyAsync(d => d.Id == departmentId))
            return NotFound();

        return await _db.Employees.AsNoTracking()
            .Where(e => e.DepartmentId == departmentId)
            .Select(MappingExtensions.ToEmployeeResponse)
            .ToListAsync();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EmployeeResponseDto>> Create(EmployeeRequestDto dto)
    {
        var error = await ValidateAsync(dto, null);
        if (error is not null) return error;

        var employee = new Employee();
        dto.ApplyTo(employee);
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, await FindDtoAsync(employee.Id));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<EmployeeResponseDto>> Update(int id, EmployeeRequestDto dto)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null) return NotFound();

        var error = await ValidateAsync(dto, id);
        if (error is not null) return error;

        dto.ApplyTo(employee);
        await _db.SaveChangesAsync();
        return Ok(await FindDtoAsync(id));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null) return NotFound();

        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private Task<EmployeeResponseDto?> FindDtoAsync(int id) =>
        _db.Employees.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(MappingExtensions.ToEmployeeResponse)
            .FirstOrDefaultAsync();

    private async Task<ActionResult?> ValidateAsync(EmployeeRequestDto dto, int? currentId)
    {
        if (!await _db.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
            return BadRequest(new { message = "DepartmentId does not exist." });

        var email = dto.Email.Trim();
        if (await _db.Employees.AnyAsync(e => e.Email == email && e.Id != currentId))
            return Conflict(new { message = "Email is already used by another employee." });

        return null;
    }
}
