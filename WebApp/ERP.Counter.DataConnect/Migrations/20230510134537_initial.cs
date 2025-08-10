using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Counter.DataConnect.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Counter");

            migrationBuilder.CreateTable(
                name: "Counter_",
                schema: "Counter",
                columns: table => new
                {
                    MaCounter = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenCounter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KyHieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SoCuoi = table.Column<int>(type: "int", nullable: false),
                    ChieuDaiSo = table.Column<byte>(type: "tinyint", nullable: false),
                    DoiTuong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SuDung = table.Column<bool>(type: "bit", nullable: false),
                    Wait = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Counter_", x => x.MaCounter);
                });

            migrationBuilder.CreateTable(
                name: "Doituong",
                schema: "Counter",
                columns: table => new
                {
                    DoiTuong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenForm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Counter_DoiTuong_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doituong", x => x.Counter_DoiTuong_primary);
                    table.UniqueConstraint("AK_Doituong_DoiTuong_TenForm", x => new { x.DoiTuong, x.TenForm });
                });

            migrationBuilder.CreateTable(
                name: "Doituong_ImportExcel",
                schema: "Counter",
                columns: table => new
                {
                    DoiTuong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Counter_Doituong_ImportExcel_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenForm = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doituong_ImportExcel", x => x.Counter_Doituong_ImportExcel_primary);
                    table.UniqueConstraint("AK_Doituong_ImportExcel_DoiTuong_UserID_STT", x => new { x.DoiTuong, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "TableLog",
                schema: "Counter",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaCounter = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenCounter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KyHieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SoCuoi = table.Column<int>(type: "int", nullable: false),
                    ChieuDaiSo = table.Column<byte>(type: "tinyint", nullable: false),
                    SuDung = table.Column<bool>(type: "bit", nullable: false),
                    Wait = table.Column<bool>(type: "bit", nullable: false),
                    Counter_TableLog_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DoiTuong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableLog", x => x.Counter_TableLog_primary);
                    table.UniqueConstraint("AK_TableLog_DateLog_MaCounter_TenCounter_KyHieu_SoCuoi_ChieuDaiSo_SuDung_Wait", x => new { x.DateLog, x.MaCounter, x.TenCounter, x.KyHieu, x.SoCuoi, x.ChieuDaiSo, x.SuDung, x.Wait });
                });

            migrationBuilder.InsertData(
                schema: "Counter",
                table: "Counter_",
                columns: new[] { "MaCounter", "ChieuDaiSo", "CreatedBy", "CreatedDate", "DoiTuong", "KyHieu", "ModifiedBy", "ModifiedDate", "SoCuoi", "SuDung", "TenCounter", "Wait" },
                values: new object[] { "PT", (byte)3, (short)0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PT", "PT-", null, null, 0, true, "Bang gia hang hoa", false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Counter_",
                schema: "Counter");

            migrationBuilder.DropTable(
                name: "Doituong",
                schema: "Counter");

            migrationBuilder.DropTable(
                name: "Doituong_ImportExcel",
                schema: "Counter");

            migrationBuilder.DropTable(
                name: "TableLog",
                schema: "Counter");
        }
    }
}
