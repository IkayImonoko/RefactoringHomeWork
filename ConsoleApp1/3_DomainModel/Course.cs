using ConsoleApp1._3_DomainModel;

namespace ConsoleApp1;

public class Course
{
    public Guid Id { get; set; }
    public int Capacity { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public List<CourseRegistration> Registrations { get; set; } = new();

    public string Register(StudentName studentName, StudentEmail studentEmail)
    {
        if (RegistrationDeadline < DateTime.UtcNow)
        {
            throw new ArgumentException("Registration deadline has passed.");
        }
        
        foreach (var registration in Registrations)
        {
            if (registration.StudentEmail.ToLower() == studentEmail.Value.ToLower())
            {
                throw new ArgumentException("Student is already registered.");
            }
        }
        
        var status = "Registered";
        if (Registrations.Count >= Capacity)
        {
            status = "WaitingList";
        }
        
        var newRegistration = new CourseRegistration(
            Guid.NewGuid(), 
            studentName.Value,
            studentEmail.Value,
            status,
            DateTime.UtcNow
        );

        Registrations.Add(newRegistration);
        return status;
    }
}