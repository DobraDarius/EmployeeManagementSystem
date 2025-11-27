using System;
using System.Collections.Generic;
using System.Text;

using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface IEmployeeRepository
{
    // Entity Framework methods (basic CRUD)
    Task<Employee?> GetByIdAsync(int id);
    Task<List<Employee>> GetAllAsync();
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);

    // Raw SQL methods (complex operations)
    Task<List<Employee>> GetHighSalaryEmployeesAsync(decimal minSalary);
    Task<decimal> GetDepartmentSalarySummaryAsync(int departmentId);
    Task<List<Employee>> SearchEmployeesAsync(string searchTerm);
    Task<bool> EmployeeExistsAsync(string email);
}
