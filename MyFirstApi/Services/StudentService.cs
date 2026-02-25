using MyFirstApi.Models;
using MyFirstApi.Interfaces;

namespace MyFirstApi.Services
{
    public class StudentService : IStudentService
    {
        private static List<Student> students = new List<Student>();

        public List<Student> GetAll()
        {
            return students;
        }

        public Student GetById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public Student Add(Student student)
        {
            students.Add(student);
            return student;
        }
    }
}
