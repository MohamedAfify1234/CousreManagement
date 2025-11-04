using CourseMangement.Data;
using CourseMangement.Interfaces;
using CourseMangement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseMangement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CourseDbContext context;
        private readonly ICourseRepository courseRepository;

        public CourseController(CourseDbContext context, ICourseRepository courseRepository)
        {
            this.context = context;
            this.courseRepository = courseRepository;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Course> Courses = await courseRepository.GetAllAsync();

            if (Courses == null || Courses.Count == 0)
            {
                return NotFound(); // 404
            }
            return Ok(Courses); // 200 + List<Course>
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            Course Course = await courseRepository.GetByIdAsync(id);
            if (Course != null)
            {
                return Ok(Course); // 200 + Course
            }
            return NotFound(); // 404
        }

        [HttpGet("{Name:alpha}")]
        public async Task<IActionResult> couseByName(string name)
        {
            Course Course = await courseRepository.GetByNameAsync(name);
            if (Course != null)
            {
                return Ok(Course); // 200 + Course
            }
            return NotFound(); // 404
        }

        [HttpPost]
        public async Task<IActionResult> post(Course course)
        {
            if (course == null)
            {
                return BadRequest(); // 400
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 
            }

            Course addedCourse = await courseRepository.AddAsync(course);
            // If course parm != null : add course to list and return 201 status code
            return CreatedAtAction(nameof(GetById), new { id = addedCourse.ID }, addedCourse); // 201
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> put(int id, Course course)
        {
            if (id != course.ID)
            {
                return BadRequest("ID in URL must match ID in body."); // 400
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400
            }

            bool updated = await courseRepository.UpdateAsync(id, course);

            if (!updated)
            {
                return NotFound(); // 404
            }

            return NoContent(); // 204
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> deleteCourse(int id)
        {
            bool deleted = await courseRepository.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(); // 404
            }

            List<Course> remainingCourses = await courseRepository.GetAllAsync();

            return Ok(remainingCourses); // 200 + List<course>
        }
    }
}
