using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Syllabus.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSyllabusModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [Users] SET [Role] = CASE [Role] " +
                "WHEN 'Student' THEN '0' WHEN 'Teacher' THEN '1' " +
                "WHEN 'Admin' THEN '2' WHEN 'Administrator' THEN '2' ELSE '0' END");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.CreateTable(
                name: "FieldsOfStudy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldsOfStudy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NamePl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Syllabuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    FieldOfStudyId = table.Column<int>(type: "int", nullable: false),
                    OrganizationalUnit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TeachingLanguage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DegreeLevel = table.Column<int>(type: "int", nullable: false),
                    StudyProfile = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Semester = table.Column<int>(type: "int", nullable: false),
                    EctsCredits = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    IsElective = table.Column<bool>(type: "bit", nullable: false),
                    InstructorsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Objectives = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Prerequisites = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeachingMethods = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssessmentRules = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BasicLiterature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdditionalLiterature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    UpdatedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Syllabuses", x => x.Id);
                    table.CheckConstraint("CK_Syllabuses_DegreeLevel", "[DegreeLevel] IN (0, 1, 2)");
                    table.CheckConstraint("CK_Syllabuses_EctsCredits", "[EctsCredits] >= 0");
                    table.CheckConstraint("CK_Syllabuses_Semester", "[Semester] > 0");
                    table.CheckConstraint("CK_Syllabuses_Status", "[Status] IN (0, 1, 2)");
                    table.CheckConstraint("CK_Syllabuses_StudyProfile", "[StudyProfile] IN (0, 1)");
                    table.ForeignKey(
                        name: "FK_Syllabuses_FieldsOfStudy_FieldOfStudyId",
                        column: x => x.FieldOfStudyId,
                        principalTable: "FieldsOfStudy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Syllabuses_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Syllabuses_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Syllabuses_Users_UpdatedByUserId",
                        column: x => x.UpdatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "LearningOutcomes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SyllabusId = table.Column<int>(type: "int", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramOutcomeCodes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VerificationMethod = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LearningOutcomes", x => x.Id);
                    table.CheckConstraint("CK_LearningOutcomes_Category", "[Category] IN (0, 1, 2)");
                    table.ForeignKey(
                        name: "FK_LearningOutcomes_Syllabuses_SyllabusId",
                        column: x => x.SyllabusId,
                        principalTable: "Syllabuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SyllabusClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SyllabusId = table.Column<int>(type: "int", nullable: false),
                    ClassType = table.Column<int>(type: "int", nullable: false),
                    StudyMode = table.Column<int>(type: "int", nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: false),
                    Topics = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyllabusClasses", x => x.Id);
                    table.CheckConstraint("CK_SyllabusClasses_ClassType", "[ClassType] IN (0, 1, 2, 3, 4, 5, 6)");
                    table.CheckConstraint("CK_SyllabusClasses_Hours", "[Hours] > 0");
                    table.CheckConstraint("CK_SyllabusClasses_StudyMode", "[StudyMode] IN (0, 1)");
                    table.ForeignKey(
                        name: "FK_SyllabusClasses_Syllabuses_SyllabusId",
                        column: x => x.SyllabusId,
                        principalTable: "Syllabuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SyllabusWorkloads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SyllabusId = table.Column<int>(type: "int", nullable: false),
                    StudyMode = table.Column<int>(type: "int", nullable: false),
                    Activity = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyllabusWorkloads", x => x.Id);
                    table.CheckConstraint("CK_SyllabusWorkloads_Hours", "[Hours] > 0");
                    table.CheckConstraint("CK_SyllabusWorkloads_StudyMode", "[StudyMode] IN (0, 1)");
                    table.ForeignKey(
                        name: "FK_SyllabusWorkloads_Syllabuses_SyllabusId",
                        column: x => x.SyllabusId,
                        principalTable: "Syllabuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_Role",
                table: "Users",
                sql: "[Role] IN (0, 1, 2)");

            migrationBuilder.CreateIndex(
                name: "IX_FieldsOfStudy_Name",
                table: "FieldsOfStudy",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LearningOutcomes_SyllabusId_Symbol",
                table: "LearningOutcomes",
                columns: new[] { "SyllabusId", "Symbol" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_Code",
                table: "Subjects",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SyllabusClasses_SyllabusId_ClassType_StudyMode",
                table: "SyllabusClasses",
                columns: new[] { "SyllabusId", "ClassType", "StudyMode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Syllabuses_CreatedByUserId",
                table: "Syllabuses",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Syllabuses_FieldOfStudyId",
                table: "Syllabuses",
                column: "FieldOfStudyId");

            migrationBuilder.CreateIndex(
                name: "IX_Syllabuses_SubjectId_FieldOfStudyId_DegreeLevel_StudyProfile_AcademicYear_Semester",
                table: "Syllabuses",
                columns: new[] { "SubjectId", "FieldOfStudyId", "DegreeLevel", "StudyProfile", "AcademicYear", "Semester" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Syllabuses_UpdatedByUserId",
                table: "Syllabuses",
                column: "UpdatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SyllabusWorkloads_SyllabusId_StudyMode_Activity",
                table: "SyllabusWorkloads",
                columns: new[] { "SyllabusId", "StudyMode", "Activity" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LearningOutcomes");

            migrationBuilder.DropTable(
                name: "SyllabusClasses");

            migrationBuilder.DropTable(
                name: "SyllabusWorkloads");

            migrationBuilder.DropTable(
                name: "Syllabuses");

            migrationBuilder.DropTable(
                name: "FieldsOfStudy");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_Role",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(
                "UPDATE [Users] SET [Role] = CASE [Role] " +
                "WHEN '0' THEN 'Student' WHEN '1' THEN 'Teacher' " +
                "WHEN '2' THEN 'Administrator' ELSE 'Student' END");
        }
    }
}
