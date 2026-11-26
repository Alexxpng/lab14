using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Laboratorio14A.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Accept the schema created by EnsureCreated in earlier versions of the lab.
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS "Customers" (
                    "idCustomers" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
                    "FirstName" TEXT NOT NULL,
                    "LastName" TEXT NOT NULL,
                    "DocumentNumber" TEXT NOT NULL,
                    "Email" TEXT NULL
                );

                CREATE TABLE IF NOT EXISTS "Products" (
                    "idProducts" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
                    "Name" TEXT NOT NULL,
                    "Price" TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS "Invoices" (
                    "idInvoices" INTEGER NOT NULL CONSTRAINT "PK_Invoices" PRIMARY KEY AUTOINCREMENT,
                    "Customers_idCustomers" INTEGER NOT NULL,
                    "Date" TEXT NOT NULL,
                    "InvoiceNumber" TEXT NOT NULL,
                    "Total" TEXT NOT NULL,
                    CONSTRAINT "FK_Invoices_Customers_Customers_idCustomers"
                        FOREIGN KEY ("Customers_idCustomers") REFERENCES "Customers" ("idCustomers") ON DELETE RESTRICT
                );

                CREATE TABLE IF NOT EXISTS "Details" (
                    "idDetails" INTEGER NOT NULL CONSTRAINT "PK_Details" PRIMARY KEY AUTOINCREMENT,
                    "Products_idProducts" INTEGER NOT NULL,
                    "Invoices_idInvoices" INTEGER NOT NULL,
                    "Amount" INTEGER NOT NULL,
                    "Price" TEXT NOT NULL,
                    "SubTotal" TEXT NOT NULL,
                    CONSTRAINT "FK_Details_Invoices_Invoices_idInvoices"
                        FOREIGN KEY ("Invoices_idInvoices") REFERENCES "Invoices" ("idInvoices") ON DELETE RESTRICT,
                    CONSTRAINT "FK_Details_Products_Products_idProducts"
                        FOREIGN KEY ("Products_idProducts") REFERENCES "Products" ("idProducts") ON DELETE RESTRICT
                );

                CREATE INDEX IF NOT EXISTS "IX_Details_Invoices_idInvoices" ON "Details" ("Invoices_idInvoices");
                CREATE INDEX IF NOT EXISTS "IX_Details_Products_idProducts" ON "Details" ("Products_idProducts");
                CREATE INDEX IF NOT EXISTS "IX_Invoices_Customers_idCustomers" ON "Invoices" ("Customers_idCustomers");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Details");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
