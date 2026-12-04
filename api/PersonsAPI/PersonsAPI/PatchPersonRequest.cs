// DTO for PATCH: felt som ikke sendes med, er null.
public class PatchPersonRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    
    public string? Note { get; set; }
    
}