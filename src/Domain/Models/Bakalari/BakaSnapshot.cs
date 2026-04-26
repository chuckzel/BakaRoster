namespace BakaRoster.Domain.Models.Bakalari;

public class BakaSnapshot
{
    public List<BakaOrg> Organizations { get; set; } = [];
    public List<BakaClass> Classes { get; set; } = [];
    public List<BakaTeacher> Teachers { get; set; } = [];
    public List<BakaStudent> Students { get; set; } = [];
}
