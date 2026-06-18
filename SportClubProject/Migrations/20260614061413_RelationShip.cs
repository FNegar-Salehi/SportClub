using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportClubProject.Migrations
{
    /// <inheritdoc />
    public partial class RelationShip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "Trainers",
                newName: "TrainingSessionId");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "Athletes",
                newName: "BookingId");

            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "BookingId",
                table: "TrainingSessions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TrainingSessionId",
                table: "Branches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Branches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Users_BranchId",
                table: "Users",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_BranchId",
                table: "TrainingSessions",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_TrainerId",
                table: "TrainingSessions",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_AthleteId",
                table: "Bookings",
                column: "AthleteId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TrainingSessionId",
                table: "Bookings",
                column: "TrainingSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Athletes_AthleteId",
                table: "Bookings",
                column: "AthleteId",
                principalTable: "Athletes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TrainingSessions_TrainingSessionId",
                table: "Bookings",
                column: "TrainingSessionId",
                principalTable: "TrainingSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Branches_BranchId",
                table: "TrainingSessions",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Trainers_TrainerId",
                table: "TrainingSessions",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Branches_BranchId",
                table: "Users",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Athletes_AthleteId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TrainingSessions_TrainingSessionId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Branches_BranchId",
                table: "TrainingSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Trainers_TrainerId",
                table: "TrainingSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Branches_BranchId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_BranchId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_TrainingSessions_BranchId",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_TrainingSessions_TrainerId",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_AthleteId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_TrainingSessionId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BookingId",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "TrainingSessionId",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Branches");

            migrationBuilder.RenameColumn(
                name: "TrainingSessionId",
                table: "Trainers",
                newName: "BranchId");

            migrationBuilder.RenameColumn(
                name: "BookingId",
                table: "Athletes",
                newName: "BranchId");
        }
    }
}
