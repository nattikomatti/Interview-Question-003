using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Interview_Question_003.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentStatus",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentStatus", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalDocument",
                columns: table => new
                {
                    DocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalDocument", x => x.DocumentId);
                    table.ForeignKey(
                        name: "FK_ApprovalDocument_DocumentStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "DocumentStatus",
                        principalColumn: "StatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "DocumentStatus",
                columns: new[] { "StatusId", "StatusCode", "StatusName" },
                values: new object[,]
                {
                    { 1, "PENDING", "รออนุมัติ" },
                    { 2, "APPROVED", "อนุมัติ" },
                    { 3, "REJECTED", "ไม่อนุมัติ" }
                });

            migrationBuilder.InsertData(
                table: "ApprovalDocument",
                columns: new[] { "DocumentId", "ApprovedBy", "ApprovedDate", "CreatedDate", "DocumentNo", "Reason", "StatusId", "Title" },
                values: new object[,]
                {
                    { 1, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0001", null, 1, "รายการที่ 1" },
                    { 2, "somchai.k", new DateTime(2026, 1, 16, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0002", "เอกสารครบถ้วน ตรวจสอบแล้ว", 2, "รายการที่ 2" },
                    { 3, "somchai.k", new DateTime(2026, 1, 16, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0003", "แนบเอกสารประกอบไม่ครบ", 3, "รายการที่ 3" },
                    { 4, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0004", null, 1, "รายการที่ 4" },
                    { 5, "wipada.s", new DateTime(2026, 1, 16, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0005", "อยู่ในงบประมาณที่อนุมัติไว้", 2, "รายการที่ 5" },
                    { 6, "wipada.s", new DateTime(2026, 1, 16, 14, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0006", "เกินวงเงินที่กำหนด", 3, "รายการที่ 6" },
                    { 7, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0007", null, 1, "รายการที่ 7" },
                    { 8, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0008", null, 1, "รายการที่ 8" },
                    { 9, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0009", null, 1, "รายการที่ 9" },
                    { 10, null, null, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "DOC-2026-0010", null, 1, "รายการที่ 10" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalDocument_DocumentNo",
                table: "ApprovalDocument",
                column: "DocumentNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalDocument_StatusId",
                table: "ApprovalDocument",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentStatus_StatusCode",
                table: "DocumentStatus",
                column: "StatusCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovalDocument");

            migrationBuilder.DropTable(
                name: "DocumentStatus");
        }
    }
}
