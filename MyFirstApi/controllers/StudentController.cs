using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Interfaces;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        // 1?? GET all students
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        // 2?? GET student by id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetById(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // 3?? POST add student
        [HttpPost]
        public IActionResult Add(Student student)
        {
            return Ok(_service.Add(student));
        }
    }
}
