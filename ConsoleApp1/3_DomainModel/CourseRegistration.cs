namespace ConsoleApp1;

public class CourseRegistration
{
    public Guid Id { get; set; }
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime RegisteredAt { get; set; }

    public CourseRegistration(Guid id, string studentName, string studentEmail, string status, DateTime registeredAt)
    {
        Id = id;
        StudentName = studentName;
        StudentEmail = studentEmail;
        Status = status;
        RegisteredAt = registeredAt;
    }
    
}