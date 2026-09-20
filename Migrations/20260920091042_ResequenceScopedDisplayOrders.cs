using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class ResequenceScopedDisplayOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
WITH RankedGroups AS (
    SELECT ""Id"",
           ROW_NUMBER() OVER (ORDER BY ""DisplayOrder"", ""Id"") AS new_order
    FROM ""Features""
    WHERE ""IsSuperParent"" = TRUE AND ""IsDelete"" = FALSE
)
UPDATE ""Features"" f
SET ""DisplayOrder"" = rg.new_order
FROM RankedGroups rg
WHERE f.""Id"" = rg.""Id"";

WITH RankedChildren AS (
    SELECT ""Id"",
           ROW_NUMBER() OVER (
               PARTITION BY ""ParentFeatureId"" 
               ORDER BY ""DisplayOrder"", ""Id""
           ) AS new_order
    FROM ""Features""
    WHERE ""IsMenu"" = TRUE 
      AND ""ParentFeatureId"" IS NOT NULL 
      AND ""IsDelete"" = FALSE
)
UPDATE ""Features"" f
SET ""DisplayOrder"" = rc.new_order
FROM RankedChildren rc
WHERE f.""Id"" = rc.""Id"";

WITH RankedRoots AS (
    SELECT ""Id"",
           ROW_NUMBER() OVER (ORDER BY ""DisplayOrder"", ""Id"") AS new_order
    FROM ""Features""
    WHERE ""IsSuperParent"" = FALSE 
      AND ""ParentFeatureId"" IS NULL 
      AND ""IsMenu"" = TRUE
      AND ""IsDelete"" = FALSE
)
UPDATE ""Features"" f
SET ""DisplayOrder"" = rr.new_order
FROM RankedRoots rr
WHERE f.""Id"" = rr.""Id"";

UPDATE ""Features""
SET ""DisplayOrder"" = NULL
WHERE ""IsMenu"" = FALSE;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
