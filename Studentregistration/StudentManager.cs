using System.Collections.Generic;

namespace Studentregistration
{
    public static class StudentManager
    {
        private static List<Student> _students = new List<Student>();
        public static IReadOnlyList<Student> Students => _students;

        public static void AddStudent(Student student)
        {
            _students.Add(student);
        }
    }
}