using System;
using System.Collections.Generic;
using System.Text;

using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task AddAsync(Department department);
}
