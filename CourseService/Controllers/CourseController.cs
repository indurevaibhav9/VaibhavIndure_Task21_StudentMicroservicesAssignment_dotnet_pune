using CourseService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Course>> GetAllCourses()
    {
        return Ok(CourseStore.Courses);
    }

    [HttpGet("{id}")]
    public ActionResult<Course> GetCourseById(int id)
    {
        var course = CourseStore.Courses.FirstOrDefault(c => c.Id == id);

        if (course == null)
        {
            return NotFound(new { message = $"Course with ID {id} not found" });
        }

        return Ok(course);
    }
}