// DTO: Slik forventer POST-endepunktet at JSON-dataene ser ut.
public class CreatePersonRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Note { get; set; } = "";
}