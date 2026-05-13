namespace API.Entities;
public  class AppUser
{
    public required string Id {get; set; }
    public required string DisplayName { get; set; }
    public string? Email { get; set; }

}