using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Heapify.Infrastructure.Common.Data.Migrations;

/// <inheritdoc />
public partial class _20261219130439_AddWorkItems : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "work_item",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                project_id = table.Column<Guid>(type: "uuid", nullable: false),
                number = table.Column<long>(type: "bigint", nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                description = table.Column<string>(type: "character varying(10000)", maxLength: 10000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_work_item", x => x.id);
                table.ForeignKey(
                    name: "fk_work_item_project_project_id",
                    column: x => x.project_id,
                    principalTable: "project",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_work_item_project_id_number",
            table: "work_item",
            columns: new[] { "project_id", "number" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "work_item");
    }
}
