using BakaRoster.Domain.Models.Bakalari;
using RosterLib.Domain;
using RosterLib.Domain.Rostering;
using RosterLib.Domain.Rostering.Enums;

namespace BakaRoster.Application.Mapping;

public static class BakaToOneRosterSnapshotMapper
{
    public static OneRosterSnapshot Map(BakaSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var orgs = MapOrgs(snapshot.Organizations);
        var classes = MapClasses(snapshot.Classes, orgs);
        var users = MapUsers(snapshot.Teachers, snapshot.Students, orgs);
        var roles = MapRoles(users, orgs);

        return new OneRosterSnapshot
        {
            Orgs = orgs,
            Classes = classes,
            Users = users,
            Roles = roles,

            // TODO: Add business-rule mapping once course/session/enrollment data sources are ready.
            Courses = [],
            AcademicSessions = [],
            Enrollments = [],
            Demographics = [],
            UserProfiles = []
        };
    }

    private static List<Org> MapOrgs(IEnumerable<BakaOrg> organizations)
    {
        return organizations
            .Select(org => new Org
            {
                SourcedId = org.Code,
                Name = org.Name,
                Type = OrgTypeEnum.School,
                Identifier = org.Code
            })
            .ToList();
    }

    private static List<Class> MapClasses(IEnumerable<BakaClass> classes, IReadOnlyList<Org> orgs)
    {
        var defaultSchoolSourcedId = orgs.FirstOrDefault()?.SourcedId ?? "school:unknown";

        return classes
            .Select(bakaClass => new Class
            {
                SourcedId = bakaClass.Code,
                Title = bakaClass.Name,
                CourseSourcedId = $"course:{bakaClass.Code}",
                ClassCode = bakaClass.ShortName,
                ClassType = ClassTypeEnum.Homeroom,
                SchoolSourcedId = defaultSchoolSourcedId,
                TermSourcedIds = [$"term:{bakaClass.StartYear}"],
                Grades = [bakaClass.Year.ToString()]
            })
            .ToList();
    }

    private static List<User> MapUsers(IEnumerable<BakaTeacher> teachers, IEnumerable<BakaStudent> students, IReadOnlyList<Org> orgs)
    {
        var primaryOrg = orgs.FirstOrDefault()?.SourcedId;

        var mappedTeachers = teachers.Select(teacher => new User
        {
            SourcedId = teacher.Code,
            Username = teacher.Code,
            GivenName = teacher.GivenName,
            FamilyName = teacher.FamilyName,
            EnabledUser = !teacher.Deleted,
            PrimaryOrgSourcedId = primaryOrg,
            Identifier = teacher.Code
        });

        var mappedStudents = students.Select(student => new User
        {
            SourcedId = student.Code,
            Username = student.Code,
            GivenName = student.GivenName,
            FamilyName = student.FamilyName,
            EnabledUser = true,
            PrimaryOrgSourcedId = primaryOrg,
            Identifier = student.Code,
            Grades = student.ClassRegNumber > 0 ? [student.ClassRegNumber.ToString()] : null
        });

        return mappedTeachers.Concat(mappedStudents).ToList();
    }

    private static List<Role> MapRoles(IEnumerable<User> users, IReadOnlyList<Org> orgs)
    {
        var primaryOrg = orgs.FirstOrDefault()?.SourcedId ?? "school:unknown";
        var roleLookup = users.ToDictionary(user => user.SourcedId, GetRoleForUser);

        return users
            .Select(user => new Role
            {
                SourcedId = $"role:{user.SourcedId}:{primaryOrg}:{roleLookup[user.SourcedId].Value}",
                UserSourcedId = user.SourcedId,
                OrgSourcedId = primaryOrg,
                RoleType = RoleTypeEnum.Primary,
                RoleName = roleLookup[user.SourcedId]
            })
            .ToList();
    }

    private static RoleEnum GetRoleForUser(User user)
    {
        // Minimal heuristic: users that carry grades are treated as students, otherwise teachers.
        return user.Grades is { Count: > 0 }
            ? RoleEnum.Student
            : RoleEnum.Teacher;
    }
}
