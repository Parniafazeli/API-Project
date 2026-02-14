using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Calender.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Event",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    StartDateTimeUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DurationMinutes = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Event", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Event",
                columns: new[] { "Id", "DurationMinutes", "StartDateTimeUtc", "Title" },
                values: new object[,]
                {
                    { 1, 180, new DateTime(2024, 5, 18, 12, 0, 0, 0, DateTimeKind.Utc), "Dentist Appointment" },
                    { 2, 90, new DateTime(2024, 4, 5, 3, 0, 0, 0, DateTimeKind.Utc), "Advanced Programming Class" },
                    { 3, 90, new DateTime(2024, 4, 7, 3, 0, 0, 0, DateTimeKind.Utc), " Programming " },
                    { 4, 120, new DateTime(2024, 4, 9, 3, 0, 0, 0, DateTimeKind.Utc), "meeting friends" },
                    { 5, 120, new DateTime(2024, 6, 11, 14, 0, 0, 0, DateTimeKind.Utc), "Workshop" },
                    { 6, 45, new DateTime(2024, 6, 10, 13, 0, 0, 0, DateTimeKind.Utc), "Lunch" },
                    { 7, 75, new DateTime(2024, 6, 12, 13, 0, 0, 0, DateTimeKind.Utc), "sleeping" },
                    { 8, 90, new DateTime(2024, 6, 22, 15, 30, 0, 0, DateTimeKind.Utc), "Client Project Presentation" },
                    { 9, 120, new DateTime(2024, 6, 14, 16, 0, 0, 0, DateTimeKind.Utc), "Hangout with Friends" },
                    { 10, 90, new DateTime(2024, 6, 12, 17, 0, 0, 0, DateTimeKind.Utc), "Weekly Grocery Shopping" },
                    { 11, 150, new DateTime(2024, 6, 19, 20, 0, 0, 0, DateTimeKind.Utc), "Movie Night" },
                    { 12, 60, new DateTime(2024, 6, 10, 7, 0, 0, 0, DateTimeKind.Utc), "Gym Workout" },
                    { 13, 45, new DateTime(2024, 6, 13, 6, 30, 0, 0, DateTimeKind.Utc), "Yoga Class" },
                    { 14, 30, new DateTime(2024, 6, 16, 6, 0, 0, 0, DateTimeKind.Utc), "Morning Run" },
                    { 15, 90, new DateTime(2024, 6, 21, 19, 0, 0, 0, DateTimeKind.Utc), "Family Dinner" },
                    { 16, 30, new DateTime(2024, 6, 24, 16, 30, 0, 0, DateTimeKind.Utc), "Parent-Teacher Conference" },
                    { 17, 180, new DateTime(2024, 6, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Concert" },
                    { 18, 120, new DateTime(2024, 6, 29, 11, 0, 0, 0, DateTimeKind.Utc), "Museum Visit" },
                    { 19, 90, new DateTime(2024, 6, 30, 6, 45, 0, 0, DateTimeKind.Utc), "Flight to Conference" },
                    { 20, 60, new DateTime(2024, 7, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Conference Keynote" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Event");
        }
    }
}
