using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Employee_Information_Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpNo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    EmpName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    EmpBday = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    EmpGender = table.Column<string>(type: "varchar(6)", maxLength: 6, nullable: false),
                    EmpContact = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
