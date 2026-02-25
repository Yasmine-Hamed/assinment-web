using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Interfaces;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CourseController : ControllerBase
	{
		private readonly ICourseService _service;

		public CourseController(ICourseService service)
		{
			_service = service;
		}

		// 1?? GET all courses
		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_service.GetAll());
		}

		// 2?? GET course by id
		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var course = _service.GetById(id);
			if (course == null) return NotFound();
			return Ok(course);
		}

		// 3?? POST add course
		[HttpPost]
		public IActionResult Add(Course course)
		{
			return Ok(_service.Add(course));
		}
	}
}
