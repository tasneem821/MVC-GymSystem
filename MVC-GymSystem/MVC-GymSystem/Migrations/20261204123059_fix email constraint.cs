using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_GymSystem.Migrations
{
    /// <inheritdoc />
    public partial class fixemailconstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailConstraint",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneConstraint",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailConstraint1",
                table: "Trainers",
                sql: "Email LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneConstraint1",
                table: "Trainers",
                sql: "LEN(Phone)=11 AND (Phone LIKE '012%' OR Phone LIKE '011%' OR Phone LIKE '010%'  OR Phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailConstraint",
                table: "Members",
                sql: "Email LIKE '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneConstraint",
                table: "Members",
                sql: "LEN(Phone)=11 AND (Phone LIKE '012%' OR Phone LIKE '011%' OR Phone LIKE '010%'  OR Phone LIKE '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneConstraint1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailConstraint",
                table: "Members");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneConstraint",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailConstraint1",
                table: "Trainers",
                sql: "Email LIKE '-%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneConstraint1",
                table: "Trainers",
                sql: "LEN(Phone)=11 AND (Phone LIKE '012%' OR Phone LIKE '011%' OR Phone LIKE '010%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailConstraint",
                table: "Members",
                sql: "Email LIKE '-%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneConstraint",
                table: "Members",
                sql: "LEN(Phone)=11 AND (Phone LIKE '012%' OR Phone LIKE '011%' OR Phone LIKE '010%')");
        }
    }
}
