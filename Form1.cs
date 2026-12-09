using Microsoft.Data.SqlClient;

namespace Week4_StudentCrud;

public partial class Form1 : Form
{
    private const string ConnStr =
        @"Server=(localdb)\MSSQLLocalDB;Database=StudentTestDb;Trusted_Connection=True;TrustServerCertificate=True;";

    private readonly StudentRepository _repo = new(ConnStr);

    public Form1()
    {
        InitializeComponent();

        // Connect events in code (so you don't double-click in the Designer)
        Load += Form1_Load;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnRemove.Click += btnRemove_Click;
        lstQueue.SelectedIndexChanged += lstQueue_SelectedIndexChanged;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        LoadStudents();
    }

    // READ
    private void LoadStudents()
    {
        try
        {
            lstQueue.Items.Clear();
            foreach (var s in _repo.GetAll())
                lstQueue.Items.Add(s);
        }
        catch (SqlException)
        {
            ShowDbError();
        }
    }

    // CREATE
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string? error = StudentValidator.Validate(
            txtName.Text, txtCourse.Text, txtYear.Text, out int year);
        if (error != null)
        {
            MessageBox.Show(error, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _repo.Add(new Student
            {
                FullName = txtName.Text.Trim(),
                Course = txtCourse.Text.Trim(),
                YearLevel = year
            });
            ClearInputs();
            LoadStudents();
        }
        catch (SqlException)
        {
            ShowDbError();
        }
    }

    // UPDATE (selected row only)
    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not Student selected)
        {
            MessageBox.Show("Please select a student first.");
            return;
        }

        string? error = StudentValidator.Validate(
            txtName.Text, txtCourse.Text, txtYear.Text, out int year);
        if (error != null)
        {
            MessageBox.Show(error, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            bool ok = _repo.Update(new Student
            {
                StudentId = selected.StudentId,
                FullName = txtName.Text.Trim(),
                Course = txtCourse.Text.Trim(),
                YearLevel = year
            });
            MessageBox.Show(ok ? "Updated 1 record." : "That student no longer exists.");
            LoadStudents();
        }
        catch (SqlException)
        {
            ShowDbError();
        }
    }

    // DELETE (selected row only)
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is not Student selected)
        {
            MessageBox.Show("Please select a student first.");
            return;
        }

        var confirm = MessageBox.Show($"Delete {selected.FullName}?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            bool ok = _repo.Delete(selected.StudentId);
            MessageBox.Show(ok ? "Deleted 1 record." : "That student no longer exists.");
            LoadStudents();
        }
        catch (SqlException)
        {
            ShowDbError();
        }
    }

    // Clicking a row fills the textboxes so you can edit it
    private void lstQueue_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedItem is Student s)
        {
            txtName.Text = s.FullName;
            txtCourse.Text = s.Course;
            txtYear.Text = s.YearLevel.ToString();
        }
    }

    private void ClearInputs()
    {
        txtName.Clear();
        txtCourse.Clear();
        txtYear.Clear();
    }

    private static void ShowDbError() =>
        MessageBox.Show("Sorry, a database problem occurred. Please try again later.",
            "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
}