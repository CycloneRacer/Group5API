using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group5API.Migrations
{
    /// <inheritdoc />
    public partial class initialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavoriteMovie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteMovie", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hobby = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Snacks",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    firstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    favSnack = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Snacks", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TeamMember",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Major = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMember", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "FavoriteMovie",
                columns: new[] { "Id", "Director", "Genre", "Rating", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Henry Selick", "Animation", 7.7999999999999998, 2009, "Coraline" },
                    { 2, "Paul Feig", "Comedy", 6.7999999999999998, 2011, "Bridesmaids" },
                    { 3, "Rob Savage", "Horror", 7.2000000000000002, 2026, "Other Mommy" },
                    { 4, "Bob Persichetti", "Animation", 8.4000000000000004, 2018, "Spider-Man: Into the Spider-Verse" },
                    { 5, "Jordan Peele", "Horror", 7.7999999999999998, 2017, "Get Out" },
                    { 6, "Phil Lord", "Animation", 7.7000000000000002, 2014, "The Lego Movie" }
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "Category", "Description", "Hobby", "Name" },
                values: new object[,]
                {
                    { 1, "Performing Arts", "Performing in UC's acapella group", "Singing", "Kyle Rosa" },
                    { 2, "Physical", "Weight lifting, cardio, and Pilates", "Working Out", "Marley Chilenski" },
                    { 3, "Intellectual", "Reading books", "Reading", "Claire Battelle" },
                    { 4, "Physical", "Performing steps to music", "Dancing", "Deshyah Anderson" }
                });

            migrationBuilder.InsertData(
                table: "Snacks",
                columns: new[] { "ID", "favSnack", "firstName", "lastName" },
                values: new object[,]
                {
                    { 1, "Ritz", "Claire", "Battelle" },
                    { 2, "Goldfish", "Marley", "Chilenski" },
                    { 3, "Goldfish", "Kyle", "Rosa" },
                    { 4, "Oreos", "Deshyah", "Anderson" }
                });

            migrationBuilder.InsertData(
                table: "TeamMember",
                columns: new[] { "Id", "Email", "Major", "Name", "Year" },
                values: new object[,]
                {
                    { 1, "rosake@mail.uc.edu", "Cybersecurity", "Kyle Rosa", "Senior" },
                    { 2, "chilenme@mail.uc.edu", "Software Application Development", "Marley Chilenski", "Junior" },
                    { 3, "battelci@mail.uc.edu", "Software Application Development", "Claire Battelle", "Sophomore" },
                    { 4, "ander3dy@mail.uc.edu", "Software Application Development", "Deshyah Anderson", "Junior" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteMovie");

            migrationBuilder.DropTable(
                name: "Hobbies");

            migrationBuilder.DropTable(
                name: "Snacks");

            migrationBuilder.DropTable(
                name: "TeamMember");
        }
    }
}
