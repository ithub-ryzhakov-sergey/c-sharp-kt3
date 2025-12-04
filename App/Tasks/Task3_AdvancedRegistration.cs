using App.Models;
using Bogus;

namespace App.Tasks;

public class UserRegistrationException : Exception
{
    protected UserRegistrationException() { }
    public UserRegistrationException(string message) { }

    public UserRegistrationException(string message, Exception inner) { }
}

public class UnderageUserException : UserRegistrationException
{
    public UnderageUserException() { }
}
public class UserService
{
    public List<User> GenerateUsers(int count)
    {
        Faker<User> faker = new Faker<User>("ru")
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.DateOfBirth, f => f.Date.Past());

        return faker.Generate(count);
    }

    public void RegisterUser(User user)
    {
        TimeSpan ageCheck = user.DateOfBirth.AddYears(-14).AddDays(1) - user.DateOfBirth;
        if (ageCheck.TotalDays / 365 < 14)
        {
            throw new UnderageUserException();
        }
    }
}