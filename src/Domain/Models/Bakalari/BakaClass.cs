namespace BakaRoster.Domain.Models.Bakalari;

public class BakaClass
{
    public required string Code { get; set; }
    public required int StartYear { get; set; }
    public required string TeacherId { get; set; }
    public required string ShortName { get; set; }
    public required string Name { get; set; }
    public required int Year { get; set; }
}
