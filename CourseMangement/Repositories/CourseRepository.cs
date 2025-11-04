using CourseMangement.Data;
using CourseMangement.Interfaces;
using CourseMangement.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseMangement.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CourseDbContext _context;

        public CourseRepository(CourseDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<Course?> GetByNameAsync(string name)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.Crs_name != null && c.Crs_name.ToLower() == name.ToLower());
        }

        public async Task<Course> AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> UpdateAsync(int id, Course course)
        {
            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null)
            {
                return false;
            }

            existingCourse.Crs_name = course.Crs_name;
            existingCourse.Crs_desc = course.Crs_desc;
            existingCourse.Duration = course.Duration;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var courseToDelete = await _context.Courses.FindAsync(id);

            if (courseToDelete == null)
            {
                return false;
            }

            _context.Courses.Remove(courseToDelete);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
