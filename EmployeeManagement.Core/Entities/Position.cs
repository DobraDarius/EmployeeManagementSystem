using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Core.Entities;

public class Position
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }

    // Navigation property
    public List<Employee> Employees { get; set; } = new();
}
