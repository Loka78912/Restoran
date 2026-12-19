using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restoran.Migrations
{
    /// <inheritdoc />
    public partial class SyncWithManualSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dish_Category_CategoryId",
                table: "Dish");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Employee_EmployeeId",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Visitor_Dish_DishId",
                table: "Visitor");

            migrationBuilder.DropForeignKey(
                name: "FK_Visitor_Order_OrderId",
                table: "Visitor");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropIndex(
                name: "IX_Visitor_DishId",
                table: "Visitor");

            migrationBuilder.DropIndex(
                name: "IX_Dish_CategoryId",
                table: "Dish");

            migrationBuilder.DropColumn(
                name: "DishId",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "PriceAtOrder",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Dish");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Visitor",
                newName: "Id_visitor");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "Visitor",
                newName: "TableNumber");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "Visitor",
                newName: "Id_employee");

            migrationBuilder.RenameIndex(
                name: "IX_Visitor_OrderId",
                table: "Visitor",
                newName: "IX_Visitor_Id_employee");

            migrationBuilder.RenameColumn(
                name: "TableNumber",
                table: "Order",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "Order",
                newName: "Id_visitor");

            migrationBuilder.RenameIndex(
                name: "IX_Order_EmployeeId",
                table: "Order",
                newName: "IX_Order_Id_visitor");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Employee",
                newName: "Id_employee");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "Employee",
                newName: "Post");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Employee",
                newName: "Patronymic");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Dish",
                newName: "Cost");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Dish",
                newName: "Id_dish");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateTime",
                table: "Visitor",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Visitor",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Visitor",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Patronymic",
                table: "Visitor",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Id_dish",
                table: "Order",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Employee",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "Employee",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Dish",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Dish",
                type: "TEXT",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Id_dish",
                table: "Order",
                column: "Id_dish");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Dish_Id_dish",
                table: "Order",
                column: "Id_dish",
                principalTable: "Dish",
                principalColumn: "Id_dish",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Visitor_Id_visitor",
                table: "Order",
                column: "Id_visitor",
                principalTable: "Visitor",
                principalColumn: "Id_visitor",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Visitor_Employee_Id_employee",
                table: "Visitor",
                column: "Id_employee",
                principalTable: "Employee",
                principalColumn: "Id_employee",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_Dish_Id_dish",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Order_Visitor_Id_visitor",
                table: "Order");

            migrationBuilder.DropForeignKey(
                name: "FK_Visitor_Employee_Id_employee",
                table: "Visitor");

            migrationBuilder.DropIndex(
                name: "IX_Order_Id_dish",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "DateTime",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "Patronymic",
                table: "Visitor");

            migrationBuilder.DropColumn(
                name: "Id_dish",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Dish");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Dish");

            migrationBuilder.RenameColumn(
                name: "Id_visitor",
                table: "Visitor",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TableNumber",
                table: "Visitor",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "Id_employee",
                table: "Visitor",
                newName: "OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_Visitor_Id_employee",
                table: "Visitor",
                newName: "IX_Visitor_OrderId");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "Order",
                newName: "TableNumber");

            migrationBuilder.RenameColumn(
                name: "Id_visitor",
                table: "Order",
                newName: "EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Order_Id_visitor",
                table: "Order",
                newName: "IX_Order_EmployeeId");

            migrationBuilder.RenameColumn(
                name: "Id_employee",
                table: "Employee",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Post",
                table: "Employee",
                newName: "Position");

            migrationBuilder.RenameColumn(
                name: "Patronymic",
                table: "Employee",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "Cost",
                table: "Dish",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "Id_dish",
                table: "Dish",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "DishId",
                table: "Visitor",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceAtOrder",
                table: "Visitor",
                type: "decimal(18, 2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Order",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Order",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Dish",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visitor_DishId",
                table: "Visitor",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_Dish_CategoryId",
                table: "Dish",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dish_Category_CategoryId",
                table: "Dish",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Order_Employee_EmployeeId",
                table: "Order",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Visitor_Dish_DishId",
                table: "Visitor",
                column: "DishId",
                principalTable: "Dish",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Visitor_Order_OrderId",
                table: "Visitor",
                column: "OrderId",
                principalTable: "Order",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
