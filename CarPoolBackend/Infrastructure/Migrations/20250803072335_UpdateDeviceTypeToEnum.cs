using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeviceTypeToEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First, update existing string values to numeric equivalents
            migrationBuilder.Sql(@"
                UPDATE ""user"" 
                SET device_type = CASE 
                    WHEN LOWER(device_type) = 'android' THEN '1'
                    WHEN LOWER(device_type) = 'ios' THEN '2'
                    ELSE device_type
                END
                WHERE device_type IS NOT NULL;
            ");

            // Then alter the column type with explicit conversion
            migrationBuilder.Sql(@"
                ALTER TABLE ""user"" 
                ALTER COLUMN device_type TYPE smallint 
                USING CASE 
                    WHEN device_type IS NULL THEN NULL
                    ELSE device_type::smallint
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // First alter the column type back to varchar
            migrationBuilder.Sql(@"
                ALTER TABLE ""user"" 
                ALTER COLUMN device_type TYPE character varying(20);
            ");

            // Then convert numeric values back to string equivalents
            migrationBuilder.Sql(@"
                UPDATE ""user"" 
                SET device_type = CASE 
                    WHEN device_type = '1' THEN 'android'
                    WHEN device_type = '2' THEN 'ios'
                    ELSE device_type
                END
                WHERE device_type IS NOT NULL;
            ");
        }
    }
}
