namespace ConsoleApp1;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(Guid id);
    Task SaveAsync(Course course);
}