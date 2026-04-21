using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTourSite.Migrations
{
    /// <inheritdoc />
    public partial class UpdateImagePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "/img/11.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/img/кавказ.wepb");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "/img/12.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "/img/1.jfif");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "/img/2.jfif");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "/img/golden-ring.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/img/dombay.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "/img/kamchatka.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "/img/spb.jpg");

            migrationBuilder.UpdateData(
                table: "Tours",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "/img/murmansk.jpg");
        }
    }
}
