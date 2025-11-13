using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROJECT_MSI.Migrations
{
    /// <inheritdoc />
    public partial class AddCartOrderGroupIdToRentalOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CartOrderGroupId",
                table: "RentalOrders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CartOrderGroupId",
                table: "RentalOrders");
        }
    }
}
