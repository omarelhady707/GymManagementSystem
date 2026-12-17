using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeKeyToMimberShipEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberShip",
                table: "MemberShip");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "MemberShip",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [BaseEntitySequence]");

            migrationBuilder.AddColumn<DateTime>(
                name: "HireDate",
                table: "MemberShip",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GetDate()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateAt",
                table: "MemberShip",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Weight",
                table: "HealthRecords",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<decimal>(
                name: "Height",
                table: "HealthRecords",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberShip",
                table: "MemberShip",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MemberShip_MemberId",
                table: "MemberShip",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MemberShip",
                table: "MemberShip");

            migrationBuilder.DropIndex(
                name: "IX_MemberShip_MemberId",
                table: "MemberShip");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "MemberShip");

            migrationBuilder.DropColumn(
                name: "HireDate",
                table: "MemberShip");

            migrationBuilder.DropColumn(
                name: "UpdateAt",
                table: "MemberShip");

            migrationBuilder.AlterColumn<double>(
                name: "Weight",
                table: "HealthRecords",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "Height",
                table: "HealthRecords",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemberShip",
                table: "MemberShip",
                columns: new[] { "MemberId", "PlanId" });
        }
    }
}
