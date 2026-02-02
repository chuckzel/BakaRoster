using BakaRoster.DataConnector.Models;
using BakaRoster.Domain.Models.Bakalari;

namespace BakaRoster.DataConnector
{
    public static class MappingExtensions
    {
        public static BakaOrg ToOrganization(this Organiz org) => new()
        {
            Code = org.KodOrg,
            Name = org.Nazev,
            Fields = org.Obory,
        };

        public static BakaClass ToClass(this Tridy trida) => new()
        {
            Code = trida.KodTrid,
            StartYear = (int)trida.Nastup,
            TeacherId = trida.Tridnictvi,
            ShortName = trida.Zkratka,
            Name = trida.Nazev,
            Year = (int)trida.Rocnik,
        };

        public static BakaTeacher ToTeacher(this Ucitele teacher) => new()
        {
            Code = teacher.InternKod,
            FamilyName = teacher.Prijmeni,
            GivenName = teacher.Jmeno,
            Role = teacher.Funkce,
            Deleted = teacher.DeletedRc,
        };

        public static BakaStudent ToStudent(this Zaci student) => new()
        {
            Code = student.InternKod,
            FamilyName = student.Prijmeni,
            GivenName = student.Jmeno,
            ClassRegNumber = (int)student.CTrVyk,
            ClassShortName = student.Trida,
        };
    }
}