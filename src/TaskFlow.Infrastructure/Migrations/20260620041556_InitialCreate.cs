using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_Users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Issues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IssueNumber = table.Column<int>(type: "int", nullable: false),
                    IssueKey = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ReporterUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssigneeUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StoryPoints = table.Column<int>(type: "int", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RankOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Issues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Issues_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Issues_Users_AssigneeUserId",
                        column: x => x.AssigneeUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Issues_Users_ReporterUserId",
                        column: x => x.ReporterUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Labels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Labels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Labels_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectRole = table.Column<int>(type: "int", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Issues_IssueId",
                        column: x => x.IssueId,
                        principalTable: "Issues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IssueActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssueActivities_Issues_IssueId",
                        column: x => x.IssueId,
                        principalTable: "Issues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IssueActivities_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IssueLabels",
                columns: table => new
                {
                    IssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LabelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueLabels", x => new { x.IssueId, x.LabelId });
                    table.ForeignKey(
                        name: "FK_IssueLabels_Issues_IssueId",
                        column: x => x.IssueId,
                        principalTable: "Issues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IssueLabels_Labels_LabelId",
                        column: x => x.LabelId,
                        principalTable: "Labels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AvatarUrl", "CreatedAt", "Email", "FullName", "PasswordHash", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111101"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "admin@taskflow.local", "Admin User", "AQAAAAIAAYagAAAAEN8irPPx6XbgyDO18xIoQq9tE/09+EBSwuZTnIqkJDl4jEQ6OF8mSeDnKm1JyvzgXg==", 1, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-1111-1111-1111-111111111102"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "manager@taskflow.local", "Project Manager", "AQAAAAIAAYagAAAAEFxgX6qJh68+vpZREoLy5/qAgqlcoFWFteawOJU4RAWmHbOd8/MdoerApXgBa/F2JQ==", 2, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "developer@taskflow.local", "Developer User", "AQAAAAIAAYagAAAAEHmEBAKSxHJUv/aDk/e/5nSLCrzADC2UuSyGwpWmxQQ1bbbho1P9+sXVnO2F2sfjDQ==", 3, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-1111-1111-1111-111111111104"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "tester@taskflow.local", "Tester User", "AQAAAAIAAYagAAAAEFJ4jIoXdsbvBA4pyRYk0ab98XxsCERkagjQEPmWKNaFpaM+FNQVwYNoVdb1/JZ4eg==", 4, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-1111-1111-1111-111111111105"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "viewer@taskflow.local", "Viewer User", "AQAAAAIAAYagAAAAELvXAZviT+q02HxJcu1lleiMCP2MOjx+BDk8RBCUknY+t2zx7zi2l3N4UIZjV+nNmA==", 5, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "IsArchived", "Key", "Name", "OwnerUserId", "UpdatedAt" },
                values: new object[] { new Guid("22222222-2222-2222-2222-222222222201"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Customer relationship management platform for TaskFlow demo data.", false, "CRM", "CRM Project", new Guid("11111111-1111-1111-1111-111111111101"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Issues",
                columns: new[] { "Id", "AssigneeUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IssueKey", "IssueNumber", "Priority", "ProjectId", "RankOrder", "ReporterUserId", "Status", "StoryPoints", "Title", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5555-5555-555555555501"), new Guid("11111111-1111-1111-1111-111111111103"), new DateTime(2025, 6, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Setup authentication — seeded demo issue for the CRM project.", null, "CRM-1", 1, 4, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111101"), 7, 5, "Setup authentication", 3, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555502"), new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Create dashboard UI — seeded demo issue for the CRM project.", null, "CRM-2", 2, 3, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111102"), 3, 8, "Create dashboard UI", 2, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555503"), new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Build Kanban board — seeded demo issue for the CRM project.", null, "CRM-3", 3, 4, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111102"), 2, 13, "Build Kanban board", 2, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555504"), new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Add drag and drop — seeded demo issue for the CRM project.", null, "CRM-4", 4, 3, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111103"), 4, 5, "Add drag and drop", 3, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555505"), new Guid("11111111-1111-1111-1111-111111111104"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Implement comments — seeded demo issue for the CRM project.", null, "CRM-5", 5, 3, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111103"), 5, 3, "Implement comments", 3, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555506"), new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Fix login validation bug — seeded demo issue for the CRM project.", null, "CRM-6", 6, 6, new Guid("22222222-2222-2222-2222-222222222201"), 0, new Guid("11111111-1111-1111-1111-111111111104"), 1, 2, "Fix login validation bug", 4, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555507"), new Guid("11111111-1111-1111-1111-111111111103"), null, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Add project member page — seeded demo issue for the CRM project.", null, "CRM-7", 7, 3, new Guid("22222222-2222-2222-2222-222222222201"), 1, new Guid("11111111-1111-1111-1111-111111111102"), 2, 5, "Add project member page", 3, new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Labels",
                columns: new[] { "Id", "Color", "Name", "ProjectId" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444401"), "#2563EB", "Frontend", new Guid("22222222-2222-2222-2222-222222222201") },
                    { new Guid("44444444-4444-4444-4444-444444444402"), "#7C3AED", "Backend", new Guid("22222222-2222-2222-2222-222222222201") },
                    { new Guid("44444444-4444-4444-4444-444444444403"), "#DC2626", "Bug", new Guid("22222222-2222-2222-2222-222222222201") },
                    { new Guid("44444444-4444-4444-4444-444444444404"), "#EA580C", "Urgent", new Guid("22222222-2222-2222-2222-222222222201") },
                    { new Guid("44444444-4444-4444-4444-444444444405"), "#0891B2", "UI", new Guid("22222222-2222-2222-2222-222222222201") }
                });

            migrationBuilder.InsertData(
                table: "ProjectMembers",
                columns: new[] { "Id", "JoinedAt", "ProjectId", "ProjectRole", "UserId" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333301"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222201"), 1, new Guid("11111111-1111-1111-1111-111111111101") },
                    { new Guid("33333333-3333-3333-3333-333333333302"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222201"), 2, new Guid("11111111-1111-1111-1111-111111111102") },
                    { new Guid("33333333-3333-3333-3333-333333333303"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222201"), 3, new Guid("11111111-1111-1111-1111-111111111103") },
                    { new Guid("33333333-3333-3333-3333-333333333304"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222201"), 4, new Guid("11111111-1111-1111-1111-111111111104") },
                    { new Guid("33333333-3333-3333-3333-333333333305"), new DateTime(2025, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222201"), 5, new Guid("11111111-1111-1111-1111-111111111105") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IssueId_CreatedAt",
                table: "Comments",
                columns: new[] { "IssueId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueActivities_IssueId_CreatedAt",
                table: "IssueActivities",
                columns: new[] { "IssueId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_IssueActivities_UserId",
                table: "IssueActivities",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueLabels_IssueId_LabelId",
                table: "IssueLabels",
                columns: new[] { "IssueId", "LabelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IssueLabels_LabelId",
                table: "IssueLabels",
                column: "LabelId");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_AssigneeUserId",
                table: "Issues",
                column: "AssigneeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_DueDate",
                table: "Issues",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_Priority",
                table: "Issues",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_ProjectId_IssueKey",
                table: "Issues",
                columns: new[] { "ProjectId", "IssueKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Issues_ProjectId_IssueNumber",
                table: "Issues",
                columns: new[] { "ProjectId", "IssueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Issues_ProjectId_Status_RankOrder",
                table: "Issues",
                columns: new[] { "ProjectId", "Status", "RankOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Issues_ReporterUserId",
                table: "Issues",
                column: "ReporterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Labels_ProjectId_Name",
                table: "Labels",
                columns: new[] { "ProjectId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMembers_ProjectId_UserId",
                table: "ProjectMembers",
                columns: new[] { "ProjectId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMembers_UserId",
                table: "ProjectMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Key",
                table: "Projects",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_OwnerUserId",
                table: "Projects",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "IssueActivities");

            migrationBuilder.DropTable(
                name: "IssueLabels");

            migrationBuilder.DropTable(
                name: "ProjectMembers");

            migrationBuilder.DropTable(
                name: "Issues");

            migrationBuilder.DropTable(
                name: "Labels");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
