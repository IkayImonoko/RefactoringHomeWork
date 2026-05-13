namespace ConsoleApp1._3_DomainModel;

public record StudentEmail
{
    public string Value { get;}

    public StudentEmail(string value)
    {
        if(string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
        {
            throw new ArgumentException("Invalid student email.");
        }
        Value = value;
    }
}