using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AerationSterilize.Persistence.Migrations;

/// <inheritdoc />
public partial class initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Actions",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Actions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AerationColumn",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ColumnName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Status = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AerationColumn", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppRoles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                RoleCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DayOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDirector = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                IsHeadOfDepartment = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                IsReceipient = table.Column<int>(type: "int", nullable: false, defaultValue: -1),
                UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Batch",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QRCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SterilizeDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                BatchNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Status = table.Column<int>(type: "int", nullable: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Batch", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DataAmiQ411",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                ProductInformation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DrawingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CatalogCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Destination = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ChamberA = table.Column<int>(type: "int", nullable: true),
                ChamberB = table.Column<int>(type: "int", nullable: true),
                ChamberC = table.Column<int>(type: "int", nullable: true),
                ChamberD = table.Column<int>(type: "int", nullable: true),
                Status = table.Column<bool>(type: "bit", nullable: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataAmiQ411", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DataPlan",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PONo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                TT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                MaterialTypeC = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                PldOrd = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Material = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ItemCodeTypeC = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                ItemCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                DrawingListNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                ItemName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                InternalLot = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Phase = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                ExternalLot1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Qty = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                QtyInput = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                KeepAeration = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                QATest = table.Column<int>(type: "int", nullable: true),
                Destination = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Label = table.Column<DateTime>(type: "datetime2", nullable: true),
                Bioburden = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Seal = table.Column<DateTime>(type: "datetime2", nullable: true),
                Ster = table.Column<DateTime>(type: "datetime2", nullable: true),
                ME = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                BOXING = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                TestEndotoxin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                TestParticle = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                LabelData = table.Column<double>(type: "float", nullable: true),
                SealData = table.Column<double>(type: "float", nullable: true),
                BoxingData = table.Column<double>(type: "float", nullable: true),
                ETD = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<bool>(type: "bit", nullable: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataPlan", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Functions",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Url = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ParrentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: true),
                CssClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Functions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "LogHistories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BatchId = table.Column<int>(type: "int", nullable: true),
                BatchItemId = table.Column<int>(type: "int", nullable: true),
                Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LogHistories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AerationPosition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PositionCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Status = table.Column<int>(type: "int", nullable: true),
                AerationColumnId = table.Column<int>(type: "int", nullable: false),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AerationPosition", x => x.Id);
                table.ForeignKey(
                    name: "FK_AerationPosition_AerationColumn_AerationColumnId",
                    column: x => x.AerationColumnId,
                    principalTable: "AerationColumn",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppRoleClaims",
            columns: table => new
            {
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Id = table.Column<int>(type: "int", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppRoleClaims", x => x.RoleId);
                table.ForeignKey(
                    name: "FK_AppRoleClaims_AppRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AppRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppUserClaims",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Id = table.Column<int>(type: "int", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUserClaims", x => x.UserId);
                table.ForeignKey(
                    name: "FK_AppUserClaims_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppUserLogins",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUserLogins", x => x.UserId);
                table.ForeignKey(
                    name: "FK_AppUserLogins_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppUserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUserRoles", x => new { x.RoleId, x.UserId });
                table.ForeignKey(
                    name: "FK_AppUserRoles_AppRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AppRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AppUserRoles_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppUserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUserTokens", x => x.UserId);
                table.ForeignKey(
                    name: "FK_AppUserTokens_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BatchItem",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BatchId = table.Column<int>(type: "int", nullable: false),
                DataPlanId = table.Column<int>(type: "int", nullable: false),
                DataAmiQ411Id = table.Column<int>(type: "int", nullable: true),
                InputAerationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                PlanOutputAerationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ActualOutputAerationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                InputBoxingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                OutputBoxingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                InputPackingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                OutputPackingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BatchItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_BatchItem_Batch_BatchId",
                    column: x => x.BatchId,
                    principalTable: "Batch",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BatchItem_DataAmiQ411_DataAmiQ411Id",
                    column: x => x.DataAmiQ411Id,
                    principalTable: "DataAmiQ411",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_BatchItem_DataPlan_DataPlanId",
                    column: x => x.DataPlanId,
                    principalTable: "DataPlan",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ActionInFunctions",
            columns: table => new
            {
                ActionId = table.Column<string>(type: "nvarchar(50)", nullable: false),
                FunctionId = table.Column<string>(type: "nvarchar(50)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActionInFunctions", x => new { x.ActionId, x.FunctionId });
                table.ForeignKey(
                    name: "FK_ActionInFunctions_Actions_ActionId",
                    column: x => x.ActionId,
                    principalTable: "Actions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ActionInFunctions_Functions_FunctionId",
                    column: x => x.FunctionId,
                    principalTable: "Functions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Permissions",
            columns: table => new
            {
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FunctionId = table.Column<string>(type: "nvarchar(50)", nullable: false),
                ActionId = table.Column<string>(type: "nvarchar(50)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Permissions", x => new { x.RoleId, x.FunctionId, x.ActionId });
                table.ForeignKey(
                    name: "FK_Permissions_Actions_ActionId",
                    column: x => x.ActionId,
                    principalTable: "Actions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Permissions_AppRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AppRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Permissions_Functions_FunctionId",
                    column: x => x.FunctionId,
                    principalTable: "Functions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BatchInAerationPosition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BatchId = table.Column<int>(type: "int", nullable: false),
                AerationPositionId = table.Column<int>(type: "int", nullable: false),
                CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BatchInAerationPosition", x => x.Id);
                table.ForeignKey(
                    name: "FK_BatchInAerationPosition_AerationPosition_AerationPositionId",
                    column: x => x.AerationPositionId,
                    principalTable: "AerationPosition",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BatchInAerationPosition_Batch_BatchId",
                    column: x => x.BatchId,
                    principalTable: "Batch",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ActionInFunctions_FunctionId",
            table: "ActionInFunctions",
            column: "FunctionId");

        migrationBuilder.CreateIndex(
            name: "IX_AerationPosition_AerationColumnId",
            table: "AerationPosition",
            column: "AerationColumnId");

        migrationBuilder.CreateIndex(
            name: "IX_AppUserRoles_UserId",
            table: "AppUserRoles",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_BatchInAerationPosition_AerationPositionId",
            table: "BatchInAerationPosition",
            column: "AerationPositionId");

        migrationBuilder.CreateIndex(
            name: "IX_BatchInAerationPosition_BatchId_AerationPositionId",
            table: "BatchInAerationPosition",
            columns: new[] { "BatchId", "AerationPositionId" });

        migrationBuilder.CreateIndex(
            name: "IX_BatchItem_BatchId",
            table: "BatchItem",
            column: "BatchId");

        migrationBuilder.CreateIndex(
            name: "IX_BatchItem_DataAmiQ411Id",
            table: "BatchItem",
            column: "DataAmiQ411Id");

        migrationBuilder.CreateIndex(
            name: "IX_BatchItem_DataPlanId",
            table: "BatchItem",
            column: "DataPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_Permissions_ActionId",
            table: "Permissions",
            column: "ActionId");

        migrationBuilder.CreateIndex(
            name: "IX_Permissions_FunctionId",
            table: "Permissions",
            column: "FunctionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ActionInFunctions");

        migrationBuilder.DropTable(
            name: "AppRoleClaims");

        migrationBuilder.DropTable(
            name: "AppUserClaims");

        migrationBuilder.DropTable(
            name: "AppUserLogins");

        migrationBuilder.DropTable(
            name: "AppUserRoles");

        migrationBuilder.DropTable(
            name: "AppUserTokens");

        migrationBuilder.DropTable(
            name: "BatchInAerationPosition");

        migrationBuilder.DropTable(
            name: "BatchItem");

        migrationBuilder.DropTable(
            name: "LogHistories");

        migrationBuilder.DropTable(
            name: "Permissions");

        migrationBuilder.DropTable(
            name: "AppUsers");

        migrationBuilder.DropTable(
            name: "AerationPosition");

        migrationBuilder.DropTable(
            name: "Batch");

        migrationBuilder.DropTable(
            name: "DataAmiQ411");

        migrationBuilder.DropTable(
            name: "DataPlan");

        migrationBuilder.DropTable(
            name: "Actions");

        migrationBuilder.DropTable(
            name: "AppRoles");

        migrationBuilder.DropTable(
            name: "Functions");

        migrationBuilder.DropTable(
            name: "AerationColumn");
    }
}
