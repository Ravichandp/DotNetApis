using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnquiryApi.Migrations;

/// <inheritdoc />
public partial class _20261129182222_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Category",
            columns: table => new
            {
                categoryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                categoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                isActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Category", x => x.categoryId);
            });

        migrationBuilder.CreateTable(
            name: "Enquiries",
            columns: table => new
            {
                enquiryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                customerPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                customerEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                categoryId = table.Column<int>(type: "int", nullable: false),
                statusId = table.Column<int>(type: "int", nullable: false),
                enquiryType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                enquiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                followUpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                feedback = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Enquiries", x => x.enquiryId);
            });

        migrationBuilder.CreateTable(
            name: "Status",
            columns: table => new
            {
                statusId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                statusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                isActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Status", x => x.statusId);
            });

        migrationBuilder.InsertData(
            table: "Category",
            columns: new[] { "categoryId", "categoryName", "isActive" },
            values: new object[,]
            {
                { 1, "Mobiles", true },
                { 2, "Vehicles", false }
            });

        migrationBuilder.InsertData(
            table: "Enquiries",
            columns: new[] { "enquiryId", "categoryId", "customerEmail", "customerName", "customerPhone", "enquiryDate", "enquiryType", "feedback", "followUpDate", "message", "statusId" },
            values: new object[] { 1, 1, "test@gmail.com", "Test", "9988997799", new DateTime(2026, 11, 29, 0, 0, 0, DateTimeKind.Utc), "New", "This is test feedback", new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), "THis is test message", 1 });

        migrationBuilder.InsertData(
            table: "Status",
            columns: new[] { "statusId", "isActive", "statusName" },
            values: new object[,]
            {
                { 1, true, "Pending" },
                { 2, true, "In Progress" },
                { 3, true, "On Hold" },
                { 4, true, "Closed" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Category");

        migrationBuilder.DropTable(
            name: "Enquiries");

        migrationBuilder.DropTable(
            name: "Status");
    }
}
