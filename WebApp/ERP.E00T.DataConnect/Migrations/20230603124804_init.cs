using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ERP.E00T.DataConnect.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "E00T");

            migrationBuilder.CreateTable(
                name: "Account",
                schema: "E00T",
                columns: table => new
                {
                    AccCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    HavePartner = table.Column<bool>(type: "bit", nullable: true),
                    PartnerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsHeader = table.Column<bool>(type: "bit", nullable: true),
                    HeaderAcc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDebAcc = table.Column<bool>(type: "bit", nullable: true),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DBMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CRMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", rowVersion: true, nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", rowVersion: true, nullable: true),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account", x => x.AccCode);
                });

            migrationBuilder.CreateTable(
                name: "Account_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    AccCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Account_Import_Excel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AccType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    HavePartner = table.Column<bool>(type: "bit", nullable: true),
                    PartnerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsHeader = table.Column<bool>(type: "bit", nullable: true),
                    HeaderAcc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDebAcc = table.Column<bool>(type: "bit", nullable: true),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DBMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CRMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExDif = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account_ImportExcel", x => x.Account_Import_Excel_primary);
                    table.UniqueConstraint("AK_Account_ImportExcel_AccCode_SiteID_UserID_STT", x => new { x.AccCode, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Area",
                schema: "E00T",
                columns: table => new
                {
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area", x => x.AreaCode);
                });

            migrationBuilder.CreateTable(
                name: "Area_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Area_ImportExcel_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area_ImportExcel", x => x.Area_ImportExcel_primary);
                    table.UniqueConstraint("AK_Area_ImportExcel_AreaCode_UserID_STT_SiteID", x => new { x.AreaCode, x.UserID, x.STT, x.SiteID });
                });

            migrationBuilder.CreateTable(
                name: "Area_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Area_TableLog_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area_TableLog", x => x.Area_TableLog_primary);
                    table.UniqueConstraint("AK_Area_TableLog_DateLog_AreaCode", x => new { x.DateLog, x.AreaCode });
                });

            migrationBuilder.CreateTable(
                name: "Bank",
                schema: "E00T",
                columns: table => new
                {
                    BankID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AccCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Side = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OP_Rate = table.Column<double>(type: "float", nullable: true),
                    OP_Balance = table.Column<double>(type: "float", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bank", x => x.BankID);
                });

            migrationBuilder.CreateTable(
                name: "Bank_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    BankID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Bank_ImportExcel_primary = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BankNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Branch = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AccCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Side = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OP_Rate = table.Column<double>(type: "float", nullable: true),
                    OP_Balance = table.Column<double>(type: "float", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bank_ImportExcel", x => x.Bank_ImportExcel_primary);
                    table.UniqueConstraint("AK_Bank_ImportExcel_BankID_SiteID_UserID_STT", x => new { x.BankID, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "BRANCH",
                schema: "E00T",
                columns: table => new
                {
                    ID1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BranchNameE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BRANCH", x => x.ID1);
                });

            migrationBuilder.CreateTable(
                name: "BRANCH_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    ID1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    BRANCH_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BranchNameE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BRANCH_ImportExcel", x => x.BRANCH_ImportExcel_primary);
                    table.UniqueConstraint("AK_BRANCH_ImportExcel_ID1_SiteID_UserID_STT", x => new { x.ID1, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Cat",
                schema: "E00T",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cat_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TK1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TK2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TK3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat", x => x.Cat_primary);
                    table.UniqueConstraint("AK_Cat_Code_Type", x => new { x.Code, x.Type });
                });

            migrationBuilder.CreateTable(
                name: "Cat_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Cat_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TK1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_ImportExcel", x => x.Cat_ImportExcel_primary);
                    table.UniqueConstraint("AK_Cat_ImportExcel_Code_Type_SiteID_UserID_STT", x => new { x.Code, x.Type, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Cat_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cat_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TK1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_TableLog", x => x.Cat_TableLog_primary);
                    table.UniqueConstraint("AK_Cat_TableLog_DateLog_Code_Name_Type", x => new { x.DateLog, x.Code, x.Name, x.Type });
                });

            migrationBuilder.CreateTable(
                name: "ChangeCode",
                schema: "E00T",
                columns: table => new
                {
                    TableCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ColCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Group = table.Column<int>(type: "int", nullable: false),
                    ChangeCode_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ColName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsRoot = table.Column<bool>(type: "bit", nullable: true),
                    Info = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeCode", x => x.ChangeCode_primary);
                    table.UniqueConstraint("AK_ChangeCode_TableCode_ColCode_Group", x => new { x.TableCode, x.ColCode, x.Group });
                });

            migrationBuilder.CreateTable(
                name: "District_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    DistrictCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    District_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DistrictNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DistrictNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_District_ImportExcel", x => x.District_ImportExcel_primary);
                    table.UniqueConstraint("AK_District_ImportExcel_DistrictCode_UserID_STT_SiteID", x => new { x.DistrictCode, x.UserID, x.STT, x.SiteID });
                });

            migrationBuilder.CreateTable(
                name: "District_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DistrictCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    District_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DistrictNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DistrictNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_District_TableLog", x => x.District_TableLog_primary);
                    table.UniqueConstraint("AK_District_TableLog_DateLog_DistrictCode", x => new { x.DateLog, x.DistrictCode });
                });

            migrationBuilder.CreateTable(
                name: "EVFieldName",
                schema: "E00T",
                columns: table => new
                {
                    Tablename = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DienGiai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EVFieldName_primary = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVFieldName", x => new { x.Tablename, x.FieldName });
                });

            migrationBuilder.CreateTable(
                name: "EVTableName",
                schema: "E00T",
                columns: table => new
                {
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DienGiai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVTableName", x => x.TableName);
                });

            migrationBuilder.CreateTable(
                name: "Form",
                schema: "E00T",
                columns: table => new
                {
                    FormID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FormName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Form", x => x.FormID);
                });

            migrationBuilder.CreateTable(
                name: "GioiThieu",
                schema: "E00T",
                columns: table => new
                {
                    ID1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TaxCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Introduce = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    isUnique = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GioiThieu", x => x.ID1);
                });

            migrationBuilder.CreateTable(
                name: "GioiThieu_CT",
                schema: "E00T",
                columns: table => new
                {
                    ID1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProdName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Function = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Technology = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<double>(type: "float", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GioiThieu_CT", x => x.ID1);
                });

            migrationBuilder.CreateTable(
                name: "Help",
                schema: "E00T",
                columns: table => new
                {
                    FormName = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HuongDan = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    KinhNghiem = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Help", x => x.FormName);
                });

            migrationBuilder.CreateTable(
                name: "KhuyenMai_Info",
                schema: "E00T",
                columns: table => new
                {
                    ID11 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Finish = table.Column<bool>(type: "bit", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ID1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhuyenMai_Info", x => x.ID11);
                });

            migrationBuilder.CreateTable(
                name: "KhuyenMai_Info_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KhuyenMai_Info_TableLog = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Finish = table.Column<bool>(type: "bit", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhuyenMai_Info_TableLog", x => x.KhuyenMai_Info_TableLog);
                    table.UniqueConstraint("AK_KhuyenMai_Info_TableLog_DateLog_ID1", x => new { x.DateLog, x.ID1 });
                });

            migrationBuilder.CreateTable(
                name: "KhuyenMai_Item_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID = table.Column<long>(type: "bigint", nullable: false),
                    ID1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Item = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: true),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Qty = table.Column<double>(type: "float", nullable: true),
                    IsPromotion = table.Column<bool>(type: "bit", nullable: true),
                    FromValue = table.Column<double>(type: "float", nullable: true),
                    ToValue = table.Column<double>(type: "float", nullable: true),
                    IsPercentDis = table.Column<bool>(type: "bit", nullable: true),
                    PercentDis = table.Column<int>(type: "int", nullable: true),
                    IsAmount = table.Column<bool>(type: "bit", nullable: true),
                    Amount = table.Column<double>(type: "float", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    KhuyenMai_Item_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhuyenMai_Item_TableLog", x => x.ID1);
                    table.UniqueConstraint("AK_KhuyenMai_Item_TableLog_DateLog_ID1", x => new { x.DateLog, x.ID1 });
                });

            migrationBuilder.CreateTable(
                name: "Log_DoiTuong",
                schema: "E00T",
                columns: table => new
                {
                    MaDTLog = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenDTLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Log_DoiTuong", x => x.MaDTLog);
                });

            migrationBuilder.CreateTable(
                name: "Log_DoiTuongCT",
                schema: "E00T",
                columns: table => new
                {
                    MaDTLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Log_DoiTuongCT_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DienGiai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GhiLog = table.Column<bool>(type: "bit", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    iIndex = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Log_DoiTuongCT", x => x.Log_DoiTuongCT_primary);
                    table.UniqueConstraint("AK_Log_DoiTuongCT_MaDTLog_TableName", x => new { x.MaDTLog, x.TableName });
                });

            migrationBuilder.CreateTable(
                name: "Log_DoiTuongCT_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaDTLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Log_DoiTuongCT_TableLog_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DienGiai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GhiLog = table.Column<bool>(type: "bit", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    iIndex = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Log_DoiTuongCT_TableLog", x => x.Log_DoiTuongCT_TableLog_primary);
                    table.UniqueConstraint("AK_Log_DoiTuongCT_TableLog_DateLog_MaDTLog_TableName", x => new { x.DateLog, x.MaDTLog, x.TableName });
                });

            migrationBuilder.CreateTable(
                name: "OpeningAccount",
                schema: "E00T",
                columns: table => new
                {
                    AccCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    OpeningAccount = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AccType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CRBalanceYear = table.Column<double>(type: "float", nullable: true),
                    DBBalanceYear = table.Column<double>(type: "float", nullable: true),
                    CRBalanceOP = table.Column<double>(type: "float", nullable: true),
                    DBBalanceOP = table.Column<double>(type: "float", nullable: true),
                    Month = table.Column<int>(type: "int", nullable: true),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rate = table.Column<double>(type: "float", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpeningAccount", x => x.OpeningAccount);
                    table.UniqueConstraint("AK_OpeningAccount_AccCode_Year", x => new { x.AccCode, x.Year });
                });

            migrationBuilder.CreateTable(
                name: "Partner",
                schema: "E00T",
                columns: table => new
                {
                    PartnerCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PartnerCode2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, computedColumnSql: "[PartnerCode1]"),
                    PartnerName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PartnerNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[PartnerName]"),
                    PartnerNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[PartnerName]"),
                    RepresenPerson = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ContactInfo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PartnerCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Brithday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateWorks = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Company = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AccDebt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Nation = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Tel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaxCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankAccNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ClassID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PartnerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DayLimit = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    AmountLimit = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    ItemLimit = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    AmountOverdue = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    ItemOverdue = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    Applied = table.Column<int>(type: "int", nullable: false, defaultValue: -1),
                    Sup_AccDebt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalesDiscount = table.Column<double>(type: "float", nullable: false, defaultValue: 0.0),
                    PartnerKind = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PartnerCode1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partner", x => x.PartnerCode);
                });

            migrationBuilder.CreateTable(
                name: "Partner_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartnerCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PartnerName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PartnerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Partner_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PartnerCode2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PartnerNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PartnerNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RepresenPerson = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ContactInfo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PartnerCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Brithday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateWorks = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccDebt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nation = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Tel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Fax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TaxCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BankAccNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ClassID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DayLimit = table.Column<double>(type: "float", nullable: true),
                    AmountLimit = table.Column<double>(type: "float", nullable: true),
                    ItemLimit = table.Column<double>(type: "float", nullable: true),
                    AmountOverdue = table.Column<double>(type: "float", nullable: true),
                    ItemOverdue = table.Column<double>(type: "float", nullable: true),
                    Applied = table.Column<int>(type: "int", nullable: true),
                    Sup_AccDebt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SalesDiscount = table.Column<double>(type: "float", nullable: true),
                    PartnerKind = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partner_TableLog", x => x.Partner_TableLog_primary);
                    table.UniqueConstraint("AK_Partner_TableLog_DateLog_PartnerCode_PartnerName_PartnerType", x => new { x.DateLog, x.PartnerCode, x.PartnerName, x.PartnerType });
                });

            migrationBuilder.CreateTable(
                name: "PriceTable_Info",
                schema: "E00T",
                columns: table => new
                {
                    PriceID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PriceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameE = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameO = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProdCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Default = table.Column<bool>(type: "bit", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    PriceDefault = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    VAT = table.Column<bool>(type: "bit", nullable: true),
                    ApplyCustKind = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTable_Info", x => x.PriceID);
                });

            migrationBuilder.CreateTable(
                name: "PriceTable_Info_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceTable_Info_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameE = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameO = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProdCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Default = table.Column<bool>(type: "bit", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    PriceDefault = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    VAT = table.Column<bool>(type: "bit", nullable: true),
                    ApplyCustKind = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTable_Info_TableLog", x => x.PriceTable_Info_TableLog_primary);
                    table.UniqueConstraint("AK_PriceTable_Info_TableLog_DateLog_PriceID", x => new { x.DateLog, x.PriceID });
                });

            migrationBuilder.CreateTable(
                name: "PriceTable_Item",
                schema: "E00T",
                columns: table => new
                {
                    PriceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceTable_Item_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VAT = table.Column<int>(type: "int", nullable: true),
                    Price1 = table.Column<double>(type: "float", nullable: true),
                    Price2 = table.Column<double>(type: "float", nullable: true),
                    Price3 = table.Column<double>(type: "float", nullable: true),
                    Discount = table.Column<double>(type: "float", nullable: true),
                    DisPayment = table.Column<double>(type: "float", nullable: true),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTable_Item", x => x.PriceTable_Item_primary);
                });

            migrationBuilder.CreateTable(
                name: "PriceTable_Item_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceTable_Item_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VAT = table.Column<int>(type: "int", nullable: true),
                    Price1 = table.Column<double>(type: "float", nullable: true),
                    Price2 = table.Column<double>(type: "float", nullable: true),
                    Price3 = table.Column<double>(type: "float", nullable: true),
                    Discount = table.Column<double>(type: "float", nullable: true),
                    DisPayment = table.Column<double>(type: "float", nullable: true),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTable_Item_TableLog", x => x.PriceTable_Item_TableLog_primary);
                    table.UniqueConstraint("AK_PriceTable_Item_TableLog_DateLog_PriceID_ProdID_UnitID_CurrencyID", x => new { x.DateLog, x.PriceID, x.ProdID, x.UnitID, x.CurrencyID });
                });

            migrationBuilder.CreateTable(
                name: "PriceTablePO_INFO",
                schema: "E00T",
                columns: table => new
                {
                    PriceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameE = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PriceNameO = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Default = table.Column<bool>(type: "bit", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    PriceDefault = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTablePO_INFO", x => x.PriceID);
                });

            migrationBuilder.CreateTable(
                name: "PriceTablePO_ITEM",
                schema: "E00T",
                columns: table => new
                {
                    PriceID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PriceTablePO_ITEM_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Price1 = table.Column<double>(type: "float", nullable: true),
                    Price2 = table.Column<double>(type: "float", nullable: true),
                    Price3 = table.Column<double>(type: "float", nullable: true),
                    UnitID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AllowEdit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTablePO_ITEM", x => x.PriceTablePO_ITEM_primary);
                    table.UniqueConstraint("AK_PriceTablePO_ITEM_PriceID_ProdID", x => new { x.PriceID, x.ProdID });
                });

            migrationBuilder.CreateTable(
                name: "Product",
                schema: "E00T",
                columns: table => new
                {
                    ProdID = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newid()"),
                    ProdName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[ProdName]"),
                    ProdNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[ProdName]"),
                    Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Improve = table.Column<bool>(type: "bit", nullable: true),
                    Brand = table.Column<bool>(type: "bit", nullable: true),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Weight = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Dimension = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Packing = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProdCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "ID000"),
                    ProdClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "HH"),
                    SupplierID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "ID000"),
                    Reorder_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Unit_Base_Price = table.Column<double>(type: "float", nullable: true),
                    GL_Ledger_Asset = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GL_COGS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GL_GROSS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    COGS_Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsUse = table.Column<int>(type: "int", nullable: true),
                    CAL_COGS = table.Column<double>(type: "float", nullable: true),
                    CAL_Cost_Price = table.Column<double>(type: "float", nullable: true),
                    StockReport = table.Column<int>(type: "int", nullable: true),
                    ProdID2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UnitIDInfo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    DateExpiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProdID);
                });

            migrationBuilder.CreateTable(
                name: "Product_BarCode_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Product_BarCode_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NV1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    F1 = table.Column<double>(type: "float", nullable: true),
                    F2 = table.Column<double>(type: "float", nullable: true),
                    F3 = table.Column<double>(type: "float", nullable: true),
                    D1 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    D2 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product_BarCode_ImportExcel", x => x.Product_BarCode_ImportExcel_primary);
                    table.UniqueConstraint("AK_Product_BarCode_ImportExcel_SiteID_ProdID_BarCode_UserID_STT", x => new { x.SiteID, x.ProdID, x.BarCode, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Product_Barcode_Unit_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BarCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Product_Barcode_Unit_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProdName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Size = table.Column<double>(type: "float", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Dimension = table.Column<double>(type: "float", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Packing = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdClass = table.Column<decimal>(type: "decimal(20,0)", precision: 20, scale: 0, nullable: true),
                    SupplierID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reorder_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Unit_Base_Price = table.Column<double>(type: "float", nullable: true),
                    GL_Ledger_Asset = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_COGS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_GROSS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COGS_Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsUse = table.Column<bool>(type: "bit", nullable: true),
                    ProdID2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TaxRate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StockReport = table.Column<bool>(type: "bit", nullable: true),
                    RefID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LuxuryTax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImportTax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NV5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    F1 = table.Column<double>(type: "float", nullable: true),
                    F2 = table.Column<double>(type: "float", nullable: true),
                    F3 = table.Column<double>(type: "float", nullable: true),
                    D1 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    D2 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnitName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Ratio = table.Column<int>(type: "int", nullable: true),
                    UnitNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UnitNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ReportUnit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product_Barcode_Unit_ImportExcel", x => x.Product_Barcode_Unit_ImportExcel_primary);
                    table.UniqueConstraint("AK_Product_Barcode_Unit_ImportExcel_ProdID_SiteID_UnitID_BarCode_UserID_STT", x => new { x.ProdID, x.SiteID, x.UnitID, x.BarCode, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Product_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProdID2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProdName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Sign = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Improve = table.Column<bool>(type: "bit", nullable: true),
                    Brand = table.Column<bool>(type: "bit", nullable: true),
                    ProdClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Size = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Dimension = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Packing = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProdCat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SupplierID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Reorder_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Unit_Base_Price = table.Column<double>(type: "float", nullable: true),
                    GL_Ledger_Asset = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_COGS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_GROSS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COGS_Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsUse = table.Column<bool>(type: "bit", nullable: true),
                    CAL_COGS = table.Column<double>(type: "float", nullable: true),
                    CAL_Cost_Price = table.Column<double>(type: "float", nullable: true),
                    StockReport = table.Column<int>(type: "int", nullable: true),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    UnitName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UnitNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UnitNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Ratio = table.Column<int>(type: "int", nullable: true),
                    ReportUnit = table.Column<bool>(type: "bit", nullable: true),
                    Product_ImportExcel_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product_ImportExcel", x => new { x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Product_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Product_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Sign = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Improve = table.Column<bool>(type: "bit", nullable: true),
                    Brand = table.Column<bool>(type: "bit", nullable: true),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Dimension = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Packing = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProdCat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProdClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reorder_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Unit_Base_Price = table.Column<double>(type: "float", nullable: true),
                    GL_Ledger_Asset = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_COGS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GL_GROSS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COGS_Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsUse = table.Column<int>(type: "int", nullable: true),
                    CAL_COGS = table.Column<double>(type: "float", nullable: true),
                    CAL_Cost_Price = table.Column<double>(type: "float", nullable: true),
                    StockReport = table.Column<int>(type: "int", nullable: true),
                    ProdID2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitIDInfo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateExpiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product_TableLog", x => x.Product_TableLog_primary);
                    table.UniqueConstraint("AK_Product_TableLog_DateLog_ProdID_ProdName", x => new { x.DateLog, x.ProdID, x.ProdName });
                });

            migrationBuilder.CreateTable(
                name: "ProductUnit_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProdID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Ratio = table.Column<int>(type: "int", nullable: true),
                    UnitNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UnitNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ReportUnit = table.Column<bool>(type: "bit", nullable: true),
                    ProductUnit_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit_TableLog", x => new { x.DateLog, x.ProdID, x.UnitID });
                });

            migrationBuilder.CreateTable(
                name: "Province_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    Province_ImportExcel_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province_ImportExcel", x => x.Province_ImportExcel_primary);
                    table.UniqueConstraint("AK_Province_ImportExcel_ProvinceCode_SiteID_UserID_STT", x => new { x.ProvinceCode, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "Province_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Province_TableLog_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province_TableLog", x => x.Province_TableLog_primary);
                    table.UniqueConstraint("AK_Province_TableLog_DateLog_ProvinceCode", x => new { x.DateLog, x.ProvinceCode });
                });

            migrationBuilder.CreateTable(
                name: "RATE",
                schema: "E00T",
                columns: table => new
                {
                    CurrencyID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rate = table.Column<double>(type: "float", nullable: false),
                    RATE_primary = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RATE", x => new { x.CurrencyID, x.DateCreate });
                });

            migrationBuilder.CreateTable(
                name: "Relation_Info",
                schema: "E00T",
                columns: table => new
                {
                    ReportCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaperSize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsPortrait = table.Column<int>(type: "int", nullable: false),
                    Relation_Info_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReportName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ImagesCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relation_Info", x => x.Relation_Info_primary);
                    table.UniqueConstraint("AK_Relation_Info_ReportCode_PaperSize_IsPortrait", x => new { x.ReportCode, x.PaperSize, x.IsPortrait });
                });

            migrationBuilder.CreateTable(
                name: "Relation_Item",
                schema: "E00T",
                columns: table => new
                {
                    LeftRelation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RightRelation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Relation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Relation_Item_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relation_Item", x => x.Relation_Item_primary);
                    table.UniqueConstraint("AK_Relation_Item_LeftRelation_RightRelation_Relation", x => new { x.LeftRelation, x.RightRelation, x.Relation });
                });

            migrationBuilder.CreateTable(
                name: "Reports_Info",
                schema: "E00T",
                columns: table => new
                {
                    ReportCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaperSize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsPortrait = table.Column<int>(type: "int", nullable: false),
                    Reports_Info_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ImagesCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports_Info", x => x.Reports_Info_primary);
                    table.UniqueConstraint("AK_Reports_Info_ReportCode_PaperSize_IsPortrait", x => new { x.ReportCode, x.PaperSize, x.IsPortrait });
                });

            migrationBuilder.CreateTable(
                name: "Reports_Item",
                schema: "E00T",
                columns: table => new
                {
                    ImagesCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImagesName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports_Item", x => x.ImagesCode);
                });

            migrationBuilder.CreateTable(
                name: "Search_DoiTuong",
                schema: "E00T",
                columns: table => new
                {
                    MaDTTK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenDTTK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_DoiTuong", x => x.MaDTTK);
                });

            migrationBuilder.CreateTable(
                name: "Search_KieuDL",
                schema: "E00T",
                columns: table => new
                {
                    xtype = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_KieuDL", x => x.xtype);
                });

            migrationBuilder.CreateTable(
                name: "Search_KieuDL_DLloc",
                schema: "E00T",
                columns: table => new
                {
                    xtype = table.Column<int>(type: "int", nullable: false),
                    dkloc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Search_KieuDL_DLloc_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_KieuDL_DLloc", x => x.Search_KieuDL_DLloc_primary);
                    table.UniqueConstraint("AK_Search_KieuDL_DLloc_xtype_dkloc", x => new { x.xtype, x.dkloc });
                });

            migrationBuilder.CreateTable(
                name: "Search_KieuDL_DLloc_Ten",
                schema: "E00T",
                columns: table => new
                {
                    DKLoc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenDKLoc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuyDoi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_KieuDL_DLloc_Ten", x => x.DKLoc);
                });

            migrationBuilder.CreateTable(
                name: "Search_ToanTuKet",
                schema: "E00T",
                columns: table => new
                {
                    TTKet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DienGiai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_ToanTuKet", x => x.TTKet);
                });

            migrationBuilder.CreateTable(
                name: "Search_ToHopDieuKien",
                schema: "E00T",
                columns: table => new
                {
                    STT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MoNgoac = table.Column<bool>(type: "bit", nullable: true),
                    MaTruong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DKLoc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Val = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DongNgoac = table.Column<bool>(type: "bit", nullable: true),
                    TTKet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Search_ToHopDieuKien", x => x.STT);
                });

            migrationBuilder.CreateTable(
                name: "Setup_Help",
                schema: "E00T",
                columns: table => new
                {
                    FormName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FileVideo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FileHuongDan = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Setup_Help", x => x.FormName);
                });

            migrationBuilder.CreateTable(
                name: "Transaction_Info",
                schema: "E00T",
                columns: table => new
                {
                    MaGD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenGD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KhachHang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LoaiGD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NguoiLienHe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayGD = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianTH = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NguoiTH = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction_Info", x => x.MaGD);
                });

            migrationBuilder.CreateTable(
                name: "VIPCARD",
                schema: "E00T",
                columns: table => new
                {
                    CardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CardName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CardType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Discount = table.Column<double>(type: "float", nullable: true),
                    CustName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DSCongDon = table.Column<double>(type: "float", nullable: true),
                    Ratio = table.Column<double>(type: "float", nullable: true),
                    DiemTichLuy = table.Column<double>(type: "float", nullable: true),
                    DiemTang = table.Column<double>(type: "float", nullable: true),
                    DiemDaSuDung = table.Column<double>(type: "float", nullable: true),
                    DiemConLai = table.Column<double>(type: "float", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPCARD", x => x.CardID);
                });

            migrationBuilder.CreateTable(
                name: "VIPCARD_ImportExcel",
                schema: "E00T",
                columns: table => new
                {
                    CardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiteID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STT = table.Column<long>(type: "bigint", nullable: false),
                    VIPCARD_ImportExcel_primary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CardName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CardType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ratio = table.Column<double>(type: "float", nullable: true),
                    Discount = table.Column<double>(type: "float", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    CustName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DSCongDon = table.Column<double>(type: "float", nullable: true),
                    DiemTichLuy = table.Column<double>(type: "float", nullable: true),
                    DiemTang = table.Column<double>(type: "float", nullable: true),
                    DiemDaSuDung = table.Column<double>(type: "float", nullable: true),
                    DiemConLai = table.Column<double>(type: "float", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPCARD_ImportExcel", x => x.VIPCARD_ImportExcel_primary);
                    table.UniqueConstraint("AK_VIPCARD_ImportExcel_CardID_SiteID_UserID_STT", x => new { x.CardID, x.SiteID, x.UserID, x.STT });
                });

            migrationBuilder.CreateTable(
                name: "VIPCARD_SuDungDiem",
                schema: "E00T",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiemSuDung = table.Column<double>(type: "float", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPCARD_SuDungDiem", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VIPCARD_SuDungDiem_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VIPCARD_SuDungDiem_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiemSuDung = table.Column<double>(type: "float", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPCARD_SuDungDiem_TableLog", x => x.VIPCARD_SuDungDiem_TableLog_primary);
                    table.UniqueConstraint("AK_VIPCARD_SuDungDiem_TableLog_DateLog", x => x.DateLog);
                });

            migrationBuilder.CreateTable(
                name: "VIPCARD_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VIPCARD_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CardName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CardType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Discount = table.Column<double>(type: "float", nullable: true),
                    CustName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoUse = table.Column<bool>(type: "bit", nullable: true),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DSCongDon = table.Column<double>(type: "float", nullable: true),
                    Ratio = table.Column<double>(type: "float", nullable: true),
                    DiemTichLuy = table.Column<double>(type: "float", nullable: true),
                    DiemTang = table.Column<double>(type: "float", nullable: true),
                    DiemDaSuDung = table.Column<double>(type: "float", nullable: true),
                    DiemConLai = table.Column<double>(type: "float", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPCARD_TableLog", x => x.VIPCARD_TableLog_primary);
                    table.UniqueConstraint("AK_VIPCARD_TableLog_DateLog_CardID", x => new { x.DateLog, x.CardID });
                });

            migrationBuilder.CreateTable(
                name: "Voucher_Info",
                schema: "E00T",
                columns: table => new
                {
                    Voucher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VoucherName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RO = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Voucher_Info", x => x.Voucher);
                });

            migrationBuilder.CreateTable(
                name: "Voucher_Item_TableLog",
                schema: "E00T",
                columns: table => new
                {
                    DateLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Voucher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Voucher_Item_TableLog_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HostLog = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    RO = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Voucher_Item_TableLog", x => x.Voucher_Item_TableLog_primary);
                    table.UniqueConstraint("AK_Voucher_Item_TableLog_DateLog_Voucher_Key", x => new { x.DateLog, x.Voucher, x.Key });
                });

            migrationBuilder.CreateTable(
                name: "Province",
                schema: "E00T",
                columns: table => new
                {
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    AreaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province", x => x.ProvinceCode);
                    table.ForeignKey(
                        name: "FK_Province_Area_AreaCode",
                        column: x => x.AreaCode,
                        principalSchema: "E00T",
                        principalTable: "Area",
                        principalColumn: "AreaCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductUnit",
                schema: "E00T",
                columns: table => new
                {
                    ProdId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Ratio = table.Column<int>(type: "int", nullable: true),
                    UnitNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[UnitName]"),
                    UnitNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false, computedColumnSql: "[UnitName]"),
                    ReportUnit = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit", x => new { x.ProdId, x.UnitID });
                    table.ForeignKey(
                        name: "FK_ProductUnit_Product_ProdId",
                        column: x => x.ProdId,
                        principalSchema: "E00T",
                        principalTable: "Product",
                        principalColumn: "ProdID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Voucher_Item",
                schema: "E00T",
                columns: table => new
                {
                    Voucher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Voucher_Item_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    RO = table.Column<int>(type: "int", nullable: true),
                    E00T_Voucher_InfoId = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Voucher_Item", x => x.Voucher_Item_primary);
                    table.UniqueConstraint("AK_Voucher_Item_Voucher_Key", x => new { x.Voucher, x.Key });
                    table.ForeignKey(
                        name: "FK_Voucher_Item_Voucher_Info_E00T_Voucher_InfoId",
                        column: x => x.E00T_Voucher_InfoId,
                        principalSchema: "E00T",
                        principalTable: "Voucher_Info",
                        principalColumn: "Voucher",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "VoucherType",
                schema: "E00T",
                columns: table => new
                {
                    Voucher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TypeID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VoucherType_primary = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TypeNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TypeNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Debt = table.Column<bool>(type: "bit", nullable: true),
                    XNK = table.Column<bool>(type: "bit", nullable: true),
                    TKName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TK1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK6 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TK7 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RO = table.Column<int>(type: "int", nullable: true),
                    E00T_Voucher_InfoId = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherType", x => x.VoucherType_primary);
                    table.UniqueConstraint("AK_VoucherType_Voucher_TypeID", x => new { x.Voucher, x.TypeID });
                    table.ForeignKey(
                        name: "FK_VoucherType_Voucher_Info_E00T_Voucher_InfoId",
                        column: x => x.E00T_Voucher_InfoId,
                        principalSchema: "E00T",
                        principalTable: "Voucher_Info",
                        principalColumn: "Voucher",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "District",
                schema: "E00T",
                columns: table => new
                {
                    DistrictCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DistrictName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DistrictNameE = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DistrictNameO = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProvinceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_District", x => x.DistrictCode);
                    table.ForeignKey(
                        name: "FK_District_Province_ProvinceCode",
                        column: x => x.ProvinceCode,
                        principalSchema: "E00T",
                        principalTable: "Province",
                        principalColumn: "ProvinceCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "E00T",
                table: "Area",
                columns: new[] { "AreaCode", "AreaName", "AreaNameE", "AreaNameO", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { "1", "Mien Nam", "South", "South", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 384, DateTimeKind.Utc).AddTicks(5671), null, null });

            migrationBuilder.InsertData(
                schema: "E00T",
                table: "Cat",
                columns: new[] { "Cat_primary", "Code", "ModifiedBy", "ModifiedDate", "Name", "Note", "TK1", "TK2", "TK3", "Type" },
                values: new object[,]
                {
                    { new Guid("0cf0ec7b-7dad-4749-bab3-40a9072ca55a"), "F01", null, null, "Vụ Việc", null, null, null, null, "Affair" },
                    { new Guid("10d72878-0794-48c3-a7fe-a6ddc05a4faa"), "ID000", null, null, "Nhóm đối tượng mặc định", null, null, null, null, "Part" },
                    { new Guid("1710e3e8-b2ec-4f17-b570-2f62224d058b"), "ID000", null, null, "Nhóm hàng hóa mặc định", null, null, null, null, "Prod" }
                });

            migrationBuilder.InsertData(
                schema: "E00T",
                table: "Partner",
                columns: new[] { "PartnerCode", "AccDebt", "Address", "BankAccNo", "BankName", "Brithday", "ClassID", "Company", "ContactInfo", "DateWorks", "DepartID", "District", "Email", "Fax", "PartnerCode1", "ModifiedBy", "ModifiedDate", "Nation", "PartnerCat", "PartnerKind", "PartnerName", "PartnerType", "PostTitle", "RepresenPerson", "Sup_AccDebt", "TaxCode", "Tel" },
                values: new object[,]
                {
                    { "ID000", null, "115/100 Lê Văn Sỹ, Phường 13, Phú Nhuận, TP.HCM", null, null, null, null, null, null, null, "ID000", null, null, null, new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Việt Nam", "ID000", null, "Cty iNet Solutions", "KH|NCC|NV|", null, null, null, null, "08. 3991 9148 - 3991 9150" },
                    { "KVL", null, "Khách hàng vãng lai", null, null, null, null, null, null, null, "KVL", null, null, null, new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Việt Nam", "ID000", null, "Khách hàng vãng lai", "KH|NCC|NV|", null, null, null, null, null }
                });

            migrationBuilder.InsertData(
                schema: "E00T",
                table: "Province",
                columns: new[] { "ProvinceCode", "AreaCode", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "ProvinceName", "ProvinceNameE", "ProvinceNameO" },
                values: new object[,]
                {
                    { "provinceid1", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2490), null, null, "Ho Chi Minh", "Ho Chi Minh", "Ho Chi Minh" },
                    { "provinceid10", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2505), null, null, "Quang Binh", "Quang Binh", "Quang Binh" },
                    { "provinceid2", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2499), null, null, "Ha Noi", "Ha Noi", "Ha Noi" },
                    { "provinceid3", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2504), null, null, "Nha Trang", "Nha Trang", "Nha Trang" },
                    { "provinceid4", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2500), null, null, "Hai Phong", "Hai Phong", "Hai Phong" },
                    { "provinceid5", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2501), null, null, "Long An", "Long An", "Long An" },
                    { "provinceid6", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2501), null, null, "Buon Me Thuot", "Buon Me Thuot", "Buon Me Thuot" },
                    { "provinceid7", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2502), null, null, "Quang Ninh", "Quang Ninh", "Quang Ninh" },
                    { "provinceid8", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2503), null, null, "Quang Nam", "Quang Nam", "Quang Nam" },
                    { "provinceid9", "1", (short)1, new DateTime(2023, 6, 3, 12, 48, 4, 444, DateTimeKind.Utc).AddTicks(2504), null, null, "Hue", "Hue", "Hue" }
                });

            migrationBuilder.InsertData(
                schema: "E00T",
                table: "District",
                columns: new[] { "DistrictCode", "CreatedBy", "CreatedDate", "DistrictName", "DistrictNameE", "DistrictNameO", "ModifiedBy", "ModifiedDate", "ProvinceCode" },
                values: new object[,]
                {
                    { new Guid("08ac07bb-c35f-4350-8449-dadc2c39e021"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3335), "12", "12", "12", null, null, "provinceid4" },
                    { new Guid("2b58ad7c-64f3-4840-abe8-f08918acd68d"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3336), "Binh Thanh", "Binh Thanh", "Binh Thanh", null, null, "provinceid5" },
                    { new Guid("39712e2a-3bd6-4aca-8757-014d8112e9f8"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3338), "Tan Binh", "Tan Binh", "Tan Binh", null, null, "provinceid7" },
                    { new Guid("3aa39aa6-4741-423c-a51b-b8f94a778729"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3314), "4", "4", "4", null, null, "provinceid4" },
                    { new Guid("3d74627b-3e38-4449-a5d4-ebef24ccfb31"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3313), "3", "3", "3", null, null, "provinceid3" },
                    { new Guid("497f08aa-e5a1-4d57-8868-0fbd5bb5be38"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3322), "10", "10", "10", null, null, "provinceid2" },
                    { new Guid("49dfc0a0-f921-4eca-9488-776d618d9acc"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3337), "Binh Tan", "Binh Tan", "Binh Tan", null, null, "provinceid6" },
                    { new Guid("5d08e87d-f602-445c-9263-ee926e89e861"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3317), "7", "7", "7", null, null, "provinceid7" },
                    { new Guid("5f0b05ae-4322-4694-afb2-459fd4fb98fa"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3316), "6", "6", "6", null, null, "provinceid6" },
                    { new Guid("68c11149-dbb6-40ad-9579-ffa1f5078c8d"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3318), "8", "8", "8", null, null, "provinceid8" },
                    { new Guid("86c97004-ac45-43c7-a68f-6ed1716c9f0d"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3323), "11", "11", "11", null, null, "provinceid3" },
                    { new Guid("a920e78c-d853-49cd-85de-65debf21206e"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3321), "9", "9", "9", null, null, "provinceid1" },
                    { new Guid("b232fb59-44d8-46bc-9d18-bfd3ec712503"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3339), "Thu Duc", "Thu Duc", "Thu Duc", null, null, "provinceid8" },
                    { new Guid("c13f257c-cd5b-4319-b178-24663026f7eb"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3312), "2", "2", "2", null, null, "provinceid2" },
                    { new Guid("d321fbd4-af63-443b-9510-3cbf48650be3"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3304), "1", "1", "1", null, null, "provinceid1" },
                    { new Guid("de19bf00-3196-46b0-aaa3-c9bab5cba054"), 1L, new DateTime(2023, 6, 3, 12, 48, 4, 396, DateTimeKind.Utc).AddTicks(3315), "5", "5", "5", null, null, "provinceid5" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_District_ProvinceCode",
                schema: "E00T",
                table: "District",
                column: "ProvinceCode");

            migrationBuilder.CreateIndex(
                name: "IX_GioiThieu_isUnique",
                schema: "E00T",
                table: "GioiThieu",
                column: "isUnique",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Province_AreaCode",
                schema: "E00T",
                table: "Province",
                column: "AreaCode");

            migrationBuilder.CreateIndex(
                name: "IX_Voucher_Item_E00T_Voucher_InfoId",
                schema: "E00T",
                table: "Voucher_Item",
                column: "E00T_Voucher_InfoId");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherType_E00T_Voucher_InfoId",
                schema: "E00T",
                table: "VoucherType",
                column: "E00T_Voucher_InfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Account",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Account_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Area_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Area_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Bank",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Bank_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "BRANCH",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "BRANCH_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Cat",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Cat_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Cat_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "ChangeCode",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "District",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "District_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "District_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "EVFieldName",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "EVTableName",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Form",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "GioiThieu",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "GioiThieu_CT",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Help",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "KhuyenMai_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "KhuyenMai_Info_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "KhuyenMai_Item_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Log_DoiTuong",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Log_DoiTuongCT",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Log_DoiTuongCT_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "OpeningAccount",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Partner",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Partner_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTable_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTable_Info_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTable_Item",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTable_Item_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTablePO_INFO",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "PriceTablePO_ITEM",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Product_BarCode_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Product_Barcode_Unit_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Product_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Product_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "ProductUnit",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "ProductUnit_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Province_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Province_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "RATE",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Relation_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Relation_Item",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Reports_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Reports_Item",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_DoiTuong",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_KieuDL",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_KieuDL_DLloc",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_KieuDL_DLloc_Ten",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_ToanTuKet",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Search_ToHopDieuKien",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Setup_Help",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Transaction_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VIPCARD",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VIPCARD_ImportExcel",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VIPCARD_SuDungDiem",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VIPCARD_SuDungDiem_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VIPCARD_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Voucher_Item",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Voucher_Item_TableLog",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "VoucherType",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Province",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Product",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Voucher_Info",
                schema: "E00T");

            migrationBuilder.DropTable(
                name: "Area",
                schema: "E00T");
        }
    }
}
