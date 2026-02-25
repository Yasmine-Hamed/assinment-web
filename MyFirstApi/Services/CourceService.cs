using MyFirstApi.Models;
using MyFirstApi.Interfaces;

namespace MyFirstApi.Services
{
    public class CourseService : ICourseService
    {
        private static List<Course> courses = new List<Course>();

        public List<Course> GetAll()
        {
            return courses;
        }

        public Course GetById(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }

        public Course Add(Course course)
        {
            courses.Add(course);
            return course;
        }
    }
}
