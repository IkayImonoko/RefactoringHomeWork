using ConsoleApp1;
using ConsoleApp1._3_DomainModel;

namespace RefactoringTest;

public class Tests
{


    [Test]
    public void Test1()
    {
        var courseRegistrationApplicationService = new CourseRegistrationApplicationService(null,null);
        try
        {
            var message = courseRegistrationApplicationService.RegisterAsync(Guid.Empty, new StudentName(null), null).Result;
        }
        catch(ArgumentException ex)
        {
            Assert.That(ex.Message, Is.EqualTo("Student name is required."));
            return;
        }
        Assert.Fail();
       
    }
}