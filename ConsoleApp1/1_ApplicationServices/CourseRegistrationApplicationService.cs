using ConsoleApp1._3_DomainModel;

namespace ConsoleApp1;

public class CourseRegistrationApplicationService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IEmailSender _emailSender;

    public CourseRegistrationApplicationService(
        ICourseRepository courseRepository,
        IEmailSender emailSender)
    {
        _courseRepository = courseRepository;
        _emailSender = emailSender;
    }

    public async Task<string> RegisterAsync(Guid courseId, StudentName studentName, StudentEmail studentEmail)
    {
        // if (string.IsNullOrWhiteSpace(studentName))
        // {
        //     return "Student name is required.";
        // }

        // if (string.IsNullOrWhiteSpace(studentEmail) || !studentEmail.Contains("@"))
        // {
        //     return "Invalid student email.";
        // }

        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course == null)
        {
            return "Course not found.";
        }

        // if (course.RegistrationDeadline < DateTime.UtcNow)
        // {
        //     return "Registration deadline has passed.";
        // }

        // foreach (var registration in course.Registrations)
        // {
        //     if (registration.StudentEmail.ToLower() == studentEmail.Value.ToLower())
        //     {
        //         return "Student is already registered.";
        //     }
        // }

        // var status = "Registered";
        // if (course.Registrations.Count >= course.Capacity)
        // {
        //     status = "WaitingList";
        // }
        //
        // var newRegistration = new CourseRegistration(
        //     Guid.NewGuid(), 
        //     studentName.Value,
        //     studentEmail.Value,
        //     status,
        //     DateTime.UtcNow
        // );
        //
        // course.Registrations.Add(newRegistration);
        var status = course.Register(studentName, studentEmail);
        await _courseRepository.SaveAsync(course);

        if (status == "Registered")
        {
            await _emailSender.Send(
                studentEmail.Value,
                "Course registration confirmed",
                "You are registered for the course.");
        }
        else
        {
            await _emailSender.Send(
                studentEmail.Value,
                "You are on the waiting list",
                "The course is full. You have been placed on the waiting list.");
        }

        return status == "Registered"
            ? "Student registered."
            : "Student added to waiting list.";
    }
}