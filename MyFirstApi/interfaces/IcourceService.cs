using MyFirstApi.Models;

namespace MyFirstApi.Interfaces
{
    public interface ICourseService
    {
        List<Course> GetAll();
        Course GetById(int id);
        Course Add(Course course);
    }
}