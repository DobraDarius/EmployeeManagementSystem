using EmployeeManagement.App;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Data;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.App;

static class Program
{
    private static IServiceProvider? ServiceProvider { get; set; }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Setup dependency injection
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        // Create database if it doesn't exist and seed sample data
        InitializeDatabase();

        // Run the main form
        var mainForm = ServiceProvider.GetRequiredService<MainForm>();
        Application.Run(mainForm);
    }

    static void ConfigureServices(ServiceCollection services)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IEmployeeRepository>(provider =>
        {
            var context = provider.GetRequiredService<AppDbContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            return new EmployeeRepository(context, connectionString!);
        });

        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        // Services
        services.AddScoped<EmployeeService>();
        services.AddScoped<DepartmentService>();

        // Logging
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.AddDebug();
        });

        // Main Form
        services.AddTransient<MainForm>();
    }

    static void InitializeDatabase()
    {
        using var scope = ServiceProvider!.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            // Create database if it doesn't exist
            var created = context.Database.EnsureCreated();

            if (created)
            {
                // Add sample data
                SeedSampleData(context);
                MessageBox.Show("Database created successfully with sample data!", "Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }  
        }
        catch (Exception ex)
        {
            var errorMessage = $"Could not connect to database:\n{ex.Message}";
            MessageBox.Show(errorMessage, "Database Connection Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static void SeedSampleData(AppDbContext context)
    {
        // Only seed if no departments exist
        if (!context.Departments.Any())
        {
            // Add Departments
            var hr = new Department { Name = "Human Resources", Description = "HR Department" };
            var it = new Department { Name = "IT", Description = "Information Technology" };
            var finance = new Department { Name = "Finance", Description = "Finance Department" };

            context.Departments.AddRange(hr, it, finance);
            context.SaveChanges();

            // Add Positions
            var manager = new Position { Title = "Manager", Description = "Department Manager", MinSalary = 60000, MaxSalary = 120000 };
            var developer = new Position { Title = "Developer", Description = "Software Developer", MinSalary = 50000, MaxSalary = 100000 };
            var analyst = new Position { Title = "Analyst", Description = "Business Analyst", MinSalary = 45000, MaxSalary = 85000 };

            context.Positions.AddRange(manager, developer, analyst);
            context.SaveChanges();

            // Add Employees
            var employees = new List<Employee>
            {
                new Employee { FirstName = "John", LastName = "Smith", Email = "john.smith@company.com",
                             PhoneNumber = "555-0001", HireDate = DateTime.Now.AddYears(-2), Salary = 75000,
                             DepartmentId = it.Id, PositionId = manager.Id },
                new Employee { FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@company.com",
                             PhoneNumber = "555-0002", HireDate = DateTime.Now.AddYears(-1), Salary = 65000,
                             DepartmentId = it.Id, PositionId = developer.Id },
                new Employee { FirstName = "Mike", LastName = "Brown", Email = "mike.brown@company.com",
                             PhoneNumber = "555-0003", HireDate = DateTime.Now.AddMonths(-6), Salary = 55000,
                             DepartmentId = hr.Id, PositionId = analyst.Id },
                new Employee { FirstName = "Emily", LastName = "Davis", Email = "emily.davis@company.com",
                             PhoneNumber = "555-0004", HireDate = DateTime.Now.AddYears(-3), Salary = 80000,
                             DepartmentId = finance.Id, PositionId = manager.Id }
            };

            context.Employees.AddRange(employees);
            context.SaveChanges();
        }
    }

    // Helper method to get services from anywhere
    public static T GetService<T>() where T : class
    {
        return ServiceProvider!.GetRequiredService<T>();
    }
}