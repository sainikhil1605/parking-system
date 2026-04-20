using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartParking.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddValidationAndDatabaseConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bookings_SlotId_BookingDate_TimeSlotId",
                table: "Bookings");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Roles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "Payments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Manual",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "Payments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "USD",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "ParkingSlots",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "ParkingLocations",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TimeSlots_Name",
                table: "TimeSlots",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_TimeSlots_EndTimeAfterStartTime",
                table: "TimeSlots",
                sql: "[EndTime] > [StartTime]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Payments_Amount_Positive",
                table: "Payments",
                sql: "[Amount] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EntryExitLogs_DurationHours_NonNegative",
                table: "EntryExitLogs",
                sql: "[DurationHours] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EntryExitLogs_ExtraCharges_NonNegative",
                table: "EntryExitLogs",
                sql: "[ExtraCharges] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_SlotId_BookingDate_TimeSlotId",
                table: "Bookings",
                columns: new[] { "SlotId", "BookingDate", "TimeSlotId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bookings_TotalAmount_NonNegative",
                table: "Bookings",
                sql: "[TotalAmount] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_TimeSlots_Name",
                table: "TimeSlots");

            migrationBuilder.DropCheckConstraint(
                name: "CK_TimeSlots_EndTimeAfterStartTime",
                table: "TimeSlots");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Payments_Amount_Positive",
                table: "Payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EntryExitLogs_DurationHours_NonNegative",
                table: "EntryExitLogs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EntryExitLogs_ExtraCharges_NonNegative",
                table: "EntryExitLogs");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_SlotId_BookingDate_TimeSlotId",
                table: "Bookings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Bookings_TotalAmount_NonNegative",
                table: "Bookings");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "Payments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Manual");

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "Payments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldDefaultValue: "USD");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "ParkingSlots",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "ParkingLocations",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_SlotId_BookingDate_TimeSlotId",
                table: "Bookings",
                columns: new[] { "SlotId", "BookingDate", "TimeSlotId" });
        }
    }
}
