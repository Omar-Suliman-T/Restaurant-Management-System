using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace My_Resturant.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Codes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    discountCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Codes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "LookupTypes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookupTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "LoolupItems",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    lookupTypeID = table.Column<int>(type: "int", nullable: true),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoolupItems", x => x.id);
                    table.ForeignKey(
                        name: "FK_LoolupItems_LookupTypes_lookupTypeID",
                        column: x => x.lookupTypeID,
                        principalTable: "LookupTypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<int>(type: "int", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_Categories_LoolupItems_name",
                        column: x => x.name,
                        principalTable: "LoolupItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Ingrediants",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    unit = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    expiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    costPerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    availableQuantity = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingrediants", x => x.id);
                    table.CheckConstraint("CK_Ingrediant_ExpiryDate", "[expiryDate] > [creationDate]");
                    table.CheckConstraint("CK_Ingrediant_Quantity", "[availableQuantity] >= 0");
                    table.ForeignKey(
                        name: "FK_Ingrediants_LoolupItems_unit",
                        column: x => x.unit,
                        principalTable: "LoolupItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    firstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    lastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    password = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    role = table.Column<int>(type: "int", nullable: true, defaultValueSql: "12"),
                    passwordResetCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    passwordResetExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.id);
                    table.CheckConstraint("CH_password_Length", "LEN(password) >= 5");
                    table.ForeignKey(
                        name: "FK_People_LoolupItems_role",
                        column: x => x.role,
                        principalTable: "LoolupItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    price = table.Column<double>(type: "float", nullable: false),
                    categoryId = table.Column<int>(type: "int", nullable: true),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stock = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.id);
                    table.ForeignKey(
                        name: "FK_Items_Categories_categoryId",
                        column: x => x.categoryId,
                        principalTable: "Categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Meals",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    categoryId = table.Column<int>(type: "int", nullable: true),
                    price = table.Column<double>(type: "float", nullable: false),
                    stock = table.Column<int>(type: "int", nullable: false),
                    details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meals", x => x.id);
                    table.ForeignKey(
                        name: "FK_Meals_Categories_categoryId",
                        column: x => x.categoryId,
                        principalTable: "Categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    personId = table.Column<int>(type: "int", nullable: false),
                    orderStatus = table.Column<int>(type: "int", nullable: false),
                    deliveryAdress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    costumerNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rating = table.Column<int>(type: "int", nullable: true),
                    netPrice = table.Column<double>(type: "float", nullable: false),
                    discountCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_Orders_LoolupItems_orderStatus",
                        column: x => x.orderStatus,
                        principalTable: "LoolupItems",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Orders_LoolupItems_rating",
                        column: x => x.rating,
                        principalTable: "LoolupItems",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Orders_People_personId",
                        column: x => x.personId,
                        principalTable: "People",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    reservationTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    numberOfPeople = table.Column<int>(type: "int", nullable: false),
                    specialRequests = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReservationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<int>(type: "int", nullable: true),
                    Personid = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.id);
                    table.ForeignKey(
                        name: "FK_Reservations_LoolupItems_status",
                        column: x => x.status,
                        principalTable: "LoolupItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Reservations_People_Personid",
                        column: x => x.Personid,
                        principalTable: "People",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "IngrediantItem",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IngrediantId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    quantityRequired = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngrediantItem", x => x.id);
                    table.ForeignKey(
                        name: "FK_IngrediantItem_Ingrediants_IngrediantId",
                        column: x => x.IngrediantId,
                        principalTable: "Ingrediants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IngrediantItem_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MealDetails",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    itemID = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    mealID = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealDetails", x => x.id);
                    table.ForeignKey(
                        name: "FK_MealDetails_Items_itemID",
                        column: x => x.itemID,
                        principalTable: "Items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MealDetails_Meals_mealID",
                        column: x => x.mealID,
                        principalTable: "Meals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmailLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    EmailType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    RecommendedItems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailLogs_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmailLogs_People_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "People",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItemDetails",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    orderId = table.Column<int>(type: "int", nullable: false),
                    itemId = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemDetails", x => x.id);
                    table.ForeignKey(
                        name: "FK_OrderItemDetails_Items_itemId",
                        column: x => x.itemId,
                        principalTable: "Items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItemDetails_Orders_orderId",
                        column: x => x.orderId,
                        principalTable: "Orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderMealDetails",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    orderId = table.Column<int>(type: "int", nullable: false),
                    mealId = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    creationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    modificationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderMealDetails", x => x.id);
                    table.ForeignKey(
                        name: "FK_OrderMealDetails_Meals_mealId",
                        column: x => x.mealId,
                        principalTable: "Meals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderMealDetails_Orders_orderId",
                        column: x => x.orderId,
                        principalTable: "Orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "LookupTypes",
                columns: new[] { "id", "modificationDate", "name" },
                values: new object[,]
                {
                    { 1, null, "CategoryName" },
                    { 2, null, "Status" },
                    { 3, null, "Unit" },
                    { 4, null, "Role" },
                    { 5, null, "Rateing" }
                });

            migrationBuilder.InsertData(
                table: "LoolupItems",
                columns: new[] { "id", "lookupTypeID", "modificationDate", "name" },
                values: new object[,]
                {
                    { 1, 1, null, "Fast Food" },
                    { 2, 1, null, "Italian" },
                    { 3, 1, null, "Healty" },
                    { 4, 2, null, "New" },
                    { 5, 2, null, "Confirmed" },
                    { 6, 2, null, "Cancelled" },
                    { 7, 2, null, "Delivered" },
                    { 8, 3, null, "Gm" },
                    { 9, 3, null, "Ml" },
                    { 10, 3, null, "Pieces" },
                    { 11, 4, null, "Admin" },
                    { 12, 4, null, "customer" },
                    { 13, 5, null, "Very bad" },
                    { 14, 5, null, "Bad" },
                    { 15, 5, null, "Good" },
                    { 16, 5, null, "Very Good" },
                    { 17, 5, null, "Excellent" },
                    { 18, 2, null, "Completed" }
                });

            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "id", "creationDate", "email", "firstName", "isActive", "lastName", "modificationDate", "password", "passwordResetCode", "passwordResetExpiry", "phone", "role" },
                values: new object[] { 1, new DateTime(2025, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), "6D7C381F8597F4DFB9D47ABBEE793CCC5DBAFCD5ECB7B4A02C436C2AB27D57B0DAD78FE14BBC0AAC76C1CBB124728E51", "Omar", true, "Suliman", null, "A48646AF11C3BC78393F42E2247557917DCC5BD3062E2A3F63C02AC26056AF3C493DFA67FD585EFC59D0D13FF3DD95DD", null, null, "079428423", 11 });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_name",
                table: "Categories",
                column: "name",
                unique: true,
                filter: "[name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmailLogs_CustomerId",
                table: "EmailLogs",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailLogs_OrderId",
                table: "EmailLogs",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_IngrediantItem_IngrediantId",
                table: "IngrediantItem",
                column: "IngrediantId");

            migrationBuilder.CreateIndex(
                name: "IX_IngrediantItem_ItemId",
                table: "IngrediantItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_name",
                table: "Ingrediants",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_unit",
                table: "Ingrediants",
                column: "unit");

            migrationBuilder.CreateIndex(
                name: "IX_Items_categoryId",
                table: "Items",
                column: "categoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_name",
                table: "Items",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LookupTypes_name",
                table: "LookupTypes",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoolupItems_lookupTypeID",
                table: "LoolupItems",
                column: "lookupTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_LoolupItems_name",
                table: "LoolupItems",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MealDetails_itemID",
                table: "MealDetails",
                column: "itemID");

            migrationBuilder.CreateIndex(
                name: "IX_MealDetails_mealID",
                table: "MealDetails",
                column: "mealID");

            migrationBuilder.CreateIndex(
                name: "IX_Meals_categoryId",
                table: "Meals",
                column: "categoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemDetails_itemId",
                table: "OrderItemDetails",
                column: "itemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemDetails_orderId",
                table: "OrderItemDetails",
                column: "orderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderMealDetails_mealId",
                table: "OrderMealDetails",
                column: "mealId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderMealDetails_orderId",
                table: "OrderMealDetails",
                column: "orderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_orderStatus",
                table: "Orders",
                column: "orderStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_personId",
                table: "Orders",
                column: "personId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_rating",
                table: "Orders",
                column: "rating");

            migrationBuilder.CreateIndex(
                name: "IX_People_email",
                table: "People",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_People_password",
                table: "People",
                column: "password",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_People_role",
                table: "People",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Personid",
                table: "Reservations",
                column: "Personid");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_status",
                table: "Reservations",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Codes");

            migrationBuilder.DropTable(
                name: "EmailLogs");

            migrationBuilder.DropTable(
                name: "IngrediantItem");

            migrationBuilder.DropTable(
                name: "MealDetails");

            migrationBuilder.DropTable(
                name: "OrderItemDetails");

            migrationBuilder.DropTable(
                name: "OrderMealDetails");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Ingrediants");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Meals");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "LoolupItems");

            migrationBuilder.DropTable(
                name: "LookupTypes");
        }
    }
}
