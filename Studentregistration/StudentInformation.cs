using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Studentregistration
{
    public partial class StudentInformation : Form
    {
        private Student _currentStudent;

        public StudentInformation(Student student)
        {
            InitializeComponent();
            picStudentImage.SizeMode = PictureBoxSizeMode.Zoom;   // FIX: image fits
            _currentStudent = student;
            DisplayStudentData();
            DisplayStudentImage();
        }

        private void DisplayStudentData()
        {
            string fullName = $"{_currentStudent.LastName}, {_currentStudent.FirstName} {_currentStudent.MiddleInitial}".Trim();
            lblFullName.Text = fullName;
            lblGender.Text = _currentStudent.Gender;
            lblCourse.Text = _currentStudent.Course;
            lblYear.Text = _currentStudent.Year;
            lblAddress.Text = _currentStudent.Address;

            // Calculate age
            int age = DateTime.Today.Year - _currentStudent.Birthdate.Year;
            if (_currentStudent.Birthdate.Date > DateTime.Today.AddYears(-age)) age--;
            lblAge.Text = age.ToString();
        }

        private void DisplayStudentImage()
        {
            if (_currentStudent.ImageData != null && _currentStudent.ImageData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(_currentStudent.ImageData))
                {
                    picStudentImage.Image = Image.FromStream(ms);
                }
            }
            else
            {
                picStudentImage.Image = null;
            }
        }

        private void StudentInformation_Load(object sender, EventArgs e)
        {
            int age = DateTime.Now.Year - _currentStudent.Birthdate.Year;
            if (_currentStudent.Birthdate.DayOfYear < DateTime.Now.DayOfYear) age--;

            lblFullName.Text = $"Name: {_currentStudent.LastName}, {_currentStudent.FirstName}";
            lblAddress.Text = $"Address: {_currentStudent.Address}";
            lblAge.Text = $"Age: {age}";
            lblGender.Text = $"Gender: {_currentStudent.Gender}";
            lblCourse.Text = $"Course: {_currentStudent.Course}";
            lblYear.Text = $"Year: {_currentStudent.Year}";

            Image original = Image.FromFile(_currentStudent.ImageLocation);
            Image thumbnail = original.GetThumbnailImage(picStudentImage.Width, picStudentImage.Height, null, IntPtr.Zero);
            picStudentImage.BackgroundImage = thumbnail;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}