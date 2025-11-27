using System;
using System.Collections.Generic;
using System.Text;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        _logger.LogInformation("Getting all employees");
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        _logger.LogInformation("Getting employee with ID: {EmployeeId}", id);
        return await _employeeRepository.GetByIdAsync(id);
    }

    public async Task AddEmployeeAsync(Employee employee)
    {
        // Business logic validation
        if (employee.Salary < 0)
            throw new ArgumentException("Salary cannot be negative");

        if (string.IsNullOrWhiteSpace(employee.Email))
            throw new ArgumentException("Email is required");

        _logger.LogInformation("Adding new employee: {EmployeeName}", employee.FullName);
        await _employeeRepository.AddAsync(employee);
    }

    public async Task UpdateEmployeeAsync(Employee employee)
    {
        _logger.LogInformation("Updating employee: {EmployeeName}", employee.FullName);
        await _employeeRepository.UpdateAsync(employee);
    }

    public async Task DeleteEmployeeAsync(int id)
    {
        _logger.LogInformation("Deleting employee with ID: {EmployeeId}", id);
        await _employeeRepository.DeleteAsync(id);
    }

    // Raw SQL operations
    public async Task<List<Employee>> GetHighSalaryEmployeesAsync(decimal minSalary)
    {
        _logger.LogInformation("Getting employees with salary >= {MinSalary}", minSalary);
        return await _employeeRepository.GetHighSalaryEmployeesAsync(minSalary);
    }

    public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
    {
        _logger.LogInformation("Searching employees with term: {SearchTerm}", searchTerm);
        return await _employeeRepository.SearchEmployeesAsync(searchTerm);
    }

    public async Task<bool> EmployeeExistsAsync(string email)
    {
        return await _employeeRepository.EmployeeExistsAsync(email);
    }
}
