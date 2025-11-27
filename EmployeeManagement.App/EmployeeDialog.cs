using EmployeeManagement.Core.Entities;
using EmployeeManagement.Services;

namespace EmployeeManagement.App;

public partial class EmployeeDialog : Form
{
    private readonly EmployeeService _employeeService;
    private readonly DepartmentService _departmentService;
    private readonly Employee _employee;
    private readonly bool _isEditMode;

    // ComboBoxes for dropdowns
    private ComboBox _cmbDepartments = null!;
    private ComboBox _cmbPositions = null!;
    private TextBox _txtFirstName = null!;
    private TextBox _txtLastName = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtPhone = null!;
    private NumericUpDown _numSalary = null!;
    private DateTimePicker _dtpHireDate = null!;

    public Employee Employee => _employee;

    public EmployeeDialog(EmployeeService employeeService, DepartmentService departmentService)
        : this(employeeService, departmentService, new Employee())
    {
        _isEditMode = false;
        Text = "Add New Employee";
    }

    public EmployeeDialog(EmployeeService employeeService, DepartmentService departmentService, Employee employee)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _employee = employee;
        _isEditMode = true;
        Text = "Edit Employee";

        // Ensure HireDate has a value for new employees
        if (_employee.HireDate == DateTime.MinValue)
        {
            _employee.HireDate = DateTime.Now;
        }

        InitializeDialog();
        _ = LoadDataAsync(); // Use discard since we can't await in constructor
    }

    private void InitializeDialog()
    {
        Size = new Size(500, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        // Create main panel
        var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        // Create form controls
        CreateFormControls(mainPanel);

        // Create buttons panel
        var buttonPanel = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(20, 10, 20, 10) };

        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 80, Dock = DockStyle.Right };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80, Dock = DockStyle.Right, Margin = new Padding(0, 0, 10, 0) };

        btnOk.Click += (s, e) => ValidateAndSave();

        buttonPanel.Controls.AddRange(new Control[] { btnOk, btnCancel });

        Controls.AddRange(new Control[] { mainPanel, buttonPanel });
    }

    private void CreateFormControls(Panel parent)
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));

        // First Name
        table.Controls.Add(new Label { Text = "First Name:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
        _txtFirstName = new TextBox { Dock = DockStyle.Fill, Text = _employee.FirstName };
        table.Controls.Add(_txtFirstName, 1, 0);

        // Last Name
        table.Controls.Add(new Label { Text = "Last Name:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
        _txtLastName = new TextBox { Dock = DockStyle.Fill, Text = _employee.LastName };
        table.Controls.Add(_txtLastName, 1, 1);

        // Email
        table.Controls.Add(new Label { Text = "Email:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 2);
        _txtEmail = new TextBox { Dock = DockStyle.Fill, Text = _employee.Email };
        table.Controls.Add(_txtEmail, 1, 2);

        // Phone
        table.Controls.Add(new Label { Text = "Phone:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 3);
        _txtPhone = new TextBox { Dock = DockStyle.Fill, Text = _employee.PhoneNumber };
        table.Controls.Add(_txtPhone, 1, 3);

        // Salary
        table.Controls.Add(new Label { Text = "Salary:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 4);
        _numSalary = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Value = _employee.Salary };
        table.Controls.Add(_numSalary, 1, 4);

        // Hire Date
        table.Controls.Add(new Label { Text = "Hire Date:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 5);
        _dtpHireDate = new DateTimePicker { Dock = DockStyle.Fill, Value = _employee.HireDate };
        table.Controls.Add(_dtpHireDate, 1, 5);

        // Department
        table.Controls.Add(new Label { Text = "Department:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 6);
        _cmbDepartments = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        table.Controls.Add(_cmbDepartments, 1, 6);

        // Position
        table.Controls.Add(new Label { Text = "Position:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 7);
        _cmbPositions = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        table.Controls.Add(_cmbPositions, 1, 7);

        parent.Controls.Add(table);
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            _cmbDepartments.DataSource = departments;
            _cmbDepartments.DisplayMember = "Name";
            _cmbDepartments.ValueMember = "Id";

            // Set selected department if in edit mode
            if (_isEditMode && _employee.DepartmentId > 0)
            {
                _cmbDepartments.SelectedValue = _employee.DepartmentId;
            }

            // For positions, we'll use a simple list for now
            var positions = new List<string> { "Manager", "Developer", "Analyst", "Specialist", "Coordinator" };
            _cmbPositions.DataSource = positions;

            // Set selected position if in edit mode
            if (_isEditMode && !string.IsNullOrEmpty(_employee.Position?.Title))
            {
                _cmbPositions.SelectedItem = _employee.Position.Title;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading form data: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ValidateAndSave()
    {
        // First, validate all required fields exist
        if (_txtFirstName == null || _txtLastName == null || _txtEmail == null ||
            _numSalary == null || _dtpHireDate == null || _cmbDepartments == null || _cmbPositions == null)
        {
            MessageBox.Show("Form initialization error. Please try again.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.None;
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtFirstName.Text))
        {
            MessageBox.Show("First name is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtFirstName.Focus();
            DialogResult = DialogResult.None;
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtLastName.Text))
        {
            MessageBox.Show("Last name is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtLastName.Focus();
            DialogResult = DialogResult.None;
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtEmail.Text))
        {
            MessageBox.Show("Email is required.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtEmail.Focus();
            DialogResult = DialogResult.None;
            return;
        }

        // Update employee object
        _employee.FirstName = _txtFirstName.Text.Trim();
        _employee.LastName = _txtLastName.Text.Trim();
        _employee.Email = _txtEmail.Text.Trim();
        _employee.PhoneNumber = _txtPhone?.Text?.Trim() ?? string.Empty;
        _employee.Salary = _numSalary.Value;
        _employee.HireDate = _dtpHireDate.Value;

        if (_cmbDepartments.SelectedValue is int departmentId)
        {
            _employee.DepartmentId = departmentId;
        }

        _employee.PositionId = null; // For simplicity, we are not linking PositionId here

        DialogResult = DialogResult.OK;
    }
}