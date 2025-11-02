using Abstraction.Interfaces;
namespace Abstraction.Models;

internal class User : Account , IPerson
{
    private static int IdCounter;
    public int Id { get;}
    public string FullName { get; set; }
    public string Email { get; set; }
    private string _password;


    public User(string email,string password,string? fullName)
    {
        IdCounter++;
        Id = IdCounter;

        Email = email;
        Password = password;

    }



    public string Password
    {
        get { return _password ; }
        set 
        { 
            if (PasswordChecker(value))
            {
                _password = value;
            }
            else
            {
                Console.WriteLine("Password is not strong enough!Please enter again");
                Password = Console.ReadLine();
            }
        }
    }





    public bool PasswordChecker(string password)
    {
        bool hasEnoughLength = false;
        bool hasDigit = false;
        bool hasLower = false;
        bool hasUpper = false;

        if (password.Length >= 8)
        {
            hasEnoughLength = true;
        }

        foreach (char c in password)
        {
            if (char.IsDigit(c))
            {
                hasDigit = true;
            }
            else if (char.IsLower(c))
            {
                hasLower = true;
            }
            else if (char.IsUpper(c))
            {
                hasUpper = true;
            }
        }

        return hasEnoughLength && hasDigit && hasLower && hasUpper;
    }




    public void ShowInfo()
    {
        Console.WriteLine($"Id : {Id}\tName : {FullName}\tEmail : {Email}");
    }

}
