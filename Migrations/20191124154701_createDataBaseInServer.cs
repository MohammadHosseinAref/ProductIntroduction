using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;

namespace ProductIntroduction.Migrations
{
    public partial class createDataBaseInServer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    PasswordHash = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    SecurityStamp = table.Column<string>(nullable: true),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Sliders",
                columns: table => new
                {
                    ID_SL = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Path_SL = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Sliders", x => x.ID_SL);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_SubjectCategories_",
                columns: table => new
                {
                    ID_Sc = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Action_Sc = table.Column<string>(nullable: true),
                    Controller_Sc = table.Column<string>(nullable: true),
                    Name_Sc = table.Column<string>(nullable: true),
                    Parametr1_Sc = table.Column<string>(nullable: true),
                    Parametr2_Sc = table.Column<string>(nullable: true),
                    Parametr3_Sc = table.Column<string>(nullable: true),
                    Parametr4_Sc = table.Column<string>(nullable: true),
                    isShowMenue = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_SubjectCategories_", x => x.ID_Sc);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true),
                    RoleId = table.Column<string>(nullable: false)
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
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(nullable: false),
                    ProviderKey = table.Column<string>(nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    RoleId = table.Column<string>(nullable: false)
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
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    LoginProvider = table.Column<string>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Menue_",
                columns: table => new
                {
                    ID_Me = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Father_id_Me = table.Column<int>(nullable: true),
                    GrandFather_id_Me = table.Column<int>(nullable: true),
                    ID_Sc = table.Column<int>(nullable: false),
                    Name_Me = table.Column<string>(nullable: false),
                    isShow = table.Column<bool>(nullable: false),
                    isShowMenue = table.Column<bool>(nullable: false),
                    order = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Menue_", x => x.ID_Me);
                    table.ForeignKey(
                        name: "FK_Tbl_Menue__Tbl_Menue__Father_id_Me",
                        column: x => x.Father_id_Me,
                        principalTable: "Tbl_Menue_",
                        principalColumn: "ID_Me",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tbl_Menue__Tbl_Menue__GrandFather_id_Me",
                        column: x => x.GrandFather_id_Me,
                        principalTable: "Tbl_Menue_",
                        principalColumn: "ID_Me",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tbl_Menue__Tbl_SubjectCategories__ID_Sc",
                        column: x => x.ID_Sc,
                        principalTable: "Tbl_SubjectCategories_",
                        principalColumn: "ID_Sc",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Posts_",
                columns: table => new
                {
                    ID_P = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContextFilePath_P = table.Column<string>(nullable: true),
                    Date_P = table.Column<DateTime>(nullable: false),
                    Description_P = table.Column<string>(nullable: true),
                    FilePath_P = table.Column<string>(nullable: true),
                    ID_Me = table.Column<int>(nullable: false),
                    Seen = table.Column<int>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    isFree = table.Column<bool>(nullable: false),
                    isShow = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Posts_", x => x.ID_P);
                    table.ForeignKey(
                        name: "FK_Tbl_Posts__Tbl_Menue__ID_Me",
                        column: x => x.ID_Me,
                        principalTable: "Tbl_Menue_",
                        principalColumn: "ID_Me",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Comments_",
                columns: table => new
                {
                    ID_Co = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Accept = table.Column<bool>(nullable: false),
                    Answer_id = table.Column<int>(nullable: true),
                    Date_Co = table.Column<DateTime>(nullable: false),
                    ID_P = table.Column<int>(nullable: false),
                    Text_Co = table.Column<string>(nullable: true),
                    userId = table.Column<string>(nullable: true),
                    whichWrite = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Comments_", x => x.ID_Co);
                    table.ForeignKey(
                        name: "FK_Tbl_Comments__Tbl_Comments__Answer_id",
                        column: x => x.Answer_id,
                        principalTable: "Tbl_Comments_",
                        principalColumn: "ID_Co",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tbl_Comments__Tbl_Posts__ID_P",
                        column: x => x.ID_P,
                        principalTable: "Tbl_Posts_",
                        principalColumn: "ID_P",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Comments__AspNetUsers_userId",
                        column: x => x.userId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Images_",
                columns: table => new
                {
                    ID_Img = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ID_P = table.Column<int>(nullable: false),
                    Path_Img = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Images_", x => x.ID_Img);
                    table.ForeignKey(
                        name: "FK_Tbl_Images__Tbl_Posts__ID_P",
                        column: x => x.ID_P,
                        principalTable: "Tbl_Posts_",
                        principalColumn: "ID_P",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Likes_",
                columns: table => new
                {
                    ID_li = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ID_P = table.Column<int>(nullable: false),
                    userId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Likes_", x => x.ID_li);
                    table.ForeignKey(
                        name: "FK_Tbl_Likes__Tbl_Posts__ID_P",
                        column: x => x.ID_P,
                        principalTable: "Tbl_Posts_",
                        principalColumn: "ID_P",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Likes__AspNetUsers_userId",
                        column: x => x.userId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Comments__Answer_id",
                table: "Tbl_Comments_",
                column: "Answer_id");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Comments__ID_P",
                table: "Tbl_Comments_",
                column: "ID_P");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Comments__userId",
                table: "Tbl_Comments_",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Images__ID_P",
                table: "Tbl_Images_",
                column: "ID_P");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Likes__ID_P",
                table: "Tbl_Likes_",
                column: "ID_P");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Likes__userId",
                table: "Tbl_Likes_",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Menue__Father_id_Me",
                table: "Tbl_Menue_",
                column: "Father_id_Me");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Menue__GrandFather_id_Me",
                table: "Tbl_Menue_",
                column: "GrandFather_id_Me");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Menue__ID_Sc",
                table: "Tbl_Menue_",
                column: "ID_Sc");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Posts__ID_Me",
                table: "Tbl_Posts_",
                column: "ID_Me");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "Tbl_Comments_");

            migrationBuilder.DropTable(
                name: "Tbl_Images_");

            migrationBuilder.DropTable(
                name: "Tbl_Likes_");

            migrationBuilder.DropTable(
                name: "Tbl_Sliders");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Tbl_Posts_");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Tbl_Menue_");

            migrationBuilder.DropTable(
                name: "Tbl_SubjectCategories_");
        }
    }
}
