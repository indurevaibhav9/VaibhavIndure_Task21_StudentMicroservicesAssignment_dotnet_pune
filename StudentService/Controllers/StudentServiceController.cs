using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using System.Text.Json;

namespace StudentService.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EnrollmentsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Enrollment>> GetAllEnrollments()
    {
        return Ok(EnrollmentStore.Enrollments);
    }

    [HttpPost]
    public async Task<ActionResult<Enrollment>> EnrollStudent([FromBody] EnrollmentRequest request)
    {
        // Validate course exists by calling Course Service
        var client = _httpClientFactory.CreateClient("CourseService");

        try
        {
            var response = await client.GetAsync($"api/courses/{request.CourseId}");

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new { message = $"Course with ID {request.CourseId} not found" });
            }

            var courseJson = await response.Content.ReadAsStringAsync();
            var course = JsonSerializer.Deserialize<CourseResponse>(courseJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (course == null)
            {
                return BadRequest(new { message = "Unable to retrieve course details" });
            }

            // Create enrollment with course title
            var enrollment = new Enrollment
            {
                Id = EnrollmentStore.GetNextId(),
                StudentId = request.StudentId,
                StudentName = request.StudentName,
                CourseId = request.CourseId,
                CourseTitle = course.Title
            };

            EnrollmentStore.Enrollments.Add(enrollment);

            return CreatedAtAction(nameof(GetAllEnrollments), new { id = enrollment.Id }, enrollment);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error communicating with Course Service", error = ex.Message });
        }
    }
}

// Request/Response models
public class EnrollmentRequest
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int CourseId { get; set; }
}

public class CourseResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Credits { get; set; }
}