using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TimeManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPriorityAndStatusConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_tasks_priority",
                table: "tasks",
                sql: "priority IN ('HIGH', 'MEDIUM', 'LOW')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_tasks_status",
                table: "tasks",
                sql: "status IN ('PENDING', 'IN_PROGRESS', 'COMPLETED')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_tasks_priority",
                table: "tasks");

            migrationBuilder.DropCheckConstraint(
                name: "CK_tasks_status",
                table: "tasks");
        }
    }
}
