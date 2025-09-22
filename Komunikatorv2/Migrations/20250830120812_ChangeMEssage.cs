using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Komunikatorv2.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMEssage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messeges_Chats_ChatId",
                table: "Messeges");

            migrationBuilder.DropForeignKey(
                name: "FK_Messeges_Users_UserId",
                table: "Messeges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Messeges",
                table: "Messeges");

            migrationBuilder.RenameTable(
                name: "Messeges",
                newName: "Messages");

            migrationBuilder.RenameIndex(
                name: "IX_Messeges_UserId",
                table: "Messages",
                newName: "IX_Messages_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Messeges_ChatId",
                table: "Messages",
                newName: "IX_Messages_ChatId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messages",
                table: "Messages",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Chats_ChatId",
                table: "Messages",
                column: "ChatId",
                principalTable: "Chats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Users_UserId",
                table: "Messages",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Chats_ChatId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Users_UserId",
                table: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Messages",
                table: "Messages");

            migrationBuilder.RenameTable(
                name: "Messages",
                newName: "Messeges");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_UserId",
                table: "Messeges",
                newName: "IX_Messeges_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_ChatId",
                table: "Messeges",
                newName: "IX_Messeges_ChatId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messeges",
                table: "Messeges",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messeges_Chats_ChatId",
                table: "Messeges",
                column: "ChatId",
                principalTable: "Chats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messeges_Users_UserId",
                table: "Messeges",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
