using System;

namespace Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Email { get; private set; } 
    
    public User() //给EFCore
    {
        
    }
    public User(string name,string email)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Name is required");
        }
        if (IsValidEmail(email))
        {
            throw new ArgumentException("Invalid email");
        }
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
    }

    private static bool IsValidEmail(string email) => 
        !string.IsNullOrEmpty(email) && email.Contains('@');
}
