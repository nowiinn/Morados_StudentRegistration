using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Studentregistration
{
    public partial class StudentList : Form
    {
        private List<Student> students = new List<Student>();
        private readonly string filePath = @"C:\Users\eshan\source\repos\StudentRegistration\Studentregistration\students.json";

        public StudentList()
        {
            InitializeComponent();
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick!; // event subscription
            LoadStudents();
            DisplayStudents();
        }

        private void LoadStudents()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrEmpty(json)) return;
                students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }

        private void DisplayStudents()
        {
            // Clear existing rows (keep the columns you designed)
            dataGridView1.Rows.Clear();

            // Manually add each student to the existing columns
            foreach (var student in students)
            {
                // The order of values must match your column order in the designer
                dataGridView1.Rows.Add(
                    student.FirstName,
                    student.LastName,
                    student.Course
                );
            }
        }

        // Required by the designer (keep as is)
        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Student selected = students[e.RowIndex];
                StudentInformation infoForm = new StudentInformation(selected);
                infoForm.ShowDialog();
            }
        }

        // ADDED: Required by the designer to match the event subscription in the designer file
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Intentionally empty – satisfies the designer event wiring
        }

        private void StudentList_Load(object sender, EventArgs e)
        {

        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mainMenu = new MainMenu();
            mainMenu.ShowDialog();
            this.Close();
        }
    }
}