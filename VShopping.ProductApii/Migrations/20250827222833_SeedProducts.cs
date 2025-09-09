using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VShopping.ProductApii.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("INSERT INTO Products (Name, Price, Stock, Description, ImageURL, CategoryId) " +
                "VALUES ('Caneta', 29.90, 30, 'Caneta de algodão confortável', 'Caneta.jpg', '1')");
            mb.Sql("INSERT INTO Products (Name, Price, Stock, Description, ImageURL, CategoryId) " +
                "VALUES ('Lapís', 30.90, 20, 'Lapís de algodão confortável', 'Lapís.jpg', '1')");
            mb.Sql("INSERT INTO Products (Name, Price, Stock, Description, ImageURL, CategoryId) " +
                "VALUES ('Borracha', 49.90, 10, 'Borracha de algodão confortável', 'borracha.jpg', '1')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("DELETE FROM Products WHERE Name IN ('Caneta', 'Lapís', 'Borracha')");
        }
    }
}
