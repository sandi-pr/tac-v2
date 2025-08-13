using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoltenCore.TestPortal.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QueryDumps",
                columns: table => new
                {
                    Variable_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValueInt = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                });

            migrationBuilder.CreateTable(
                name: "Tenant",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccentColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_Width = table.Column<int>(type: "int", nullable: true),
                    Logo_Height = table.Column<int>(type: "int", nullable: true),
                    Logo_ThumbnailFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_Size = table.Column<long>(type: "bigint", nullable: true),
                    Logo_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Logo_Version = table.Column<int>(type: "int", nullable: true),
                    Logo_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailSignoff = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailProvider = table.Column<int>(type: "int", nullable: false),
                    SMTPSender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SMTPSenderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SMTPServer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SMTPUsername = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SMTPPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SMTPSSL = table.Column<bool>(type: "bit", nullable: false),
                    SMTPPort = table.Column<int>(type: "int", nullable: false),
                    ExchangeUsername = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExchangePassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExchangeUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenant", x => x.Ref);
                });

            migrationBuilder.CreateTable(
                name: "AdditionalReference",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ModelType = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalReference", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_AdditionalReference_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ApprovalGroup",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConfirmIdentity = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StageKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TriggerType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalGroup", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ApprovalGroup_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ApprovalCondition",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: true),
                    CustomClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PropertyTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Property = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PropertyConditionContextType = table.Column<int>(type: "int", nullable: true),
                    PropertyConditionType = table.Column<int>(type: "int", nullable: true),
                    PropertyComparisonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyComparisonListValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PropertyComparisonDateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GroupRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalCondition", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ApprovalCondition_ApprovalGroup_GroupRef",
                        column: x => x.GroupRef,
                        principalTable: "ApprovalGroup",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_ApprovalCondition_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ApprovalUser",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupRef = table.Column<int>(type: "int", nullable: true),
                    ApproverId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalUser", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ApprovalUser_ApprovalGroup_GroupRef",
                        column: x => x.GroupRef,
                        principalTable: "ApprovalGroup",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_ApprovalUser_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Groups = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastRequest = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CoverStyle = table.Column<int>(type: "int", nullable: false),
                    Disabled = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    OrgRef = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedImage_Width = table.Column<int>(type: "int", nullable: true),
                    UploadedImage_Height = table.Column<int>(type: "int", nullable: true),
                    UploadedImage_ThumbnailFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedImage_Size = table.Column<long>(type: "bigint", nullable: true),
                    UploadedImage_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedImage_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedImage_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedImage_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UploadedImage_Version = table.Column<int>(type: "int", nullable: true),
                    UploadedImage_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EmailNotifications = table.Column<bool>(type: "bit", nullable: false),
                    SMSNotifications = table.Column<bool>(type: "bit", nullable: false),
                    LoginNotifications = table.Column<bool>(type: "bit", nullable: false),
                    HasConfirmedAuthenticator = table.Column<bool>(type: "bit", nullable: false),
                    Location_Latitiude = table.Column<double>(type: "float", nullable: true),
                    Location_Longitude = table.Column<double>(type: "float", nullable: true),
                    Location_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetUsers_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Attachment",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    File_Size = table.Column<long>(type: "bigint", nullable: true),
                    File_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    File_Version = table.Column<int>(type: "int", nullable: true),
                    File_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachment", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Attachment_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "AuditLog",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelType = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    NewValue = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Property = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLog", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_AuditLog_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AuditLog_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AuditLog_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AuditLog_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Bookmark",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookmark", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Bookmark_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookmark_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookmark_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookmark_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LastReply = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    ExternalAuthor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalAuthorTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Comment_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_Comment_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "Comment",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_Comment_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "CommunicationLog",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", maxLength: 30000, nullable: true),
                    Sensitive = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Error = table.Column<string>(type: "nvarchar(max)", maxLength: 9000, nullable: true),
                    Success = table.Column<bool>(type: "bit", nullable: false),
                    Method = table.Column<int>(type: "int", nullable: false),
                    To = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    JsonData = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: true),
                    ConnectedModelIds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunicationLog", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_CommunicationLog_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommunicationLog_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommunicationLog_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommunicationLog_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "CustomDashboard",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Public = table.Column<bool>(type: "bit", nullable: false),
                    JsonData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomDashboard", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_CustomDashboard_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CustomDashboard_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CustomDashboard_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CustomDashboard_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DataStoreEntity",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Group = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    AssemblyQualifiedType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AttachedId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AttachedType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    DataStoreValue = table.Column<string>(type: "nvarchar(max)", maxLength: 20000, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataStoreEntity", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DataStoreEntity_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreEntity_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreEntity_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreEntity_DataStoreEntity_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "DataStoreEntity",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DataStoreEntity_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Dictionary",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    SystemGenerated = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dictionary", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Dictionary_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dictionary_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dictionary_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dictionary_Dictionary_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "Dictionary",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_Dictionary_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DictionaryMultiItemLinkContainer",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryMultiItemLinkContainer", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DictionaryMultiItemLinkContainer_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryMultiItemLinkContainer_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryMultiItemLinkContainer_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryMultiItemLinkContainer_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DisplayOrderItem",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Index = table.Column<int>(type: "int", nullable: false),
                    ContextName = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisplayOrderItem", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DisplayOrderItem_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DisplayOrderItem_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DisplayOrderItem_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DisplayOrderItem_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicApp",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicApp", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicApp_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicApp_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicApp_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicApp_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "EntityAutomation",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    ParentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DynamicType = table.Column<bool>(type: "bit", nullable: false),
                    LastRun = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TriggerType = table.Column<int>(type: "int", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityAutomation", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_EntityAutomation_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomation_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomation_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomation_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ImageAttachment",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Image_Width = table.Column<int>(type: "int", nullable: true),
                    Image_Height = table.Column<int>(type: "int", nullable: true),
                    Image_ThumbnailFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Size = table.Column<long>(type: "bigint", nullable: true),
                    Image_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Image_Version = table.Column<int>(type: "int", nullable: true),
                    Image_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Index = table.Column<int>(type: "int", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageAttachment", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ImageAttachment_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ImageAttachment_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ImageAttachment_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ImageAttachment_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "MobileApp",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    XamarinApp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppleBundle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppleVersions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppleBuilds = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppleStoreUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    NotificationsMode = table.Column<int>(type: "int", nullable: false),
                    Certificate_Size = table.Column<long>(type: "bigint", nullable: true),
                    Certificate_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Certificate_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Certificate_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Certificate_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Certificate_Version = table.Column<int>(type: "int", nullable: true),
                    Certificate_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CertificatePassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GoogledBundle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GoogleVersions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GoogleBuilds = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GoogleStoreUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    FirebaseCloudMessagingClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirebaseCloudMessagingKey = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    ForceUpdates = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileApp", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_MobileApp_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileApp_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileApp_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileApp_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "MobileDevice",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayOrientation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayRotation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayDensity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayHeight = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayWidth = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceIdiom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceManufacturer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceModel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CurrentPage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CurrentTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppState = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BatteryState = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BatteryLevel = table.Column<double>(type: "float", maxLength: 100, nullable: false),
                    PowerSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ConnectionProfiles = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NetworkAccess = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DevicePlatform = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OSVersion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppPackage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastRequest = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Installed = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Launched = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BuildHistory = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VersionHistory = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    XamarinApp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppVersion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AppBuild = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DebugBuild = table.Column<bool>(type: "bit", nullable: false),
                    IsFirstLaunchForCurrentBuild = table.Column<bool>(type: "bit", nullable: false),
                    IsFirstLaunchForCurrentVersion = table.Column<bool>(type: "bit", nullable: false),
                    Location_Latitiude = table.Column<double>(type: "float", nullable: true),
                    Location_Longitude = table.Column<double>(type: "float", nullable: true),
                    Location_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_Latitude = table.Column<double>(type: "float", nullable: true),
                    LocationTimestamp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Permissions = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PushToken = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    PushTokenUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileDevice", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_MobileDevice_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileDevice_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileDevice_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MobileDevice_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Handler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModelType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModelPayload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Seen = table.Column<bool>(type: "bit", nullable: false),
                    Clicked = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Notification_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notification_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notification_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notification_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "NotificationPreference",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    On = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreference", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_NotificationPreference_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationPreference_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationPreference_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationPreference_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Organisation",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organisation", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Organisation_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Organisation_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Organisation_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Organisation_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ProcessLog",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StepName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Started = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Finished = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    LogNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    StageDuration = table.Column<long>(type: "bigint", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessLog", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ProcessLog_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessLog_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessLog_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProcessLog_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Rating",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rating", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Rating_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Rating_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Rating_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Rating_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Reminder",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminder", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Reminder_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reminder_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reminder_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reminder_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Room",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Type = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    LastMessageRecieved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Room", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Room_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Room_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Room_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Room_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TaggedUser",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaggedUser", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TaggedUser_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaggedUser_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaggedUser_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaggedUser_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TaskList",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastMessageRecieved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Index = table.Column<int>(type: "int", nullable: false),
                    Public = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskList", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TaskList_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskList_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskList_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskList_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TodaysTasks",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ids = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodaysTasks", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TodaysTasks_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TodaysTasks_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TodaysTasks_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TodaysTasks_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "UserFeed",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFeed", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_UserFeed_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserFeed_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserFeed_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserFeed_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "UserGroup",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Roles = table.Column<string>(type: "nvarchar(max)", maxLength: 100000, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroup", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_UserGroup_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserGroup_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserGroup_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserGroup_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Like",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CommentRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Like", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Like_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Like_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Like_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Like_Comment_CommentRef",
                        column: x => x.CommentRef,
                        principalTable: "Comment",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_Like_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DataStoreValue",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    StringVal = table.Column<string>(type: "nvarchar(max)", maxLength: 9999, nullable: true),
                    JsonVal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoolVal = table.Column<bool>(type: "bit", nullable: false),
                    DecimalVal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LongVal = table.Column<long>(type: "bigint", nullable: false),
                    IntVal = table.Column<int>(type: "int", nullable: false),
                    DateTimeVal = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeSpanVal = table.Column<long>(type: "bigint", nullable: false),
                    DoubleVal = table.Column<double>(type: "float", nullable: false),
                    EntityRef = table.Column<int>(type: "int", nullable: true),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    AssemblyType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataStoreValue", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DataStoreValue_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreValue_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreValue_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DataStoreValue_DataStoreEntity_EntityRef",
                        column: x => x.EntityRef,
                        principalTable: "DataStoreEntity",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DataStoreValue_DataStoreValue_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "DataStoreValue",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DataStoreValue_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DictionaryItem",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DictionaryRef = table.Column<int>(type: "int", nullable: true),
                    SystemGenerated = table.Column<bool>(type: "bit", nullable: false),
                    GroupRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryItem", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DictionaryItem_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItem_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItem_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItem_Dictionary_DictionaryRef",
                        column: x => x.DictionaryRef,
                        principalTable: "Dictionary",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DictionaryItem_DictionaryItem_GroupRef",
                        column: x => x.GroupRef,
                        principalTable: "DictionaryItem",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DictionaryItem_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DictionaryItemLinkItem",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContainerRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryItemLinkItem", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DictionaryItemLinkItem_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItemLinkItem_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItemLinkItem_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DictionaryItemLinkItem_DictionaryMultiItemLinkContainer_ContainerRef",
                        column: x => x.ContainerRef,
                        principalTable: "DictionaryMultiItemLinkContainer",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DictionaryItemLinkItem_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicDefinition",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TypeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Plural = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    SidebarNavigation = table.Column<int>(type: "int", nullable: false),
                    ListingView = table.Column<bool>(type: "bit", nullable: false),
                    DetailsView = table.Column<bool>(type: "bit", nullable: false),
                    CreateView = table.Column<bool>(type: "bit", nullable: false),
                    DashboardView = table.Column<bool>(type: "bit", nullable: false),
                    InfoPanel = table.Column<bool>(type: "bit", nullable: false),
                    GranularPermissions = table.Column<bool>(type: "bit", nullable: false),
                    CanBeCreated = table.Column<bool>(type: "bit", nullable: false),
                    CanBeEdited = table.Column<bool>(type: "bit", nullable: false),
                    CanBeDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CanViewDetails = table.Column<bool>(type: "bit", nullable: false),
                    Comments = table.Column<bool>(type: "bit", nullable: false),
                    Attachments = table.Column<bool>(type: "bit", nullable: false),
                    AuditTrail = table.Column<bool>(type: "bit", nullable: false),
                    AppRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicDefinition", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicDefinition_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicDefinition_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicDefinition_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicDefinition_DynamicApp_AppRef",
                        column: x => x.AppRef,
                        principalTable: "DynamicApp",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicDefinition_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "EntityAutomationCondition",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    AutomationRef = table.Column<int>(type: "int", nullable: true),
                    Property = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertComparisonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyConditionType = table.Column<int>(type: "int", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityAutomationCondition", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_EntityAutomationCondition_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationCondition_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationCondition_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationCondition_EntityAutomation_AutomationRef",
                        column: x => x.AutomationRef,
                        principalTable: "EntityAutomation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationCondition_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "EntityAutomationTrigger",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AutomationRef = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityAutomationTrigger", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_EntityAutomationTrigger_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationTrigger_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationTrigger_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationTrigger_EntityAutomation_AutomationRef",
                        column: x => x.AutomationRef,
                        principalTable: "EntityAutomation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationTrigger_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "RoomMember",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomRef = table.Column<int>(type: "int", nullable: true),
                    LastKeystroke = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastCheck = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessage = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomMember", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_RoomMember_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMember_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMember_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMember_Room_RoomRef",
                        column: x => x.RoomRef,
                        principalTable: "Room",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_RoomMember_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "RoomMessage",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomRef = table.Column<int>(type: "int", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: true),
                    File_Size = table.Column<long>(type: "bigint", nullable: true),
                    File_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    File_Version = table.Column<int>(type: "int", nullable: true),
                    File_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomMessage", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_RoomMessage_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessage_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessage_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessage_Room_RoomRef",
                        column: x => x.RoomRef,
                        principalTable: "Room",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_RoomMessage_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TaskListMember",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListRef = table.Column<int>(type: "int", nullable: true),
                    Index = table.Column<int>(type: "int", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskListMember", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TaskListMember_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListMember_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListMember_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListMember_TaskList_ListRef",
                        column: x => x.ListRef,
                        principalTable: "TaskList",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TaskListMember_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "ApprovalUserGroup",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupRef = table.Column<int>(type: "int", nullable: true),
                    UserGroupRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalUserGroup", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_ApprovalGroup_GroupRef",
                        column: x => x.GroupRef,
                        principalTable: "ApprovalGroup",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_ApprovalUserGroup_UserGroup_UserGroupRef",
                        column: x => x.UserGroupRef,
                        principalTable: "UserGroup",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "EntityAutomationAction",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AutomationRef = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    EmailTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EmailSubject = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmailMessage = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: true),
                    SMSTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SMSMessage = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    NotificationTarget = table.Column<int>(type: "int", nullable: false),
                    NotificationUserGroupRef = table.Column<int>(type: "int", nullable: true),
                    NotificationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NotificationOrganisationRef = table.Column<int>(type: "int", nullable: true),
                    NotificationTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NotificationMessage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WebHookRequestType = table.Column<int>(type: "int", nullable: false),
                    WebHookBodyType = table.Column<int>(type: "int", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    WebHookUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    WebHookRequestBody = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: true),
                    TaskTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskPriority = table.Column<int>(type: "int", nullable: false),
                    TaskCompletionNote = table.Column<bool>(type: "bit", nullable: false),
                    TaskDueDays = table.Column<int>(type: "int", nullable: true),
                    EntityFunction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityAutomationAction", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_AspNetUsers_NotificationUserId",
                        column: x => x.NotificationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_EntityAutomation_AutomationRef",
                        column: x => x.AutomationRef,
                        principalTable: "EntityAutomation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_Organisation_NotificationOrganisationRef",
                        column: x => x.NotificationOrganisationRef,
                        principalTable: "Organisation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationAction_UserGroup_NotificationUserGroupRef",
                        column: x => x.NotificationUserGroupRef,
                        principalTable: "UserGroup",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TaskListItem",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Task = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequiesCompletionNote = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Team = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrgRef = table.Column<int>(type: "int", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupRef = table.Column<int>(type: "int", nullable: true),
                    DependsOnRef = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Complete = table.Column<bool>(type: "bit", nullable: false),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CompletionNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Source = table.Column<int>(type: "int", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ListRef = table.Column<int>(type: "int", nullable: true),
                    Index = table.Column<int>(type: "int", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskListItem", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TaskListItem_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListItem_AspNetUsers_CompletedById",
                        column: x => x.CompletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListItem_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListItem_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListItem_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskListItem_Organisation_OrgRef",
                        column: x => x.OrgRef,
                        principalTable: "Organisation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TaskListItem_TaskList_ListRef",
                        column: x => x.ListRef,
                        principalTable: "TaskList",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TaskListItem_TaskListItem_DependsOnRef",
                        column: x => x.DependsOnRef,
                        principalTable: "TaskListItem",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TaskListItem_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TaskListItem_UserGroup_GroupRef",
                        column: x => x.GroupRef,
                        principalTable: "UserGroup",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "Note",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CategoryRef = table.Column<int>(type: "int", nullable: true),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Note", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_Note_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Note_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Note_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Note_DictionaryItem_CategoryRef",
                        column: x => x.CategoryRef,
                        principalTable: "DictionaryItem",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_Note_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TestEntity",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TestDicRef = table.Column<int>(type: "int", nullable: true),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    Derpinga = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganisationRef = table.Column<int>(type: "int", nullable: true),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HtmlValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MultiLineText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MultiSelect = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dropdown = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreditCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Currency = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decimal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Integer = table.Column<int>(type: "int", nullable: false),
                    Float = table.Column<float>(type: "real", nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NullableCurrency = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NullableDecimal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NullableInteger = table.Column<int>(type: "int", nullable: true),
                    NullableFloat = table.Column<float>(type: "real", nullable: true),
                    NullablePercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Both = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Timespan = table.Column<TimeSpan>(type: "time", nullable: false),
                    NullableDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NullableTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NullableBoth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NullableTimespan = table.Column<TimeSpan>(type: "time", nullable: true),
                    GeoLocation_Latitiude = table.Column<double>(type: "float", nullable: true),
                    GeoLocation_Longitude = table.Column<double>(type: "float", nullable: true),
                    GeoLocation_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeoLocation_Latitude = table.Column<double>(type: "float", nullable: true),
                    GeoLine_EnocdedData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeoLine_Count = table.Column<int>(type: "int", nullable: true),
                    GeoLine_Kilometers = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GeoLine_MinPointLat = table.Column<double>(type: "float", nullable: true),
                    GeoLine_MinPointLon = table.Column<double>(type: "float", nullable: true),
                    GeoLine_MaxPointLat = table.Column<double>(type: "float", nullable: true),
                    GeoLine_MaxPointLon = table.Column<double>(type: "float", nullable: true),
                    Dimensions_Width = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Dimensions_Height = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Dimensions_Depth = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Dimensions_Unit = table.Column<int>(type: "int", nullable: true),
                    Weight_Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Weight_Unit = table.Column<int>(type: "int", nullable: true),
                    Length_Measurement = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Length_Unit = table.Column<int>(type: "int", nullable: true),
                    File_Size = table.Column<long>(type: "bigint", nullable: true),
                    File_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    File_Version = table.Column<int>(type: "int", nullable: true),
                    File_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Width = table.Column<int>(type: "int", nullable: true),
                    Image_Height = table.Column<int>(type: "int", nullable: true),
                    Image_ThumbnailFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Size = table.Column<long>(type: "bigint", nullable: true),
                    Image_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Image_Version = table.Column<int>(type: "int", nullable: true),
                    Image_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video_Width = table.Column<int>(type: "int", nullable: true),
                    Video_Height = table.Column<int>(type: "int", nullable: true),
                    Video_Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    Video_Size = table.Column<long>(type: "bigint", nullable: true),
                    Video_FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video_OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video_Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video_Uploaded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Video_Version = table.Column<int>(type: "int", nullable: true),
                    Video_MD5Hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestEntity", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TestEntity_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestEntity_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestEntity_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestEntity_DictionaryItem_TestDicRef",
                        column: x => x.TestDicRef,
                        principalTable: "DictionaryItem",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TestEntity_Organisation_OrganisationRef",
                        column: x => x.OrganisationRef,
                        principalTable: "Organisation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TestEntity_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TestEntity_TestEntity_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "TestEntity",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicEntity",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicEntity", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicEntity_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntity_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntity_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntity_DynamicDefinition_TypeRef",
                        column: x => x.TypeRef,
                        principalTable: "DynamicDefinition",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicEntity_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicSectionDefinition",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    DefinitionRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicSectionDefinition", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicSectionDefinition_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicSectionDefinition_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicSectionDefinition_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicSectionDefinition_DynamicDefinition_DefinitionRef",
                        column: x => x.DefinitionRef,
                        principalTable: "DynamicDefinition",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicSectionDefinition_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "EntityAutomationLog",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AutomationRef = table.Column<int>(type: "int", nullable: true),
                    TriggerRef = table.Column<int>(type: "int", nullable: true),
                    Success = table.Column<bool>(type: "bit", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: false),
                    Started = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityAutomationLog", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_EntityAutomation_AutomationRef",
                        column: x => x.AutomationRef,
                        principalTable: "EntityAutomation",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_EntityAutomationTrigger_TriggerRef",
                        column: x => x.TriggerRef,
                        principalTable: "EntityAutomationTrigger",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_EntityAutomationLog_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "RoomMessageState",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageRef = table.Column<int>(type: "int", nullable: true),
                    Seen = table.Column<bool>(type: "bit", nullable: false),
                    Hidden = table.Column<bool>(type: "bit", nullable: false),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomMessageState", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_RoomMessageState_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessageState_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessageState_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoomMessageState_RoomMessage_MessageRef",
                        column: x => x.MessageRef,
                        principalTable: "RoomMessage",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_RoomMessageState_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "TestChild",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelAboveRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestChild", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_TestChild_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestChild_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestChild_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TestChild_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_TestChild_TestEntity_LevelAboveRef",
                        column: x => x.LevelAboveRef,
                        principalTable: "TestEntity",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicPropertyDefinition",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    HelpText = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    RegularExpression = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: false),
                    ShowOnTable = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnCreate = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnEdit = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnInfo = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ParentRef = table.Column<int>(type: "int", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicPropertyDefinition", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicPropertyDefinition_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicPropertyDefinition_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicPropertyDefinition_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicPropertyDefinition_DynamicSectionDefinition_ParentRef",
                        column: x => x.ParentRef,
                        principalTable: "DynamicSectionDefinition",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicPropertyDefinition_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateTable(
                name: "DynamicEntityProperty",
                columns: table => new
                {
                    Ref = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyRef = table.Column<int>(type: "int", nullable: true),
                    EntityRef = table.Column<int>(type: "int", nullable: true),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailValue = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    MultilineStringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebAddressValue = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    PhoneValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TagsValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IntValue = table.Column<int>(type: "int", nullable: true),
                    PercentValue = table.Column<int>(type: "int", nullable: true),
                    DoubleValue = table.Column<double>(type: "float", nullable: true),
                    DecimalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrencyValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LongValue = table.Column<long>(type: "bigint", nullable: true),
                    FloatValue = table.Column<float>(type: "real", nullable: true),
                    DateTimeValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeSpanValue = table.Column<TimeSpan>(type: "time", nullable: true),
                    BoolValue = table.Column<bool>(type: "bit", nullable: true),
                    GeoLocationValue_Latitiude = table.Column<double>(type: "float", nullable: true),
                    GeoLocationValue_Longitude = table.Column<double>(type: "float", nullable: true),
                    GeoLocationValue_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeoLocationValue_Latitude = table.Column<double>(type: "float", nullable: true),
                    TenantRef = table.Column<int>(type: "int", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AllTenants = table.Column<bool>(type: "bit", nullable: false),
                    Meta_Version = table.Column<int>(type: "int", nullable: true),
                    Meta_Locked = table.Column<bool>(type: "bit", nullable: true),
                    Meta_Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Meta_LastedEditorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Meta_Archived = table.Column<bool>(type: "bit", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicEntityProperty", x => x.Ref);
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_AspNetUsers_Meta_LastedEditorId",
                        column: x => x.Meta_LastedEditorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_DynamicEntity_EntityRef",
                        column: x => x.EntityRef,
                        principalTable: "DynamicEntity",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_DynamicPropertyDefinition_PropertyRef",
                        column: x => x.PropertyRef,
                        principalTable: "DynamicPropertyDefinition",
                        principalColumn: "Ref");
                    table.ForeignKey(
                        name: "FK_DynamicEntityProperty_Tenant_TenantRef",
                        column: x => x.TenantRef,
                        principalTable: "Tenant",
                        principalColumn: "Ref");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_AssignedToId",
                table: "AdditionalReference",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created",
                table: "AdditionalReference",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created_Id",
                table: "AdditionalReference",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created_Key",
                table: "AdditionalReference",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created_ModelId",
                table: "AdditionalReference",
                columns: new[] { "Created", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created_ModelType",
                table: "AdditionalReference",
                columns: new[] { "Created", "ModelType" });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Created_Reference",
                table: "AdditionalReference",
                columns: new[] { "Created", "Reference" });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_CreatorId",
                table: "AdditionalReference",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Id",
                table: "AdditionalReference",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Key",
                table: "AdditionalReference",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_LastUpdated",
                table: "AdditionalReference",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Meta_LastedEditorId",
                table: "AdditionalReference",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_ModelId",
                table: "AdditionalReference",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_ModelType",
                table: "AdditionalReference",
                column: "ModelType");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_Reference",
                table: "AdditionalReference",
                column: "Reference");

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalReference_TenantRef",
                table: "AdditionalReference",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_AssignedToId",
                table: "ApprovalCondition",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Created",
                table: "ApprovalCondition",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Created_Id",
                table: "ApprovalCondition",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Created_Key",
                table: "ApprovalCondition",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_CreatorId",
                table: "ApprovalCondition",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_GroupRef",
                table: "ApprovalCondition",
                column: "GroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Id",
                table: "ApprovalCondition",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Key",
                table: "ApprovalCondition",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_LastUpdated",
                table: "ApprovalCondition",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_Meta_LastedEditorId",
                table: "ApprovalCondition",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalCondition_TenantRef",
                table: "ApprovalCondition",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_AssignedToId",
                table: "ApprovalGroup",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Created",
                table: "ApprovalGroup",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Created_Id",
                table: "ApprovalGroup",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Created_Key",
                table: "ApprovalGroup",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_CreatorId",
                table: "ApprovalGroup",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Id",
                table: "ApprovalGroup",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Key",
                table: "ApprovalGroup",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_LastUpdated",
                table: "ApprovalGroup",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_Meta_LastedEditorId",
                table: "ApprovalGroup",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalGroup_TenantRef",
                table: "ApprovalGroup",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_ApproverId",
                table: "ApprovalUser",
                column: "ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_AssignedToId",
                table: "ApprovalUser",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Created",
                table: "ApprovalUser",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Created_Id",
                table: "ApprovalUser",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Created_Key",
                table: "ApprovalUser",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_CreatorId",
                table: "ApprovalUser",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_GroupRef",
                table: "ApprovalUser",
                column: "GroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Id",
                table: "ApprovalUser",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Key",
                table: "ApprovalUser",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_LastUpdated",
                table: "ApprovalUser",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_Meta_LastedEditorId",
                table: "ApprovalUser",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUser_TenantRef",
                table: "ApprovalUser",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_AssignedToId",
                table: "ApprovalUserGroup",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Created",
                table: "ApprovalUserGroup",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Created_Id",
                table: "ApprovalUserGroup",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Created_Key",
                table: "ApprovalUserGroup",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_CreatorId",
                table: "ApprovalUserGroup",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_GroupRef",
                table: "ApprovalUserGroup",
                column: "GroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Id",
                table: "ApprovalUserGroup",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Key",
                table: "ApprovalUserGroup",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_LastUpdated",
                table: "ApprovalUserGroup",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_Meta_LastedEditorId",
                table: "ApprovalUserGroup",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_TenantRef",
                table: "ApprovalUserGroup",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalUserGroup_UserGroupRef",
                table: "ApprovalUserGroup",
                column: "UserGroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ManagerId",
                table: "AspNetUsers",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_OrgRef",
                table: "AspNetUsers",
                column: "OrgRef");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TenantRef",
                table: "AspNetUsers",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_AssignedToId",
                table: "Attachment",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created",
                table: "Attachment",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created_Id",
                table: "Attachment",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created_Key",
                table: "Attachment",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created_ModelId",
                table: "Attachment",
                columns: new[] { "Created", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created_ModelType",
                table: "Attachment",
                columns: new[] { "Created", "ModelType" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Created_Name",
                table: "Attachment",
                columns: new[] { "Created", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_CreatorId",
                table: "Attachment",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Id",
                table: "Attachment",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Key",
                table: "Attachment",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_LastUpdated",
                table: "Attachment",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Meta_LastedEditorId",
                table: "Attachment",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_ModelId",
                table: "Attachment",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_ModelType",
                table: "Attachment",
                column: "ModelType");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_ModelType_ModelId",
                table: "Attachment",
                columns: new[] { "ModelType", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_Name",
                table: "Attachment",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_TenantRef",
                table: "Attachment",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_AssignedToId",
                table: "AuditLog",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Created",
                table: "AuditLog",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Created_Id",
                table: "AuditLog",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Created_Key",
                table: "AuditLog",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Created_ModelType_Type",
                table: "AuditLog",
                columns: new[] { "Created", "ModelType", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_CreatorId",
                table: "AuditLog",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Id",
                table: "AuditLog",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Key",
                table: "AuditLog",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_LastUpdated",
                table: "AuditLog",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Meta_LastedEditorId",
                table: "AuditLog",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_ModelType_Type_Created",
                table: "AuditLog",
                columns: new[] { "ModelType", "Type", "Created" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_TenantRef",
                table: "AuditLog",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_AssignedToId",
                table: "Bookmark",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Created",
                table: "Bookmark",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Created_Id",
                table: "Bookmark",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Created_Key",
                table: "Bookmark",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_CreatorId",
                table: "Bookmark",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Id",
                table: "Bookmark",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Key",
                table: "Bookmark",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_LastUpdated",
                table: "Bookmark",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_Meta_LastedEditorId",
                table: "Bookmark",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookmark_TenantRef",
                table: "Bookmark",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_AssignedToId",
                table: "Comment",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Created",
                table: "Comment",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Created_Id",
                table: "Comment",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Created_Key",
                table: "Comment",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Created_ModelId",
                table: "Comment",
                columns: new[] { "Created", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Created_ModelType",
                table: "Comment",
                columns: new[] { "Created", "ModelType" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_CreatorId",
                table: "Comment",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Id",
                table: "Comment",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Key",
                table: "Comment",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_LastUpdated",
                table: "Comment",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Meta_LastedEditorId",
                table: "Comment",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ModelId",
                table: "Comment",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ModelType",
                table: "Comment",
                column: "ModelType");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ModelType_ModelId",
                table: "Comment",
                columns: new[] { "ModelType", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ParentRef",
                table: "Comment",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_TenantRef",
                table: "Comment",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_AssignedToId",
                table: "CommunicationLog",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_ConnectedModelIds",
                table: "CommunicationLog",
                column: "ConnectedModelIds");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created",
                table: "CommunicationLog",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_ConnectedModelIds",
                table: "CommunicationLog",
                columns: new[] { "Created", "ConnectedModelIds" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Id",
                table: "CommunicationLog",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Key",
                table: "CommunicationLog",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Method",
                table: "CommunicationLog",
                columns: new[] { "Created", "Method" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Subject",
                table: "CommunicationLog",
                columns: new[] { "Created", "Subject" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Success",
                table: "CommunicationLog",
                columns: new[] { "Created", "Success" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_To",
                table: "CommunicationLog",
                columns: new[] { "Created", "To" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Created_Type",
                table: "CommunicationLog",
                columns: new[] { "Created", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_CreatorId",
                table: "CommunicationLog",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Id",
                table: "CommunicationLog",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Key",
                table: "CommunicationLog",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_LastUpdated",
                table: "CommunicationLog",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Meta_LastedEditorId",
                table: "CommunicationLog",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Method",
                table: "CommunicationLog",
                column: "Method");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Subject",
                table: "CommunicationLog",
                column: "Subject");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Success",
                table: "CommunicationLog",
                column: "Success");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_TenantRef",
                table: "CommunicationLog",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_To",
                table: "CommunicationLog",
                column: "To");

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationLog_Type",
                table: "CommunicationLog",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_AssignedToId",
                table: "CustomDashboard",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Created",
                table: "CustomDashboard",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Created_Id",
                table: "CustomDashboard",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Created_Key",
                table: "CustomDashboard",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_CreatorId",
                table: "CustomDashboard",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Id",
                table: "CustomDashboard",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Key",
                table: "CustomDashboard",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_LastUpdated",
                table: "CustomDashboard",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_Meta_LastedEditorId",
                table: "CustomDashboard",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomDashboard_TenantRef",
                table: "CustomDashboard",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_AssemblyQualifiedType",
                table: "DataStoreEntity",
                column: "AssemblyQualifiedType");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_AssignedToId",
                table: "DataStoreEntity",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Created",
                table: "DataStoreEntity",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Created_AssemblyQualifiedType",
                table: "DataStoreEntity",
                columns: new[] { "Created", "AssemblyQualifiedType" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Created_Id",
                table: "DataStoreEntity",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Created_Key",
                table: "DataStoreEntity",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_CreatorId",
                table: "DataStoreEntity",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Id",
                table: "DataStoreEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Key",
                table: "DataStoreEntity",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_LastUpdated",
                table: "DataStoreEntity",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_Meta_LastedEditorId",
                table: "DataStoreEntity",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_ParentRef",
                table: "DataStoreEntity",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreEntity_TenantRef",
                table: "DataStoreEntity",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_AssignedToId",
                table: "DataStoreValue",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_BoolVal",
                table: "DataStoreValue",
                column: "BoolVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created",
                table: "DataStoreValue",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_BoolVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "BoolVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_DateTimeVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "DateTimeVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_DecimalVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "DecimalVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_DoubleVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "DoubleVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_Id",
                table: "DataStoreValue",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_IntVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "IntVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_Key",
                table: "DataStoreValue",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_LongVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "LongVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_Name",
                table: "DataStoreValue",
                columns: new[] { "Created", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_TimeSpanVal",
                table: "DataStoreValue",
                columns: new[] { "Created", "TimeSpanVal" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Created_Type",
                table: "DataStoreValue",
                columns: new[] { "Created", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_CreatorId",
                table: "DataStoreValue",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_DateTimeVal",
                table: "DataStoreValue",
                column: "DateTimeVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_DecimalVal",
                table: "DataStoreValue",
                column: "DecimalVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_DoubleVal",
                table: "DataStoreValue",
                column: "DoubleVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_EntityRef",
                table: "DataStoreValue",
                column: "EntityRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Id",
                table: "DataStoreValue",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_IntVal",
                table: "DataStoreValue",
                column: "IntVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Key",
                table: "DataStoreValue",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_LastUpdated",
                table: "DataStoreValue",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_LongVal",
                table: "DataStoreValue",
                column: "LongVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Meta_LastedEditorId",
                table: "DataStoreValue",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Name",
                table: "DataStoreValue",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_ParentRef",
                table: "DataStoreValue",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_TenantRef",
                table: "DataStoreValue",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_TimeSpanVal",
                table: "DataStoreValue",
                column: "TimeSpanVal");

            migrationBuilder.CreateIndex(
                name: "IX_DataStoreValue_Type",
                table: "DataStoreValue",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_AssignedToId",
                table: "Dictionary",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_Created",
                table: "Dictionary",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_Created_Id",
                table: "Dictionary",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_CreatorId",
                table: "Dictionary",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_Id",
                table: "Dictionary",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_LastUpdated",
                table: "Dictionary",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_Meta_LastedEditorId",
                table: "Dictionary",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_ParentRef",
                table: "Dictionary",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_Dictionary_TenantRef",
                table: "Dictionary",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_AssignedToId",
                table: "DictionaryItem",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Created",
                table: "DictionaryItem",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Created_Id",
                table: "DictionaryItem",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Created_Key",
                table: "DictionaryItem",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_CreatorId",
                table: "DictionaryItem",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_DictionaryRef",
                table: "DictionaryItem",
                column: "DictionaryRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_GroupRef",
                table: "DictionaryItem",
                column: "GroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Id",
                table: "DictionaryItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Key",
                table: "DictionaryItem",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_LastUpdated",
                table: "DictionaryItem",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_Meta_LastedEditorId",
                table: "DictionaryItem",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItem_TenantRef",
                table: "DictionaryItem",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_AssignedToId",
                table: "DictionaryItemLinkItem",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_ContainerRef",
                table: "DictionaryItemLinkItem",
                column: "ContainerRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Created",
                table: "DictionaryItemLinkItem",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Created_Id",
                table: "DictionaryItemLinkItem",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Created_Key",
                table: "DictionaryItemLinkItem",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_CreatorId",
                table: "DictionaryItemLinkItem",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Id",
                table: "DictionaryItemLinkItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Key",
                table: "DictionaryItemLinkItem",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_LastUpdated",
                table: "DictionaryItemLinkItem",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_Meta_LastedEditorId",
                table: "DictionaryItemLinkItem",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryItemLinkItem_TenantRef",
                table: "DictionaryItemLinkItem",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_AssignedToId",
                table: "DictionaryMultiItemLinkContainer",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Created",
                table: "DictionaryMultiItemLinkContainer",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Created_Id",
                table: "DictionaryMultiItemLinkContainer",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Created_Key",
                table: "DictionaryMultiItemLinkContainer",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_CreatorId",
                table: "DictionaryMultiItemLinkContainer",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Id",
                table: "DictionaryMultiItemLinkContainer",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Key",
                table: "DictionaryMultiItemLinkContainer",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_LastUpdated",
                table: "DictionaryMultiItemLinkContainer",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_Meta_LastedEditorId",
                table: "DictionaryMultiItemLinkContainer",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryMultiItemLinkContainer_TenantRef",
                table: "DictionaryMultiItemLinkContainer",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_AssignedToId",
                table: "DisplayOrderItem",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_ContextName",
                table: "DisplayOrderItem",
                column: "ContextName");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Created",
                table: "DisplayOrderItem",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Created_Id",
                table: "DisplayOrderItem",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Created_Key",
                table: "DisplayOrderItem",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_CreatorId",
                table: "DisplayOrderItem",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Id",
                table: "DisplayOrderItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Key",
                table: "DisplayOrderItem",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_LastUpdated",
                table: "DisplayOrderItem",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_Meta_LastedEditorId",
                table: "DisplayOrderItem",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayOrderItem_TenantRef",
                table: "DisplayOrderItem",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_AssignedToId",
                table: "DynamicApp",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Created",
                table: "DynamicApp",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Created_Id",
                table: "DynamicApp",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Created_Key",
                table: "DynamicApp",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_CreatorId",
                table: "DynamicApp",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Id",
                table: "DynamicApp",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Key",
                table: "DynamicApp",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_LastUpdated",
                table: "DynamicApp",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_Meta_LastedEditorId",
                table: "DynamicApp",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicApp_TenantRef",
                table: "DynamicApp",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_AppRef",
                table: "DynamicDefinition",
                column: "AppRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_AssignedToId",
                table: "DynamicDefinition",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Created",
                table: "DynamicDefinition",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Created_Id",
                table: "DynamicDefinition",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Created_Key",
                table: "DynamicDefinition",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_CreatorId",
                table: "DynamicDefinition",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Id",
                table: "DynamicDefinition",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Key",
                table: "DynamicDefinition",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_LastUpdated",
                table: "DynamicDefinition",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_Meta_LastedEditorId",
                table: "DynamicDefinition",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicDefinition_TenantRef",
                table: "DynamicDefinition",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_AssignedToId",
                table: "DynamicEntity",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Created",
                table: "DynamicEntity",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Created_Id",
                table: "DynamicEntity",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Created_Key",
                table: "DynamicEntity",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_CreatorId",
                table: "DynamicEntity",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Id",
                table: "DynamicEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Key",
                table: "DynamicEntity",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_LastUpdated",
                table: "DynamicEntity",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_Meta_LastedEditorId",
                table: "DynamicEntity",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_TenantRef",
                table: "DynamicEntity",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntity_TypeRef",
                table: "DynamicEntity",
                column: "TypeRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_AssignedToId",
                table: "DynamicEntityProperty",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Created",
                table: "DynamicEntityProperty",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Created_Id",
                table: "DynamicEntityProperty",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Created_Key",
                table: "DynamicEntityProperty",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_CreatorId",
                table: "DynamicEntityProperty",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_EntityRef",
                table: "DynamicEntityProperty",
                column: "EntityRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_GeoLocationValue_Latitude",
                table: "DynamicEntityProperty",
                column: "GeoLocationValue_Latitude");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_GeoLocationValue_Latitude_GeoLocationValue_Longitude",
                table: "DynamicEntityProperty",
                columns: new[] { "GeoLocationValue_Latitude", "GeoLocationValue_Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_GeoLocationValue_Longitude",
                table: "DynamicEntityProperty",
                column: "GeoLocationValue_Longitude");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Id",
                table: "DynamicEntityProperty",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Key",
                table: "DynamicEntityProperty",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_LastUpdated",
                table: "DynamicEntityProperty",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_Meta_LastedEditorId",
                table: "DynamicEntityProperty",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_PropertyRef",
                table: "DynamicEntityProperty",
                column: "PropertyRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicEntityProperty_TenantRef",
                table: "DynamicEntityProperty",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_AssignedToId",
                table: "DynamicPropertyDefinition",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Created",
                table: "DynamicPropertyDefinition",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Created_Id",
                table: "DynamicPropertyDefinition",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Created_Key",
                table: "DynamicPropertyDefinition",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_CreatorId",
                table: "DynamicPropertyDefinition",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Id",
                table: "DynamicPropertyDefinition",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Key",
                table: "DynamicPropertyDefinition",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_LastUpdated",
                table: "DynamicPropertyDefinition",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_Meta_LastedEditorId",
                table: "DynamicPropertyDefinition",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_ParentRef",
                table: "DynamicPropertyDefinition",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicPropertyDefinition_TenantRef",
                table: "DynamicPropertyDefinition",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_AssignedToId",
                table: "DynamicSectionDefinition",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Created",
                table: "DynamicSectionDefinition",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Created_Id",
                table: "DynamicSectionDefinition",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Created_Key",
                table: "DynamicSectionDefinition",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_CreatorId",
                table: "DynamicSectionDefinition",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_DefinitionRef",
                table: "DynamicSectionDefinition",
                column: "DefinitionRef");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Id",
                table: "DynamicSectionDefinition",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Key",
                table: "DynamicSectionDefinition",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_LastUpdated",
                table: "DynamicSectionDefinition",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_Meta_LastedEditorId",
                table: "DynamicSectionDefinition",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_DynamicSectionDefinition_TenantRef",
                table: "DynamicSectionDefinition",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_AssignedToId",
                table: "EntityAutomation",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Created",
                table: "EntityAutomation",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Created_Id",
                table: "EntityAutomation",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Created_Key",
                table: "EntityAutomation",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_CreatorId",
                table: "EntityAutomation",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Id",
                table: "EntityAutomation",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Key",
                table: "EntityAutomation",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_LastUpdated",
                table: "EntityAutomation",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_Meta_LastedEditorId",
                table: "EntityAutomation",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomation_TenantRef",
                table: "EntityAutomation",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_AssignedToId",
                table: "EntityAutomationAction",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_AutomationRef",
                table: "EntityAutomationAction",
                column: "AutomationRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Created",
                table: "EntityAutomationAction",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Created_Id",
                table: "EntityAutomationAction",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Created_Key",
                table: "EntityAutomationAction",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_CreatorId",
                table: "EntityAutomationAction",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Id",
                table: "EntityAutomationAction",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Key",
                table: "EntityAutomationAction",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_LastUpdated",
                table: "EntityAutomationAction",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_Meta_LastedEditorId",
                table: "EntityAutomationAction",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_NotificationOrganisationRef",
                table: "EntityAutomationAction",
                column: "NotificationOrganisationRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_NotificationUserGroupRef",
                table: "EntityAutomationAction",
                column: "NotificationUserGroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_NotificationUserId",
                table: "EntityAutomationAction",
                column: "NotificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationAction_TenantRef",
                table: "EntityAutomationAction",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_AssignedToId",
                table: "EntityAutomationCondition",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_AutomationRef",
                table: "EntityAutomationCondition",
                column: "AutomationRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Created",
                table: "EntityAutomationCondition",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Created_Id",
                table: "EntityAutomationCondition",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Created_Key",
                table: "EntityAutomationCondition",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_CreatorId",
                table: "EntityAutomationCondition",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Id",
                table: "EntityAutomationCondition",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Key",
                table: "EntityAutomationCondition",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_LastUpdated",
                table: "EntityAutomationCondition",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_Meta_LastedEditorId",
                table: "EntityAutomationCondition",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationCondition_TenantRef",
                table: "EntityAutomationCondition",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_AssignedToId",
                table: "EntityAutomationLog",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_AutomationRef",
                table: "EntityAutomationLog",
                column: "AutomationRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Created",
                table: "EntityAutomationLog",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Created_Id",
                table: "EntityAutomationLog",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Created_Key",
                table: "EntityAutomationLog",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_CreatorId",
                table: "EntityAutomationLog",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Id",
                table: "EntityAutomationLog",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Key",
                table: "EntityAutomationLog",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_LastUpdated",
                table: "EntityAutomationLog",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_Meta_LastedEditorId",
                table: "EntityAutomationLog",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_TenantRef",
                table: "EntityAutomationLog",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationLog_TriggerRef",
                table: "EntityAutomationLog",
                column: "TriggerRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_AssignedToId",
                table: "EntityAutomationTrigger",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_AutomationRef",
                table: "EntityAutomationTrigger",
                column: "AutomationRef");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Created",
                table: "EntityAutomationTrigger",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Created_Id",
                table: "EntityAutomationTrigger",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Created_Key",
                table: "EntityAutomationTrigger",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_CreatorId",
                table: "EntityAutomationTrigger",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Id",
                table: "EntityAutomationTrigger",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Key",
                table: "EntityAutomationTrigger",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_LastUpdated",
                table: "EntityAutomationTrigger",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_Meta_LastedEditorId",
                table: "EntityAutomationTrigger",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityAutomationTrigger_TenantRef",
                table: "EntityAutomationTrigger",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_AssignedToId",
                table: "ImageAttachment",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created",
                table: "ImageAttachment",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created_Id",
                table: "ImageAttachment",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created_Key",
                table: "ImageAttachment",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created_ModelId",
                table: "ImageAttachment",
                columns: new[] { "Created", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created_ModelType",
                table: "ImageAttachment",
                columns: new[] { "Created", "ModelType" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Created_Name",
                table: "ImageAttachment",
                columns: new[] { "Created", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_CreatorId",
                table: "ImageAttachment",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Id",
                table: "ImageAttachment",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Key",
                table: "ImageAttachment",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_LastUpdated",
                table: "ImageAttachment",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Meta_LastedEditorId",
                table: "ImageAttachment",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_ModelId",
                table: "ImageAttachment",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_ModelType",
                table: "ImageAttachment",
                column: "ModelType");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_ModelType_ModelId",
                table: "ImageAttachment",
                columns: new[] { "ModelType", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_Name",
                table: "ImageAttachment",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ImageAttachment_TenantRef",
                table: "ImageAttachment",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Like_AssignedToId",
                table: "Like",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Like_CommentRef",
                table: "Like",
                column: "CommentRef");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Created",
                table: "Like",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Created_Id",
                table: "Like",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Like_Created_Key",
                table: "Like",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Like_CreatorId",
                table: "Like",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Id",
                table: "Like",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Key",
                table: "Like",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Like_LastUpdated",
                table: "Like",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Like_Meta_LastedEditorId",
                table: "Like",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Like_TenantRef",
                table: "Like",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_AssignedToId",
                table: "MobileApp",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Created",
                table: "MobileApp",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Created_Id",
                table: "MobileApp",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Created_Key",
                table: "MobileApp",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_CreatorId",
                table: "MobileApp",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Id",
                table: "MobileApp",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Key",
                table: "MobileApp",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_LastUpdated",
                table: "MobileApp",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_Meta_LastedEditorId",
                table: "MobileApp",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileApp_TenantRef",
                table: "MobileApp",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_AssignedToId",
                table: "MobileDevice",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Created",
                table: "MobileDevice",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Created_Id",
                table: "MobileDevice",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Created_Key",
                table: "MobileDevice",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_CreatorId",
                table: "MobileDevice",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Id",
                table: "MobileDevice",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Key",
                table: "MobileDevice",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_LastUpdated",
                table: "MobileDevice",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Location_Latitude",
                table: "MobileDevice",
                column: "Location_Latitude");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Location_Latitude_Location_Longitude",
                table: "MobileDevice",
                columns: new[] { "Location_Latitude", "Location_Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Location_Longitude",
                table: "MobileDevice",
                column: "Location_Longitude");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_Meta_LastedEditorId",
                table: "MobileDevice",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileDevice_TenantRef",
                table: "MobileDevice",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Note_AssignedToId",
                table: "Note",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Note_CategoryRef",
                table: "Note",
                column: "CategoryRef");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Created",
                table: "Note",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Created_Id",
                table: "Note",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Note_Created_Key",
                table: "Note",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Note_CreatorId",
                table: "Note",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Id",
                table: "Note",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Key",
                table: "Note",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Note_LastUpdated",
                table: "Note",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Note_Meta_LastedEditorId",
                table: "Note",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Note_ModelType_ModelId",
                table: "Note",
                columns: new[] { "ModelType", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Note_TenantRef",
                table: "Note",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_AssignedToId",
                table: "Notification",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Created",
                table: "Notification",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Created_Id",
                table: "Notification",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Created_Key",
                table: "Notification",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_CreatorId",
                table: "Notification",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Id",
                table: "Notification",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Key",
                table: "Notification",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_LastUpdated",
                table: "Notification",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_Meta_LastedEditorId",
                table: "Notification",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_TenantRef",
                table: "Notification",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_AssignedToId",
                table: "NotificationPreference",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Created",
                table: "NotificationPreference",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Created_Id",
                table: "NotificationPreference",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Created_Key",
                table: "NotificationPreference",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_CreatorId",
                table: "NotificationPreference",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Id",
                table: "NotificationPreference",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Key",
                table: "NotificationPreference",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_LastUpdated",
                table: "NotificationPreference",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_Meta_LastedEditorId",
                table: "NotificationPreference",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreference_TenantRef",
                table: "NotificationPreference",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_AssignedToId",
                table: "Organisation",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Created",
                table: "Organisation",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Created_Id",
                table: "Organisation",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Created_Key",
                table: "Organisation",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_CreatorId",
                table: "Organisation",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Id",
                table: "Organisation",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Key",
                table: "Organisation",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_LastUpdated",
                table: "Organisation",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Meta_LastedEditorId",
                table: "Organisation",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_TenantRef",
                table: "Organisation",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_AssignedToId",
                table: "ProcessLog",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Created",
                table: "ProcessLog",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Created_Id",
                table: "ProcessLog",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Created_Key",
                table: "ProcessLog",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_CreatorId",
                table: "ProcessLog",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Id",
                table: "ProcessLog",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Key",
                table: "ProcessLog",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_LastUpdated",
                table: "ProcessLog",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_Meta_LastedEditorId",
                table: "ProcessLog",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_TenantRef",
                table: "ProcessLog",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_AssignedToId",
                table: "Rating",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Created",
                table: "Rating",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Created_Id",
                table: "Rating",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Created_Key",
                table: "Rating",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Rating_CreatorId",
                table: "Rating",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Id",
                table: "Rating",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Key",
                table: "Rating",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_LastUpdated",
                table: "Rating",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_Meta_LastedEditorId",
                table: "Rating",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_TenantRef",
                table: "Rating",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_AssignedToId",
                table: "Reminder",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Created",
                table: "Reminder",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Created_Id",
                table: "Reminder",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Created_Key",
                table: "Reminder",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_CreatorId",
                table: "Reminder",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Id",
                table: "Reminder",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Key",
                table: "Reminder",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_LastUpdated",
                table: "Reminder",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Meta_LastedEditorId",
                table: "Reminder",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_TenantRef",
                table: "Reminder",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Room_AssignedToId",
                table: "Room",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Created",
                table: "Room",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Created_Id",
                table: "Room",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Room_Created_Key",
                table: "Room",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_Room_CreatorId",
                table: "Room",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Id",
                table: "Room",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Key",
                table: "Room",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_Room_LastUpdated",
                table: "Room",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Meta_LastedEditorId",
                table: "Room",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Room_TenantRef",
                table: "Room",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_AssignedToId",
                table: "RoomMember",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Created",
                table: "RoomMember",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Created_Id",
                table: "RoomMember",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Created_Key",
                table: "RoomMember",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_CreatorId",
                table: "RoomMember",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Id",
                table: "RoomMember",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Key",
                table: "RoomMember",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_LastUpdated",
                table: "RoomMember",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_Meta_LastedEditorId",
                table: "RoomMember",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_RoomRef",
                table: "RoomMember",
                column: "RoomRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMember_TenantRef",
                table: "RoomMember",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_AssignedToId",
                table: "RoomMessage",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Created",
                table: "RoomMessage",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Created_Id",
                table: "RoomMessage",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Created_Key",
                table: "RoomMessage",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_CreatorId",
                table: "RoomMessage",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Id",
                table: "RoomMessage",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Key",
                table: "RoomMessage",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_LastUpdated",
                table: "RoomMessage",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_Meta_LastedEditorId",
                table: "RoomMessage",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_RoomRef",
                table: "RoomMessage",
                column: "RoomRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessage_TenantRef",
                table: "RoomMessage",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_AssignedToId",
                table: "RoomMessageState",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Created",
                table: "RoomMessageState",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Created_Id",
                table: "RoomMessageState",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Created_Key",
                table: "RoomMessageState",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_CreatorId",
                table: "RoomMessageState",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Id",
                table: "RoomMessageState",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Key",
                table: "RoomMessageState",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_LastUpdated",
                table: "RoomMessageState",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_MessageRef",
                table: "RoomMessageState",
                column: "MessageRef");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_Meta_LastedEditorId",
                table: "RoomMessageState",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomMessageState_TenantRef",
                table: "RoomMessageState",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_AssignedToId",
                table: "TaggedUser",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Created",
                table: "TaggedUser",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Created_Id",
                table: "TaggedUser",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Created_Key",
                table: "TaggedUser",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_CreatorId",
                table: "TaggedUser",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Id",
                table: "TaggedUser",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Key",
                table: "TaggedUser",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_LastUpdated",
                table: "TaggedUser",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_Meta_LastedEditorId",
                table: "TaggedUser",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_ModelType_ModelId",
                table: "TaggedUser",
                columns: new[] { "ModelType", "ModelId" });

            migrationBuilder.CreateIndex(
                name: "IX_TaggedUser_TenantRef",
                table: "TaggedUser",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_AssignedToId",
                table: "TaskList",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Created",
                table: "TaskList",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Created_Id",
                table: "TaskList",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Created_Key",
                table: "TaskList",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_CreatorId",
                table: "TaskList",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Id",
                table: "TaskList",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Key",
                table: "TaskList",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_LastUpdated",
                table: "TaskList",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_Meta_LastedEditorId",
                table: "TaskList",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_TenantRef",
                table: "TaskList",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_AssignedToId",
                table: "TaskListItem",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_CompletedById",
                table: "TaskListItem",
                column: "CompletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Created",
                table: "TaskListItem",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Created_Id",
                table: "TaskListItem",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Created_Key",
                table: "TaskListItem",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_CreatorId",
                table: "TaskListItem",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_DeletedById",
                table: "TaskListItem",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_DependsOnRef",
                table: "TaskListItem",
                column: "DependsOnRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_GroupRef",
                table: "TaskListItem",
                column: "GroupRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Id",
                table: "TaskListItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Key",
                table: "TaskListItem",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_LastUpdated",
                table: "TaskListItem",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_ListRef",
                table: "TaskListItem",
                column: "ListRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_Meta_LastedEditorId",
                table: "TaskListItem",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_OrgRef",
                table: "TaskListItem",
                column: "OrgRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListItem_TenantRef",
                table: "TaskListItem",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_AssignedToId",
                table: "TaskListMember",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Created",
                table: "TaskListMember",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Created_Id",
                table: "TaskListMember",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Created_Key",
                table: "TaskListMember",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_CreatorId",
                table: "TaskListMember",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Id",
                table: "TaskListMember",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Key",
                table: "TaskListMember",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_LastUpdated",
                table: "TaskListMember",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_ListRef",
                table: "TaskListMember",
                column: "ListRef");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_Meta_LastedEditorId",
                table: "TaskListMember",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskListMember_TenantRef",
                table: "TaskListMember",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_AssignedToId",
                table: "Tenant",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_CreatorId",
                table: "Tenant",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenant_Meta_LastedEditorId",
                table: "Tenant",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_AssignedToId",
                table: "TestChild",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Created",
                table: "TestChild",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Created_Id",
                table: "TestChild",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Created_Key",
                table: "TestChild",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_CreatorId",
                table: "TestChild",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Id",
                table: "TestChild",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Key",
                table: "TestChild",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_LastUpdated",
                table: "TestChild",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_LevelAboveRef",
                table: "TestChild",
                column: "LevelAboveRef");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_Meta_LastedEditorId",
                table: "TestChild",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TestChild_TenantRef",
                table: "TestChild",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_AssignedToId",
                table: "TestEntity",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Created",
                table: "TestEntity",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Created_Id",
                table: "TestEntity",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Created_Key",
                table: "TestEntity",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_CreatorId",
                table: "TestEntity",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_GeoLocation_Latitude",
                table: "TestEntity",
                column: "GeoLocation_Latitude");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_GeoLocation_Latitude_GeoLocation_Longitude",
                table: "TestEntity",
                columns: new[] { "GeoLocation_Latitude", "GeoLocation_Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_GeoLocation_Longitude",
                table: "TestEntity",
                column: "GeoLocation_Longitude");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Id",
                table: "TestEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Key",
                table: "TestEntity",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_LastUpdated",
                table: "TestEntity",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_Meta_LastedEditorId",
                table: "TestEntity",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_OrganisationRef",
                table: "TestEntity",
                column: "OrganisationRef");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_ParentRef",
                table: "TestEntity",
                column: "ParentRef");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_TenantRef",
                table: "TestEntity",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_TestEntity_TestDicRef",
                table: "TestEntity",
                column: "TestDicRef");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_AssignedToId",
                table: "TodaysTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Created",
                table: "TodaysTasks",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Created_Id",
                table: "TodaysTasks",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Created_Key",
                table: "TodaysTasks",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_CreatorId",
                table: "TodaysTasks",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Id",
                table: "TodaysTasks",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Key",
                table: "TodaysTasks",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_LastUpdated",
                table: "TodaysTasks",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_Meta_LastedEditorId",
                table: "TodaysTasks",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_TodaysTasks_TenantRef",
                table: "TodaysTasks",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_AssignedToId",
                table: "UserFeed",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Created",
                table: "UserFeed",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Created_Id",
                table: "UserFeed",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Created_Key",
                table: "UserFeed",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_CreatorId",
                table: "UserFeed",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Id",
                table: "UserFeed",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Key",
                table: "UserFeed",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_LastUpdated",
                table: "UserFeed",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_Meta_LastedEditorId",
                table: "UserFeed",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFeed_TenantRef",
                table: "UserFeed",
                column: "TenantRef");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_AssignedToId",
                table: "UserGroup",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Created",
                table: "UserGroup",
                column: "Created");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Created_Id",
                table: "UserGroup",
                columns: new[] { "Created", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Created_Key",
                table: "UserGroup",
                columns: new[] { "Created", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Created_RoleKey",
                table: "UserGroup",
                columns: new[] { "Created", "RoleKey" });

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_CreatorId",
                table: "UserGroup",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Id",
                table: "UserGroup",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Key",
                table: "UserGroup",
                column: "Key");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_LastUpdated",
                table: "UserGroup",
                column: "LastUpdated");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_Meta_LastedEditorId",
                table: "UserGroup",
                column: "Meta_LastedEditorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_RoleKey",
                table: "UserGroup",
                column: "RoleKey");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroup_TenantRef",
                table: "UserGroup",
                column: "TenantRef");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tenant_AspNetUsers_AssignedToId",
                table: "Tenant",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tenant_AspNetUsers_CreatorId",
                table: "Tenant",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tenant_AspNetUsers_Meta_LastedEditorId",
                table: "Tenant",
                column: "Meta_LastedEditorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalReference_AspNetUsers_AssignedToId",
                table: "AdditionalReference",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalReference_AspNetUsers_CreatorId",
                table: "AdditionalReference",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionalReference_AspNetUsers_Meta_LastedEditorId",
                table: "AdditionalReference",
                column: "Meta_LastedEditorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalGroup_AspNetUsers_AssignedToId",
                table: "ApprovalGroup",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalGroup_AspNetUsers_CreatorId",
                table: "ApprovalGroup",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalGroup_AspNetUsers_Meta_LastedEditorId",
                table: "ApprovalGroup",
                column: "Meta_LastedEditorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalCondition_AspNetUsers_AssignedToId",
                table: "ApprovalCondition",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalCondition_AspNetUsers_CreatorId",
                table: "ApprovalCondition",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalCondition_AspNetUsers_Meta_LastedEditorId",
                table: "ApprovalCondition",
                column: "Meta_LastedEditorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalUser_AspNetUsers_ApproverId",
                table: "ApprovalUser",
                column: "ApproverId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalUser_AspNetUsers_AssignedToId",
                table: "ApprovalUser",
                column: "AssignedToId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalUser_AspNetUsers_CreatorId",
                table: "ApprovalUser",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalUser_AspNetUsers_Meta_LastedEditorId",
                table: "ApprovalUser",
                column: "Meta_LastedEditorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organisation_OrgRef",
                table: "AspNetUsers",
                column: "OrgRef",
                principalTable: "Organisation",
                principalColumn: "Ref");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organisation_OrgRef",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Tenant_AspNetUsers_AssignedToId",
                table: "Tenant");

            migrationBuilder.DropForeignKey(
                name: "FK_Tenant_AspNetUsers_CreatorId",
                table: "Tenant");

            migrationBuilder.DropForeignKey(
                name: "FK_Tenant_AspNetUsers_Meta_LastedEditorId",
                table: "Tenant");

            migrationBuilder.DropTable(
                name: "AdditionalReference");

            migrationBuilder.DropTable(
                name: "ApprovalCondition");

            migrationBuilder.DropTable(
                name: "ApprovalUser");

            migrationBuilder.DropTable(
                name: "ApprovalUserGroup");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Attachment");

            migrationBuilder.DropTable(
                name: "AuditLog");

            migrationBuilder.DropTable(
                name: "Bookmark");

            migrationBuilder.DropTable(
                name: "CommunicationLog");

            migrationBuilder.DropTable(
                name: "CustomDashboard");

            migrationBuilder.DropTable(
                name: "DataStoreValue");

            migrationBuilder.DropTable(
                name: "DictionaryItemLinkItem");

            migrationBuilder.DropTable(
                name: "DisplayOrderItem");

            migrationBuilder.DropTable(
                name: "DynamicEntityProperty");

            migrationBuilder.DropTable(
                name: "EntityAutomationAction");

            migrationBuilder.DropTable(
                name: "EntityAutomationCondition");

            migrationBuilder.DropTable(
                name: "EntityAutomationLog");

            migrationBuilder.DropTable(
                name: "ImageAttachment");

            migrationBuilder.DropTable(
                name: "Like");

            migrationBuilder.DropTable(
                name: "MobileApp");

            migrationBuilder.DropTable(
                name: "MobileDevice");

            migrationBuilder.DropTable(
                name: "Note");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "NotificationPreference");

            migrationBuilder.DropTable(
                name: "ProcessLog");

            migrationBuilder.DropTable(
                name: "QueryDumps");

            migrationBuilder.DropTable(
                name: "Rating");

            migrationBuilder.DropTable(
                name: "Reminder");

            migrationBuilder.DropTable(
                name: "RoomMember");

            migrationBuilder.DropTable(
                name: "RoomMessageState");

            migrationBuilder.DropTable(
                name: "TaggedUser");

            migrationBuilder.DropTable(
                name: "TaskListItem");

            migrationBuilder.DropTable(
                name: "TaskListMember");

            migrationBuilder.DropTable(
                name: "TestChild");

            migrationBuilder.DropTable(
                name: "TodaysTasks");

            migrationBuilder.DropTable(
                name: "UserFeed");

            migrationBuilder.DropTable(
                name: "ApprovalGroup");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "DataStoreEntity");

            migrationBuilder.DropTable(
                name: "DictionaryMultiItemLinkContainer");

            migrationBuilder.DropTable(
                name: "DynamicEntity");

            migrationBuilder.DropTable(
                name: "DynamicPropertyDefinition");

            migrationBuilder.DropTable(
                name: "EntityAutomationTrigger");

            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropTable(
                name: "RoomMessage");

            migrationBuilder.DropTable(
                name: "UserGroup");

            migrationBuilder.DropTable(
                name: "TaskList");

            migrationBuilder.DropTable(
                name: "TestEntity");

            migrationBuilder.DropTable(
                name: "DynamicSectionDefinition");

            migrationBuilder.DropTable(
                name: "EntityAutomation");

            migrationBuilder.DropTable(
                name: "Room");

            migrationBuilder.DropTable(
                name: "DictionaryItem");

            migrationBuilder.DropTable(
                name: "DynamicDefinition");

            migrationBuilder.DropTable(
                name: "Dictionary");

            migrationBuilder.DropTable(
                name: "DynamicApp");

            migrationBuilder.DropTable(
                name: "Organisation");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Tenant");
        }
    }
}
