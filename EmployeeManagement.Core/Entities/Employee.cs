using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Core.Entities;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.Now;
    public decimal Salary { get; set; }
    public int? PositionId { get; set; }
    public int DepartmentId { get; set; }

    //public string PositionTitle { get; set; } = string.Empty;

    // Navigation properties
    public Position? Position { get; set; }
    public Department? Department { get; set; }

    // Computed property (read-only)
    public string FullName => $"{FirstName} {LastName}";
}
