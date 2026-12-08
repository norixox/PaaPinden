using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PåPinden.Migrations
{
    /// <inheritdoc />
    public partial class AddPostCaption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[dbo].[Posts]', N'U') IS NOT NULL
   AND COL_LENGTH(N'[dbo].[Posts]', N'Caption') IS NULL
BEGIN
    ALTER TABLE [dbo].[Posts]
        ADD [Caption] nvarchar(max) NOT NULL CONSTRAINT [DF_Posts_Caption] DEFAULT N'';
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[dbo].[Posts]', N'U') IS NOT NULL
   AND COL_LENGTH(N'[dbo].[Posts]', N'Caption') IS NOT NULL
BEGIN
    DECLARE @captionConstraint sysname;
    SELECT @captionConstraint = dc.name
    FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c ON c.default_object_id = dc.object_id
    WHERE dc.parent_object_id = OBJECT_ID(N'[dbo].[Posts]')
      AND c.name = N'Caption';

    IF @captionConstraint IS NOT NULL
    BEGIN
        DECLARE @dropConstraint nvarchar(max) =
            N'ALTER TABLE [dbo].[Posts] DROP CONSTRAINT ' + QUOTENAME(@captionConstraint);
        EXEC sp_executesql @dropConstraint;
    END;

    ALTER TABLE [dbo].[Posts] DROP COLUMN [Caption];
END");
        }
    }
}
