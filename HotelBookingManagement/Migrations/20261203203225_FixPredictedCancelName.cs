using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBookingManagement.Migrations
{
    /// <inheritdoc />
    public partial class FixPredictedCancelName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PredictedCanel",
                table: "PredictionHistories",
                newName: "PredictedCancel");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PredictedCancel",
                table: "PredictionHistories",
                newName: "PredictedCanel");
        }
    }
}
