using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UnifyxWeb.Migrations
{
    /// <inheritdoc />
    public partial class ModulePages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PageSlug",
                table: "ModuleItems",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ModulePages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NameBn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    HeadlineEn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    HeadlineBn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    IntroEn = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    IntroBn = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    FeaturesEn = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    FeaturesBn = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    AudienceEn = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                    AudienceBn = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                    FaqEn = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    FaqBn = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SeoTitleEn = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    SeoTitleBn = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    SeoDescriptionEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SeoDescriptionBn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Related = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModulePages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModulePages_Slug",
                table: "ModulePages",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModulePages");

            migrationBuilder.DropColumn(
                name: "PageSlug",
                table: "ModuleItems");
        }
    }
}
