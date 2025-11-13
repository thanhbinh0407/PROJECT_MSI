using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROJECT_MSI.Migrations
{
    /// <inheritdoc />
    public partial class AddBadgeColorToMembershipRank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BadgeColor",
                table: "MembershipRanks",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BadgeColor",
                table: "MembershipRanks");
        }
    }
}
