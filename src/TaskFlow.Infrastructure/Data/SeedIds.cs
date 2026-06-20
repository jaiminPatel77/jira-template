namespace TaskFlow.Infrastructure.Data;

public static class SeedIds
{
    public static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111101");
    public static readonly Guid ManagerUserId = Guid.Parse("11111111-1111-1111-1111-111111111102");
    public static readonly Guid DeveloperUserId = Guid.Parse("11111111-1111-1111-1111-111111111103");
    public static readonly Guid TesterUserId = Guid.Parse("11111111-1111-1111-1111-111111111104");
    public static readonly Guid ViewerUserId = Guid.Parse("11111111-1111-1111-1111-111111111105");

    public static readonly Guid CrmProjectId = Guid.Parse("22222222-2222-2222-2222-222222222201");

    public static readonly Guid AdminMemberId = Guid.Parse("33333333-3333-3333-3333-333333333301");
    public static readonly Guid ManagerMemberId = Guid.Parse("33333333-3333-3333-3333-333333333302");
    public static readonly Guid DeveloperMemberId = Guid.Parse("33333333-3333-3333-3333-333333333303");
    public static readonly Guid TesterMemberId = Guid.Parse("33333333-3333-3333-3333-333333333304");
    public static readonly Guid ViewerMemberId = Guid.Parse("33333333-3333-3333-3333-333333333305");

    public static readonly Guid FrontendLabelId = Guid.Parse("44444444-4444-4444-4444-444444444401");
    public static readonly Guid BackendLabelId = Guid.Parse("44444444-4444-4444-4444-444444444402");
    public static readonly Guid BugLabelId = Guid.Parse("44444444-4444-4444-4444-444444444403");
    public static readonly Guid UrgentLabelId = Guid.Parse("44444444-4444-4444-4444-444444444404");
    public static readonly Guid UiLabelId = Guid.Parse("44444444-4444-4444-4444-444444444405");

    public static readonly Guid Issue1Id = Guid.Parse("55555555-5555-5555-5555-555555555501");
    public static readonly Guid Issue2Id = Guid.Parse("55555555-5555-5555-5555-555555555502");
    public static readonly Guid Issue3Id = Guid.Parse("55555555-5555-5555-5555-555555555503");
    public static readonly Guid Issue4Id = Guid.Parse("55555555-5555-5555-5555-555555555504");
    public static readonly Guid Issue5Id = Guid.Parse("55555555-5555-5555-5555-555555555505");
    public static readonly Guid Issue6Id = Guid.Parse("55555555-5555-5555-5555-555555555506");
    public static readonly Guid Issue7Id = Guid.Parse("55555555-5555-5555-5555-555555555507");

    public static readonly DateTime SeedTimestamp = new(2025, 6, 1, 12, 0, 0, DateTimeKind.Utc);
}
