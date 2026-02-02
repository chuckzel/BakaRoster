namespace BakaRoster.Domain.Models.Bakalari;

public class BakaTeacher
{
    public required string Code { get; set; }
    public required string FamilyName { get; set; }
    public required string GivenName { get; set; }
    public required bool Deleted { get; set; }
    public required string Role { get; set; }
}
