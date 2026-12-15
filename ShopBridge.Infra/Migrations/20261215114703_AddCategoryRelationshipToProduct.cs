using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopBridge.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryRelationshipToProduct : Migration
    {
        /// <inheritdoc />

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Add CategoryId as nullable temporarily.
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "Products",
                type: "uuid",
                nullable: true);

            // 2. Ensure an active root category named Uncategorized exists.
            // 3. Assign it to existing products.
            migrationBuilder.Sql(
                """
        DO $$
        DECLARE
            uncategorized_id uuid;
        BEGIN
            SELECT "Id"
            INTO uncategorized_id
            FROM "Categories"
            WHERE "ParentId" IS NULL
              AND "DDate" IS NULL
              AND LOWER("Name") = 'uncategorized'
            LIMIT 1;

            IF uncategorized_id IS NULL THEN
                uncategorized_id :=
                    'a1000000-0000-0000-0000-000000000001'::uuid;

                INSERT INTO "Categories"
                (
                    "Id",
                    "Name",
                    "ParentId",
                    "CDate",
                    "CreatedBy",
                    "UDate",
                    "UpdatedBy",
                    "DDate",
                    "DeletedBy"
                )
                VALUES
                (
                    uncategorized_id,
                    'Uncategorized',
                    NULL,
                    LOCALTIMESTAMP,
                    NULL,
                    NULL,
                    NULL,
                    NULL,
                    NULL
                );
            END IF;

            UPDATE "Products"
            SET "CategoryId" = uncategorized_id
            WHERE "CategoryId" IS NULL;
        END $$;
        """);

            // 4. Make CategoryId mandatory.
            migrationBuilder.AlterColumn<Guid>(
                name: "CategoryId",
                table: "Products",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 5. Create index.
            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            // 6. Create foreign key.
            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Products");
        }
    }
}
