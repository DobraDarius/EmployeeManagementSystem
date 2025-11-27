using Microsoft.Data.SqlClient;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public EmployeeRepository(AppDbContext context, string connectionString)
    {
        _context = context;
        _connectionString = connectionString;
    }

    // ========== ENTITY FRAMEWORK METHODS ==========

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync();
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await GetByIdAsync(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }

    // ========== RAW SQL METHODS ==========

    public async Task<List<Employee>> GetHighSalaryEmployeesAsync(decimal minSalary)
    {
        var employees = new List<Employee>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var query = @"
        SELECT e.Id, e.FirstName, e.LastName, e.Email, e.PhoneNumber, 
               e.HireDate, e.Salary, e.PositionId, e.DepartmentId,
               d.Name as DepartmentName, p.Title as PositionTitle
        FROM Employees e
        LEFT JOIN Departments d ON e.DepartmentId = d.Id
        LEFT JOIN Positions p ON e.PositionId = p.Id
        WHERE e.Salary >= @MinSalary
        ORDER BY e.Salary DESC";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@MinSalary", minSalary);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            employees.Add(new Employee
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                Salary = reader.GetDecimal(reader.GetOrdinal("Salary")),
                DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId"))
                    ? 0
                    : reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                PositionId = reader.IsDBNull(reader.GetOrdinal("PositionId"))
                    ? 0
                    : reader.GetInt32(reader.GetOrdinal("PositionId")),
                Department = reader.IsDBNull(reader.GetOrdinal("DepartmentName"))
                    ? null
                    : new Department { Name = reader.GetString(reader.GetOrdinal("DepartmentName")) },
                Position = reader.IsDBNull(reader.GetOrdinal("PositionTitle"))
                    ? null
                    : new Position { Title = reader.GetString(reader.GetOrdinal("PositionTitle")) }
            });
        }

        return employees;
    }

    public async Task<decimal> GetDepartmentSalarySummaryAsync(int departmentId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var query = @"
        SELECT 
            COUNT(*) as EmployeeCount,
            AVG(Salary) as AverageSalary,
            SUM(Salary) as TotalSalary,
            MAX(Salary) as MaxSalary,
            MIN(Salary) as MinSalary
        FROM Employees 
        WHERE DepartmentId = @DepartmentId";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@DepartmentId", departmentId);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var totalSalaryOrdinal = reader.GetOrdinal("TotalSalary");
            return reader.IsDBNull(totalSalaryOrdinal)
                ? 0
                : reader.GetDecimal(totalSalaryOrdinal);
        }

        return 0;
    }

    public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
    {
        var employees = new List<Employee>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var query = @"
        SELECT Id, FirstName, LastName, Email, PhoneNumber, HireDate, Salary,
               DepartmentId, PositionId
        FROM Employees 
        WHERE FirstName LIKE @SearchTerm 
           OR LastName LIKE @SearchTerm 
           OR Email LIKE @SearchTerm
        ORDER BY LastName, FirstName";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            employees.Add(new Employee
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                Salary = reader.GetDecimal(reader.GetOrdinal("Salary")),
                DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId"))
                    ? 0
                    : reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                PositionId = reader.IsDBNull(reader.GetOrdinal("PositionId"))
                    ? 0
                    : reader.GetInt32(reader.GetOrdinal("PositionId"))
            });
        }

        return employees;
    }

    public async Task<bool> EmployeeExistsAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var query = "SELECT COUNT(1) FROM Employees WHERE Email = @Email";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Email", email);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }
}