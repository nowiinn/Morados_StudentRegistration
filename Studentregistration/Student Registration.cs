using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Studentregistration
{
    public partial class StudentRegistration : Form
    {
        private List<Student> students;
        private readonly string filePath = @"C:\Users\eshan\source\repos\StudentRegistration\Studentregistration\students.json";
        private string? ImageSelected;
        private Student _editingStudent = null!;

        public StudentRegistration()
        {
            InitializeComponent();
            students = new List<Student>();
            LoadStudents();
            btnSave.Click += Save_Click!;
        }

        // Constructor for editing an existing student
        //wala nako ani sir huhu
        public StudentRegistration(Student student) : this()
        {
            _editingStudent = student;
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

        private void SaveStudents()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(filePath, json);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string firstName = textBox1.Text.Trim();
            string lastName = textBox2.Text.Trim();
            string middle = textBox3.Text.Trim();
            string address = textBox4.Text.Trim();
            string gender = comboBox2.SelectedItem?.ToString() ?? "";
            string birthdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string course = comboBox3.SelectedItem?.ToString() ?? "";
            string year = textBox5.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter First Name and Last Name.");
                return;
            }

            byte[] imageData = null!;
            if (picStudentImage.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    picStudentImage.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imageData = ms.ToArray();
                }
            }

            if (_editingStudent == null)
            {
                // ----- ADD NEW STUDENT -----
                Student student = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    MiddleInitial = middle,
                    Address = address,
                    Gender = gender,
                    Birthdate = DateTime.Parse(birthdate),
                    Course = course,
                    Year = year,
                    ImageLocation = ImageSelected!,
                    ImageData = imageData
                };
                students.Add(student);
            }
            else
            {
                _editingStudent.FirstName = firstName;
                _editingStudent.LastName = lastName;
                _editingStudent.MiddleInitial = middle;
                _editingStudent.Address = address;
                _editingStudent.Gender = gender;
                _editingStudent.Birthdate = DateTime.Parse(birthdate);
                _editingStudent.Course = course;
                _editingStudent.Year = year;
                _editingStudent.ImageLocation = ImageSelected!;   // update if new image was chosen
                _editingStudent.ImageData = imageData;
            }

            SaveStudents();

            MessageBox.Show("Student saved successfully!");

            this.Hide();
            new StudentList().ShowDialog();
            this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ImageSelected = openFileDialog.FileName;
                    Image original = Image.FromFile(openFileDialog.FileName);
                    Image thumbnail = original.GetThumbnailImage(picStudentImage.Width, picStudentImage.Height, null, IntPtr.Zero);
                    picStudentImage.Image = thumbnail;
                    original.Dispose();
                }
            }
        }

        // ----- THIS IS THE KEY METHOD THAT LOADS DATA WHEN EDITING -----
        private void StudentRegistration_Load(object sender, EventArgs e)
        {
            if (_editingStudent != null)
            {
                this.Text = "EDIT STUDENT";
                label2.Text = "EDIT STUDENT";   // if you have a title label

                textBox1.Text = _editingStudent.FirstName;
                textBox2.Text = _editingStudent.LastName;
                textBox3.Text = _editingStudent.MiddleInitial;
                textBox4.Text = _editingStudent.Address;
                comboBox2.SelectedItem = _editingStudent.Gender;
                dateTimePicker1.Value = _editingStudent.Birthdate;
                comboBox3.SelectedItem = _editingStudent.Course;
                textBox5.Text = _editingStudent.Year;

                // Load image from stored byte array
                if (_editingStudent.ImageData != null && _editingStudent.ImageData.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(_editingStudent.ImageData))
                    {
                        picStudentImage.Image = Image.FromStream(ms);
                    }
                }
            }
        }

        // The rest of your existing methods (empty event handlers etc.)
        private void button1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void txtFirstName_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void label3_Click_1(object sender, EventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mainMenu = new MainMenu();
            mainMenu.ShowDialog();
            this.Close();
        }
    }
}