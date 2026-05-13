namespace ConsoleApp1._3_DomainModel;

public record StudentName
{
    public string Value { get;}

    public StudentName(string value)
    {
        if(string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Student name is required.");
        }
        Value = value;
    }
}