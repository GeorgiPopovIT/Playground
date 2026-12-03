using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraphQLTutorial.GraphQL.Migrations;

/// <inheritdoc />
public partial class _20261203160821_Refactoring : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Sessions_Sessions_SessionId",
            table: "Sessions");

        migrationBuilder.DropForeignKey(
            name: "FK_SessionSpeaker_Sessions_SessionId",
            table: "SessionSpeaker");

        migrationBuilder.DropForeignKey(
            name: "FK_SessionSpeaker_Speakers_SpeakerId",
            table: "SessionSpeaker");

        migrationBuilder.DropForeignKey(
            name: "FK_Speakers_Speakers_SpeakerId",
            table: "Speakers");

        migrationBuilder.DropIndex(
            name: "IX_Speakers_SpeakerId",
            table: "Speakers");

        migrationBuilder.DropIndex(
            name: "IX_Sessions_SessionId",
            table: "Sessions");

        migrationBuilder.DropColumn(
            name: "SpeakerId",
            table: "Speakers");

        migrationBuilder.DropColumn(
            name: "SessionId",
            table: "Sessions");

        migrationBuilder.RenameColumn(
            name: "SpeakerId",
            table: "SessionSpeaker",
            newName: "SpeakersId");

        migrationBuilder.RenameColumn(
            name: "SessionId",
            table: "SessionSpeaker",
            newName: "SessionsId");

        migrationBuilder.RenameIndex(
            name: "IX_SessionSpeaker_SpeakerId",
            table: "SessionSpeaker",
            newName: "IX_SessionSpeaker_SpeakersId");

        migrationBuilder.AddForeignKey(
            name: "FK_SessionSpeaker_Sessions_SessionsId",
            table: "SessionSpeaker",
            column: "SessionsId",
            principalTable: "Sessions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_SessionSpeaker_Speakers_SpeakersId",
            table: "SessionSpeaker",
            column: "SpeakersId",
            principalTable: "Speakers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SessionSpeaker_Sessions_SessionsId",
            table: "SessionSpeaker");

        migrationBuilder.DropForeignKey(
            name: "FK_SessionSpeaker_Speakers_SpeakersId",
            table: "SessionSpeaker");

        migrationBuilder.RenameColumn(
            name: "SpeakersId",
            table: "SessionSpeaker",
            newName: "SpeakerId");

        migrationBuilder.RenameColumn(
            name: "SessionsId",
            table: "SessionSpeaker",
            newName: "SessionId");

        migrationBuilder.RenameIndex(
            name: "IX_SessionSpeaker_SpeakersId",
            table: "SessionSpeaker",
            newName: "IX_SessionSpeaker_SpeakerId");

        migrationBuilder.AddColumn<int>(
            name: "SpeakerId",
            table: "Speakers",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SessionId",
            table: "Sessions",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Speakers_SpeakerId",
            table: "Speakers",
            column: "SpeakerId");

        migrationBuilder.CreateIndex(
            name: "IX_Sessions_SessionId",
            table: "Sessions",
            column: "SessionId");

        migrationBuilder.AddForeignKey(
            name: "FK_Sessions_Sessions_SessionId",
            table: "Sessions",
            column: "SessionId",
            principalTable: "Sessions",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_SessionSpeaker_Sessions_SessionId",
            table: "SessionSpeaker",
            column: "SessionId",
            principalTable: "Sessions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_SessionSpeaker_Speakers_SpeakerId",
            table: "SessionSpeaker",
            column: "SpeakerId",
            principalTable: "Speakers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Speakers_Speakers_SpeakerId",
            table: "Speakers",
            column: "SpeakerId",
            principalTable: "Speakers",
            principalColumn: "Id");
    }
}
