using EmployeeManagement.Core.Entities;
using EmployeeManagement.Services;

namespace EmployeeManagement.App;

public partial class MainForm : Form
{
    private readonly EmployeeService _employeeService;
    private readonly DepartmentService _departmentService;

    private DataGridView _dataGrid = null!;
    private Button _btnAdd = null!;
    private Button _btnEdit = null!;
    private Button _btnDelete = null!;
    private Button _btnRefresh = null!;
    private TextBox _txtSearch = null!;
    private Label _lblStatus = null!;

    public MainForm(EmployeeService employeeService, DepartmentService departmentService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        InitializeComponent();
        InitializeRuntimeUI();
        LoadDataAsync();
    }

    private void InitializeRuntimeUI()
    {
        Text = "Employee Management System";
        Size = new Size(1920, 1080);
        StartPosition = FormStartPosition.CenterScreen;

        CreateToolbar();
        CreateDataGrid();
        CreateStatusBar();

        // Set up event handlers
        _btnAdd.Click += (s, e) => AddEmployee();
        _btnEdit.Click += (s, e) => EditEmployee();
        _btnDelete.Click += (s, e) => DeleteEmployee();
        _btnRefresh.Click += (s, e) => LoadDataAsync();
        _txtSearch.TextChanged += (s, e) => SearchEmployees();
    }

    private void CreateToolbar()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Color.LightGray,
            Padding = new Padding(5)
        };

        _btnAdd = new Button { Text = "Add Employee", Width = 100, Dock = DockStyle.Left, Margin = new Padding(0, 0, 5, 0) };
        _btnEdit = new Button { Text = "Edit", Width = 80, Dock = DockStyle.Left, Margin = new Padding(0, 0, 5, 0) };
        _btnDelete = new Button { Text = "Delete", Width = 80, Dock = DockStyle.Left, Margin = new Padding(0, 0, 5, 0) };
        _btnRefresh = new Button { Text = "Refresh", Width = 80, Dock = DockStyle.Left, Margin = new Padding(0, 0, 5, 0) };

        _txtSearch = new TextBox { Width = 200, Dock = DockStyle.Right, Margin = new Padding(5, 0, 0, 0) };
        var lblSearch = new Label { Text = "Search:", Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(5, 0, 5, 0) };

        panel.Controls.AddRange(new Control[] { _btnAdd, _btnEdit, _btnDelete, _btnRefresh, _txtSearch, lblSearch });
        Controls.Add(panel);
    }

    private void CreateDataGrid()
    {
        _dataGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = false,
            RowHeadersVisible = false
        };

        // Create columns
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Id",
            DataPropertyName = "Id",
            HeaderText = "ID",
            Width = 50,
            Visible = false
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "FullName",
            DataPropertyName = "FullName",
            HeaderText = "Name",
            Width = 200
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Email",
            DataPropertyName = "Email",
            HeaderText = "Email",
            Width = 250
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Phone",
            DataPropertyName = "PhoneNumber",
            HeaderText = "Phone",
            Width = 120
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Salary",
            DataPropertyName = "Salary",
            HeaderText = "Salary",
            Width = 100,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Department",
            DataPropertyName = "Department.Name",
            HeaderText = "Department",
            Width = 150
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Position",
            DataPropertyName = "Position.Title", 
            HeaderText = "Position",
            Width = 150
        });
        _dataGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "HireDate",
            DataPropertyName = "HireDate",
            HeaderText = "Hire Date",
            Width = 120,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
        });

        // Double-click to edit
        _dataGrid.DoubleClick += (s, e) => EditEmployee();

        Controls.Add(_dataGrid);
    }

    private void CreateStatusBar()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 25,
            BackColor = Color.LightBlue
        };

        _lblStatus = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(5, 0, 0, 0)
        };

        panel.Controls.Add(_lblStatus);
        Controls.Add(panel);
    }

    private async void LoadDataAsync()
    {
        try
        {
            _lblStatus.Text = "Loading employees...";
            var employees = await _employeeService.GetAllEmployeesAsync();

            _dataGrid.DataSource = employees;
            _lblStatus.Text = $"Loaded {employees.Count} employees";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            _lblStatus.Text = "Error loading data";
        }
    }

    private async void SearchEmployees()
    {
        try
        {
            var searchTerm = _txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadDataAsync();
                return;
            }

            _lblStatus.Text = "Searching...";
            var employees = await _employeeService.SearchEmployeesAsync(searchTerm);
            _dataGrid.DataSource = employees;
            _lblStatus.Text = $"Found {employees.Count} employees matching '{searchTerm}'";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error searching: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void AddEmployee()
    {
        try
        {
            using var dialog = new EmployeeDialog(_employeeService, _departmentService);

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                await _employeeService.AddEmployeeAsync(dialog.Employee);
                MessageBox.Show("Employee added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding employee: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void EditEmployee()
    {
        if (_dataGrid.CurrentRow?.DataBoundItem is Employee selectedEmployee)
        {
            try
            {
                // Get fresh data from database to ensure we're editing current data
                var currentEmployee = await _employeeService.GetEmployeeByIdAsync(selectedEmployee.Id);
                if (currentEmployee == null)
                {
                    MessageBox.Show("Employee not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var dialog = new EmployeeDialog(_employeeService, _departmentService, currentEmployee);

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await _employeeService.UpdateEmployeeAsync(dialog.Employee);
                    MessageBox.Show("Employee updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing employee: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            MessageBox.Show("Please select an employee to edit.", "Edit",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void DeleteEmployee()
    {
        if (_dataGrid.CurrentRow?.DataBoundItem is Employee selectedEmployee)
        {
            var result = MessageBox.Show($"Are you sure you want to delete {selectedEmployee.FullName}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _employeeService.DeleteEmployeeAsync(selectedEmployee.Id);
                    MessageBox.Show("Employee deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting employee: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Please select an employee to delete.", "Delete",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}