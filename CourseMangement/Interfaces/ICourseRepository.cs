using CourseMangement.Models;

namespace CourseMangement.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();

        Task<Course?> GetByIdAsync(int id);

        Task<Course?> GetByNameAsync(string name);

        Task<Course> AddAsync(Course course);

        Task<bool> UpdateAsync(int id, Course course);

        Task<bool> DeleteAsync(int id);
    }
}
