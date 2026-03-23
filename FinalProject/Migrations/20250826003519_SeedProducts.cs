using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "HasSizes", "ImageFile", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "TShirt", null, true, "Image (21).jpg", "White T-Shirt — Cat Print", 13m },
                    { 2, "TShirt", null, true, "Image (22).jpg", "White T-Shirt — Cute Print", 13m },
                    { 3, "TShirt", null, true, "Image (23).jpg", "Kids T-Shirt — Dinosaur Print", 7m },
                    { 4, "TShirt", null, true, "Image (24).jpg", "Women T-Shirt — Rabbit Print", 13m },
                    { 5, "TShirt", null, true, "Image (25).jpg", "Kids T-Shirt — Dog Print", 7m },
                    { 6, "TShirt", null, true, "Image (26).jpg", "Kids T-Shirt — Chameleon Print", 7m },
                    { 7, "TShirt", null, true, "Image (27).jpg", "Women T-Shirt — Cherry Print", 13m },
                    { 8, "TShirt", null, true, "Image (28).jpg", "Kids T-Shirt — Octopus Print", 7m },
                    { 101, "Tote", null, false, "Image (29).jpg", "Cute Tote Bag — Cherry Print", 6m },
                    { 102, "Tote", null, false, "Image (30).jpg", "Cute Black Tote Bag — Chameleon Print", 6m },
                    { 103, "Tote", null, false, "Image (31).jpg", "Cute Black Tote Bag — Rabbit Print", 6m },
                    { 104, "Tote", null, false, "Image (32).jpg", "Cute Tote Bag — Rabbit Print", 6m },
                    { 105, "Tote", null, false, "Image (33).jpg", "Beach Tote — Blue Seashell Print", 6m },
                    { 106, "Tote", null, false, "Image (34).jpg", "Cute Tote Bag — Gray Whale Print", 6m },
                    { 107, "Tote", null, false, "Image (35).jpg", "Cute Tote Bag — Small Dog Print", 6m },
                    { 108, "Tote", null, false, "Image (36).jpg", "Beach Tote — Crab Print", 6m },
                    { 109, "Tote", null, false, "Image (37).jpg", "Cute Tote Bag — Pink Cute Dragon Print", 6m },
                    { 110, "Tote", null, false, "Image (38).jpg", "Cute Tote Bag — Gray Cat Print", 6m },
                    { 111, "Tote", null, false, "Image (39).jpg", "Beach Tote — Crab Print", 6m },
                    { 112, "Tote", null, false, "Image (40).jpg", "Cute Tote — Pink Octopus Print", 6m },
                    { 113, "Tote", null, false, "Image (53).jpg", "Black Beach Tote — Starfish Print", 6m },
                    { 201, "Sticker", null, false, "Image (41).jpg", "Sticker", 0.10m },
                    { 202, "Sticker", null, false, "Image (42).jpg", "Sticker", 0.10m },
                    { 203, "Sticker", null, false, "Image (43).jpg", "Sticker", 0.10m },
                    { 204, "Sticker", null, false, "Image (44).jpg", "Sticker", 0.10m },
                    { 205, "Sticker", null, false, "Image (45).jpg", "Sticker", 0.10m },
                    { 206, "Sticker", null, false, "Image (46).jpg", "Sticker", 0.10m },
                    { 207, "Sticker", null, false, "Image (47).jpg", "Sticker", 0.10m },
                    { 208, "Sticker", null, false, "Image (48).jpg", "Sticker", 0.10m },
                    { 209, "Sticker", null, false, "Image (49).jpg", "Sticker", 0.10m },
                    { 210, "Sticker", null, false, "Image (50).jpg", "Sticker", 0.10m },
                    { 211, "Sticker", null, false, "Image (51).jpg", "Sticker", 0.10m },
                    { 212, "Sticker", null, false, "Image (52).jpg", "Sticker", 0.10m },
                    { 301, "Instant", null, false, "Image (54).jpg", "Vase with Pink Flowers", 25m },
                    { 302, "Instant", null, false, "Image (55).jpg", "Beautiful Girl — Pencil Drawing", 20m },
                    { 303, "Instant", null, false, "Image (56).jpg", "Young Woman — Pencil Drawing", 20m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 303);
        }
    }
}
