namespace BakaRoster.Domain.Models.Bakalari;

public class BakaStudent
{
    public required string Code { get; set; }
    public required string FamilyName { get; set; }
    public required string GivenName { get; set; }
    public int ClassRegNumber { get; set; }
    public required string ClassShortName { get; set; }
}
