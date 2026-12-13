using System.Linq.Expressions;
using CompanyApi.Dtos;
using CompanyApi.Models;

namespace CompanyApi.Mappings;

public static class MappingExtensions
{
    public static readonly Expression<Func<Employee, EmployeeResponseDto>> ToEmployeeResponse = e => new EmployeeResponseDto
    {
        Id = e.Id, Name = e.Name, Email = e.Email, Salary = e.Salary,
        DepartmentId = e.DepartmentId, DepartmentName = e.Department.Name
    };

    public static readonly Expression<Func<Department, DepartmentResponseDto>> ToDepartmentResponse = d => new DepartmentResponseDto
    {
        Id = d.Id, Name = d.Name, Description = d.Description, EmployeesCount = d.Employees.Count
    };

    public static void ApplyTo(this EmployeeRequestDto dto, Employee e)
    {
        e.Name = dto.Name.Trim();
        e.Email = dto.Email.Trim();
        e.Salary = dto.Salary!.Value;
        e.DepartmentId = dto.DepartmentId!.Value;
    }

    public static void ApplyTo(this DepartmentRequestDto dto, Department d)
    {
        d.Name = dto.Name.Trim();
        d.Description = dto.Description;
    }
}
