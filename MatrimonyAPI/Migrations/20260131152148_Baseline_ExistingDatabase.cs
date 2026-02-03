using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MatrimonyAPI.Migrations
{
    /// <inheritdoc />
    public partial class Baseline_ExistingDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FamilyInfo",
                columns: table => new
                {
                    FamilyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    FatherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherHometown = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherProfession = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherHometown = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherProfession = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CurrentHometown = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LanguagesKnown = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FamilyValue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FamilyStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyInfo", x => x.FamilyID);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                });

            migrationBuilder.CreateTable(
                name: "Registers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caste = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherCaste = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Verifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AadhaarNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeclarationAccepted = table.Column<bool>(type: "bit", nullable: false),
                    VerificationStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sibling",
                columns: table => new
                {
                    SiblingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FamilyID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sibling", x => x.SiblingID);
                    table.ForeignKey(
                        name: "FK_Sibling_FamilyInfo_FamilyID",
                        column: x => x.FamilyID,
                        principalTable: "FamilyInfo",
                        principalColumn: "FamilyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AstrologyInfo",
                columns: table => new
                {
                    AstrologyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Raasi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Nakshatra = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeOfBirth = table.Column<TimeSpan>(type: "time", nullable: true),
                    PlaceOfBirth = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AstrologyInfo", x => x.AstrologyID);
                    table.ForeignKey(
                        name: "FK_AstrologyInfo_Registers_UserID",
                        column: x => x.UserID,
                        principalTable: "Registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationCareer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    EducationLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalExperience = table.Column<int>(type: "int", nullable: true),
                    RelevantExperience = table.Column<int>(type: "int", nullable: true),
                    AnnualIncome = table.Column<int>(type: "int", nullable: true),
                    JobLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KeyDesignation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationCareer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationCareer_Registers_UserId",
                        column: x => x.UserId,
                        principalTable: "Registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expectations",
                columns: table => new
                {
                    ExpectationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    AgeFrom = table.Column<int>(type: "int", nullable: true),
                    AgeTo = table.Column<int>(type: "int", nullable: true),
                    SalaryFrom = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    SalaryTo = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExpectedLanguages = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Regions = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Professions = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Castes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HeightFrom = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    HeightTo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Opinion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expectations", x => x.ExpectationID);
                    table.ForeignKey(
                        name: "FK_Expectations_Registers_UserID",
                        column: x => x.UserID,
                        principalTable: "Registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LifestyleInfo",
                columns: table => new
                {
                    LifestyleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Height = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Weight = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Diet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Complexion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Physique = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Disability = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Smoke = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Drink = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LifestyleInfo", x => x.LifestyleID);
                    table.ForeignKey(
                        name: "FK_LifestyleInfo_Registers_UserID",
                        column: x => x.UserID,
                        principalTable: "Registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UploadPhotos",
                columns: table => new
                {
                    PhotoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsProfilePhoto = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadPhotos", x => x.PhotoId);
                    table.ForeignKey(
                        name: "FK_UploadPhotos_Registers_UserID",
                        column: x => x.UserID,
                        principalTable: "Registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AstrologyInfo_UserID",
                table: "AstrologyInfo",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_EducationCareer_UserId",
                table: "EducationCareer",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Expectations_UserID",
                table: "Expectations",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_LifestyleInfo_UserID",
                table: "LifestyleInfo",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Sibling_FamilyID",
                table: "Sibling",
                column: "FamilyID");

            migrationBuilder.CreateIndex(
                name: "IX_UploadPhotos_UserID",
                table: "UploadPhotos",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AstrologyInfo");

            migrationBuilder.DropTable(
                name: "EducationCareer");

            migrationBuilder.DropTable(
                name: "Expectations");

            migrationBuilder.DropTable(
                name: "LifestyleInfo");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Sibling");

            migrationBuilder.DropTable(
                name: "UploadPhotos");

            migrationBuilder.DropTable(
                name: "Verifications");

            migrationBuilder.DropTable(
                name: "FamilyInfo");

            migrationBuilder.DropTable(
                name: "Registers");
        }
    }
}
