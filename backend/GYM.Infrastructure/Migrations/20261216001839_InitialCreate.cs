using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GYM.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261216001839_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Gyms",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Gyms", x => x.Id);
                table.CheckConstraint("CK_Gyms_Name", "\"Name\" IS NULL OR (length(btrim(\"Name\")) >= 2 AND length(\"Name\") <= 150)");
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
                table.CheckConstraint("CK_Roles_Description", "\"Description\" IS NULL OR length(btrim(\"Description\")) > 0");
                table.CheckConstraint("CK_Roles_Name", "length(btrim(\"Name\")) >= 2");
            });

        migrationBuilder.CreateTable(
            name: "Exercises",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GymId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                MuscleGroup = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Instructions = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                VideoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Exercises", x => x.Id);
                table.CheckConstraint("CK_Exercises_MuscleGroup", "length(btrim(\"MuscleGroup\")) > 0");
                table.CheckConstraint("CK_Exercises_Name", "length(btrim(\"Name\")) > 0");
                table.ForeignKey(
                    name: "FK_Exercises_Gyms_GymId",
                    column: x => x.GymId,
                    principalTable: "Gyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MembershipPlans",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GymId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                DurationInDays = table.Column<int>(type: "integer", nullable: false),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MembershipPlans", x => x.Id);
                table.CheckConstraint("CK_MembershipPlans_Description", "\"Description\" IS NULL OR length(btrim(\"Description\")) > 0");
                table.CheckConstraint("CK_MembershipPlans_DurationInDays", "\"DurationInDays\" > 0");
                table.CheckConstraint("CK_MembershipPlans_Name", "length(btrim(\"Name\")) > 0");
                table.CheckConstraint("CK_MembershipPlans_Price", "\"Price\" > 0");
                table.ForeignKey(
                    name: "FK_MembershipPlans_Gyms_GymId",
                    column: x => x.GymId,
                    principalTable: "Gyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "People",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GymId = table.Column<int>(type: "integer", nullable: false),
                FullName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                Gender = table.Column<byte>(type: "smallint", nullable: false),
                Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_People", x => x.Id);
                table.CheckConstraint("CK_People_Address", "\"Address\" IS NULL OR length(btrim(\"Address\")) > 0");
                table.CheckConstraint("CK_People_Email", "\"Email\" IS NULL OR length(btrim(\"Email\")) > 0");
                table.CheckConstraint("CK_People_FullName", "length(btrim(\"FullName\")) >= 2");
                table.CheckConstraint("CK_People_Gender", "\"Gender\" IN (0, 1)");
                table.CheckConstraint("CK_People_Phone", "length(\"Phone\") >= 7");
                table.ForeignKey(
                    name: "FK_People_Gyms_GymId",
                    column: x => x.GymId,
                    principalTable: "Gyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Trainers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PersonId = table.Column<int>(type: "integer", nullable: false),
                Specialization = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Trainers", x => x.Id);
                table.CheckConstraint("CK_Trainers_Notes", "\"Notes\" IS NULL OR length(btrim(\"Notes\")) > 0");
                table.CheckConstraint("CK_Trainers_Specialization", "\"Specialization\" IS NULL OR length(btrim(\"Specialization\")) > 0");
                table.ForeignKey(
                    name: "FK_Trainers_People_PersonId",
                    column: x => x.PersonId,
                    principalTable: "People",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PersonId = table.Column<int>(type: "integer", nullable: false),
                Username = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                RoleId = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.CheckConstraint("CK_Users_PasswordHash", "length(btrim(\"PasswordHash\")) > 0");
                table.CheckConstraint("CK_Users_Username", "length(btrim(\"Username\")) >= 3");
                table.ForeignKey(
                    name: "FK_Users_People_PersonId",
                    column: x => x.PersonId,
                    principalTable: "People",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Users_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Members",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PersonId = table.Column<int>(type: "integer", nullable: false),
                TrainerId = table.Column<int>(type: "integer", nullable: true),
                EmergencyContactName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                EmergencyContactPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                JoinDate = table.Column<DateOnly>(type: "date", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Members", x => x.Id);
                table.CheckConstraint("CK_Members_EmergencyContactName", "\"EmergencyContactName\" IS NULL OR length(btrim(\"EmergencyContactName\")) > 0");
                table.CheckConstraint("CK_Members_EmergencyContactPhone", "\"EmergencyContactPhone\" IS NULL OR length(btrim(\"EmergencyContactPhone\")) > 0");
                table.CheckConstraint("CK_Members_Notes", "\"Notes\" IS NULL OR length(btrim(\"Notes\")) > 0");
                table.ForeignKey(
                    name: "FK_Members_People_PersonId",
                    column: x => x.PersonId,
                    principalTable: "People",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Members_Trainers_TrainerId",
                    column: x => x.TrainerId,
                    principalTable: "Trainers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: false),
                TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ReplacedByTokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Version = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                table.CheckConstraint("CK_RefreshTokens_ReplacedByTokenHash", "\"ReplacedByTokenHash\" IS NULL OR length(btrim(\"ReplacedByTokenHash\")) > 0");
                table.CheckConstraint("CK_RefreshTokens_TokenHash", "length(btrim(\"TokenHash\")) > 0");
                table.ForeignKey(
                    name: "FK_RefreshTokens_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Attendances",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                MemberId = table.Column<int>(type: "integer", nullable: false),
                CheckIn = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CheckOut = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Attendances", x => x.Id);
                table.CheckConstraint("CK_Attendances_CheckOut_CheckIn", "\"CheckOut\" IS NULL OR \"CheckOut\" > \"CheckIn\"");
                table.ForeignKey(
                    name: "FK_Attendances_Members_MemberId",
                    column: x => x.MemberId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Subscriptions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                MemberId = table.Column<int>(type: "integer", nullable: false),
                MembershipPlanId = table.Column<int>(type: "integer", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Status = table.Column<byte>(type: "smallint", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subscriptions", x => x.Id);
                table.CheckConstraint("CK_Subscriptions_EndDate_StartDate", "\"EndDate\" > \"StartDate\"");
                table.CheckConstraint("CK_Subscriptions_Price", "\"Price\" > 0");
                table.CheckConstraint("CK_Subscriptions_Status", "\"Status\" IN (0, 1, 2)");
                table.ForeignKey(
                    name: "FK_Subscriptions_Members_MemberId",
                    column: x => x.MemberId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Subscriptions_MembershipPlans_MembershipPlanId",
                    column: x => x.MembershipPlanId,
                    principalTable: "MembershipPlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WorkoutPlans",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GymId = table.Column<int>(type: "integer", nullable: false),
                MemberId = table.Column<int>(type: "integer", nullable: false),
                TrainerId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkoutPlans", x => x.Id);
                table.CheckConstraint("CK_WorkoutPlans_EndDate_StartDate", "\"EndDate\" IS NULL OR \"EndDate\" > \"StartDate\"");
                table.CheckConstraint("CK_WorkoutPlans_Name", "length(btrim(\"Name\")) > 0");
                table.ForeignKey(
                    name: "FK_WorkoutPlans_Gyms_GymId",
                    column: x => x.GymId,
                    principalTable: "Gyms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkoutPlans_Members_MemberId",
                    column: x => x.MemberId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkoutPlans_Trainers_TrainerId",
                    column: x => x.TrainerId,
                    principalTable: "Trainers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SubscriptionId = table.Column<int>(type: "integer", nullable: false),
                Amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                PaymentMethod = table.Column<byte>(type: "smallint", nullable: false),
                PaymentDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.Id);
                table.CheckConstraint("CK_Payments_Amount", "\"Amount\" > 0");
                table.CheckConstraint("CK_Payments_Notes", "\"Notes\" IS NULL OR length(btrim(\"Notes\")) > 0");
                table.CheckConstraint("CK_Payments_PaymentMethod", "\"PaymentMethod\" IN (0, 1, 2)");
                table.ForeignKey(
                    name: "FK_Payments_Subscriptions_SubscriptionId",
                    column: x => x.SubscriptionId,
                    principalTable: "Subscriptions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WorkoutPlanExercises",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                WorkoutPlanId = table.Column<int>(type: "integer", nullable: false),
                ExerciseId = table.Column<int>(type: "integer", nullable: false),
                Sets = table.Column<byte>(type: "smallint", nullable: false),
                Reps = table.Column<byte>(type: "smallint", nullable: true),
                Weight = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                RestSeconds = table.Column<short>(type: "smallint", nullable: true),
                DisplayOrder = table.Column<byte>(type: "smallint", nullable: false),
                Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkoutPlanExercises", x => x.Id);
                table.CheckConstraint("CK_WorkoutPlanExercises_Notes", "\"Notes\" IS NULL OR length(btrim(\"Notes\")) > 0");
                table.CheckConstraint("CK_WorkoutPlanExercises_Reps", "\"Reps\" IS NULL OR \"Reps\" > 0");
                table.CheckConstraint("CK_WorkoutPlanExercises_RestSeconds", "\"RestSeconds\" IS NULL OR \"RestSeconds\" >= 0");
                table.CheckConstraint("CK_WorkoutPlanExercises_Sets", "\"Sets\" > 0");
                table.CheckConstraint("CK_WorkoutPlanExercises_Weight", "\"Weight\" IS NULL OR \"Weight\" >= 0");
                table.ForeignKey(
                    name: "FK_WorkoutPlanExercises_Exercises_ExerciseId",
                    column: x => x.ExerciseId,
                    principalTable: "Exercises",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkoutPlanExercises_WorkoutPlans_WorkoutPlanId",
                    column: x => x.WorkoutPlanId,
                    principalTable: "WorkoutPlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Roles",
            columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
            values: new object[,]
            {
                { 1, new DateTimeOffset(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Administrator role with full access", "Admin", null },
                { 2, new DateTimeOffset(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Trainer role with training responsibilities", "Trainer", null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_CheckIn",
            table: "Attendances",
            column: "CheckIn");

        migrationBuilder.CreateIndex(
            name: "IX_Attendances_MemberId_CheckIn",
            table: "Attendances",
            columns: new[] { "MemberId", "CheckIn" });

        migrationBuilder.CreateIndex(
            name: "UX_Attendances_MemberId_CheckOut_Open",
            table: "Attendances",
            column: "MemberId",
            unique: true,
            filter: "\"CheckOut\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Exercises_GymId_IsActive",
            table: "Exercises",
            columns: new[] { "GymId", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "UX_Exercises_GymId_Name",
            table: "Exercises",
            columns: new[] { "GymId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Gyms_Name",
            table: "Gyms",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_Members_TrainerId",
            table: "Members",
            column: "TrainerId",
            filter: "\"TrainerId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "UX_Members_PersonId",
            table: "Members",
            column: "PersonId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MembershipPlans_GymId_IsActive",
            table: "MembershipPlans",
            columns: new[] { "GymId", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "UX_MembershipPlans_GymId_Name",
            table: "MembershipPlans",
            columns: new[] { "GymId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_PaymentDate",
            table: "Payments",
            column: "PaymentDate");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_SubscriptionId",
            table: "Payments",
            column: "SubscriptionId");

        migrationBuilder.CreateIndex(
            name: "UX_People_Email",
            table: "People",
            column: "Email",
            unique: true,
            filter: "\"Email\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "UX_People_GymId_Phone",
            table: "People",
            columns: new[] { "GymId", "Phone" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_UserId_IsRevoked",
            table: "RefreshTokens",
            columns: new[] { "UserId", "IsRevoked" });

        migrationBuilder.CreateIndex(
            name: "UX_RefreshTokens_TokenHash",
            table: "RefreshTokens",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_Roles_Name",
            table: "Roles",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Subscriptions_MemberId_Status_StartDate_EndDate",
            table: "Subscriptions",
            columns: new[] { "MemberId", "Status", "StartDate", "EndDate" });

        migrationBuilder.CreateIndex(
            name: "IX_Subscriptions_MembershipPlanId",
            table: "Subscriptions",
            column: "MembershipPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_Subscriptions_Status",
            table: "Subscriptions",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "UX_Trainers_PersonId",
            table: "Trainers",
            column: "PersonId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_RoleId",
            table: "Users",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "UX_Users_PersonId",
            table: "Users",
            column: "PersonId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkoutPlanExercises_ExerciseId",
            table: "WorkoutPlanExercises",
            column: "ExerciseId");

        migrationBuilder.CreateIndex(
            name: "UX_WorkoutPlanExercises_WorkoutPlanId_ExerciseId",
            table: "WorkoutPlanExercises",
            columns: new[] { "WorkoutPlanId", "ExerciseId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkoutPlans_GymId",
            table: "WorkoutPlans",
            column: "GymId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkoutPlans_MemberId",
            table: "WorkoutPlans",
            column: "MemberId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkoutPlans_TrainerId",
            table: "WorkoutPlans",
            column: "TrainerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Attendances");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "RefreshTokens");

        migrationBuilder.DropTable(
            name: "WorkoutPlanExercises");

        migrationBuilder.DropTable(
            name: "Subscriptions");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Exercises");

        migrationBuilder.DropTable(
            name: "WorkoutPlans");

        migrationBuilder.DropTable(
            name: "MembershipPlans");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Members");

        migrationBuilder.DropTable(
            name: "Trainers");

        migrationBuilder.DropTable(
            name: "People");

        migrationBuilder.DropTable(
            name: "Gyms");
    }
}
