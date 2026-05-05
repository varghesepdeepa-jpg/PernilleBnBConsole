
namespace PernilleBnBConsole.Models;

public class Guest
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }

    // If arriving after 20:00, guest must provide an estimated arrival time
    public TimeOnly? EstimatedArrival { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public Guest(string firstName, string lastName, string email, string phone)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
    }

    public override string ToString() => $"{FullName} | {Email} | {Phone}";
}
