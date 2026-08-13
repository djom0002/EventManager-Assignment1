using Assignment1_EventSignup.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignment1_EventSignup.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260810000000_Assignment3IdentitySignalR")]
    public partial class Assignment3IdentitySignalR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Attendees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizerUserId",
                table: "Events",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Attendees");

            migrationBuilder.DropColumn(
                name: "OrganizerUserId",
                table: "Events");
        }
    }
}
