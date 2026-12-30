using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaseProject.DataAccess.QuartzMigrations
{
    // QuartzContext has no mapped model, so this is hand-written SQL: the columns
    // the Quartz.NET 3.22 MySQL schema (tables_mysql_innodb.sql) added on top of
    // the 3.13 schema created by InitDatabase.
    /// <inheritdoc />
    public partial class AlignQuartzSchemaWith3_22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 ALTER TABLE QRTZ_TRIGGERS
                                     ADD COLUMN MISFIRE_ORIG_FIRE_TIME BIGINT NULL,
                                     ADD COLUMN EXECUTION_GROUP VARCHAR(200) NULL,
                                     ADD COLUMN PREFERRED_NODE VARCHAR(200) NULL,
                                     ADD COLUMN PREFERRED_NODE_AUTO BOOLEAN NOT NULL DEFAULT FALSE;

                                 ALTER TABLE QRTZ_FIRED_TRIGGERS
                                     ADD COLUMN EXECUTION_GROUP VARCHAR(200) NULL;
                                 """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 ALTER TABLE QRTZ_FIRED_TRIGGERS
                                     DROP COLUMN EXECUTION_GROUP;

                                 ALTER TABLE QRTZ_TRIGGERS
                                     DROP COLUMN MISFIRE_ORIG_FIRE_TIME,
                                     DROP COLUMN EXECUTION_GROUP,
                                     DROP COLUMN PREFERRED_NODE,
                                     DROP COLUMN PREFERRED_NODE_AUTO;
                                 """);
        }
    }
}
