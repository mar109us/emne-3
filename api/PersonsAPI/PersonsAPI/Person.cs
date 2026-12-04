// Data som API-et lagrer i minnet mens serveren kjører.
public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    
    public string Note { get; set; } = "";
    
}