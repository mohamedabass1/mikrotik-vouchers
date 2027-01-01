using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vouchers.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admin",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    username = table.Column<string>(type: "TEXT", nullable: false),
                    password_hash = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "routers",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    host = table.Column<string>(type: "TEXT", nullable: false),
                    port = table.Column<int>(type: "INTEGER", nullable: false),
                    use_tls = table.Column<bool>(type: "INTEGER", nullable: false),
                    tls_fingerprint = table.Column<string>(type: "TEXT", nullable: true),
                    username = table.Column<string>(type: "TEXT", nullable: false),
                    password_enc = table.Column<string>(type: "TEXT", nullable: false),
                    um_customer = table.Column<string>(type: "TEXT", nullable: false),
                    ros_version = table.Column<string>(type: "TEXT", nullable: true),
                    clock_offset_seconds = table.Column<long>(type: "INTEGER", nullable: true),
                    last_connected_at = table.Column<long>(type: "INTEGER", nullable: true),
                    last_error_code = table.Column<string>(type: "TEXT", nullable: true),
                    last_refresh_at = table.Column<long>(type: "INTEGER", nullable: true),
                    archived_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_routers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "settings",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false),
                    network_name = table.Column<string>(type: "TEXT", nullable: false),
                    currency_code = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_settings", x => x.id);
                    table.CheckConstraint("CK_settings_single_row", "id = 1");
                });

            migrationBuilder.CreateTable(
                name: "auth_tokens",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    admin_id = table.Column<long>(type: "INTEGER", nullable: false),
                    token_hash = table.Column<string>(type: "TEXT", nullable: false),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    expires_at = table.Column<long>(type: "INTEGER", nullable: false),
                    revoked_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_auth_tokens_admin_admin_id",
                        column: x => x.admin_id,
                        principalTable: "admin",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "operations",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    router_id = table.Column<long>(type: "INTEGER", nullable: false),
                    type = table.Column<string>(type: "TEXT", nullable: false),
                    state = table.Column<string>(type: "TEXT", nullable: false),
                    result_json = table.Column<string>(type: "TEXT", nullable: true),
                    error_code = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    finished_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operations", x => x.id);
                    table.ForeignKey(
                        name: "FK_operations_routers_router_id",
                        column: x => x.router_id,
                        principalTable: "routers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "batches",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    client_request_id = table.Column<string>(type: "TEXT", nullable: false),
                    router_id = table.Column<long>(type: "INTEGER", nullable: false),
                    plan_version_id = table.Column<long>(type: "INTEGER", nullable: false),
                    quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    code_prefix = table.Column<string>(type: "TEXT", nullable: false),
                    code_length = table.Column<int>(type: "INTEGER", nullable: false),
                    charset = table.Column<string>(type: "TEXT", nullable: false),
                    password_mode = table.Column<string>(type: "TEXT", nullable: false),
                    state = table.Column<string>(type: "TEXT", nullable: false),
                    error_code = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    finished_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_batches", x => x.id);
                    table.ForeignKey(
                        name: "FK_batches_routers_router_id",
                        column: x => x.router_id,
                        principalTable: "routers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plan_versions",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    plan_id = table.Column<long>(type: "INTEGER", nullable: false),
                    version_no = table.Column<int>(type: "INTEGER", nullable: false),
                    download_bps = table.Column<long>(type: "INTEGER", nullable: true),
                    upload_bps = table.Column<long>(type: "INTEGER", nullable: true),
                    validity_seconds = table.Column<long>(type: "INTEGER", nullable: true),
                    data_limit_bytes = table.Column<long>(type: "INTEGER", nullable: true),
                    uptime_limit_seconds = table.Column<long>(type: "INTEGER", nullable: true),
                    price_milli = table.Column<long>(type: "INTEGER", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "plans",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    is_imported = table.Column<bool>(type: "INTEGER", nullable: false),
                    current_version_id = table.Column<long>(type: "INTEGER", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    archived_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plans", x => x.id);
                    table.ForeignKey(
                        name: "FK_plans_plan_versions_current_version_id",
                        column: x => x.current_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "router_profiles",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    router_id = table.Column<long>(type: "INTEGER", nullable: false),
                    plan_version_id = table.Column<long>(type: "INTEGER", nullable: false),
                    profile_name = table.Column<string>(type: "TEXT", nullable: false),
                    limitation_name = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    verified_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_router_profiles", x => x.id);
                    table.ForeignKey(
                        name: "FK_router_profiles_plan_versions_plan_version_id",
                        column: x => x.plan_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_router_profiles_routers_router_id",
                        column: x => x.router_id,
                        principalTable: "routers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "vouchers",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    router_id = table.Column<long>(type: "INTEGER", nullable: false),
                    plan_version_id = table.Column<long>(type: "INTEGER", nullable: false),
                    batch_id = table.Column<long>(type: "INTEGER", nullable: true),
                    username = table.Column<string>(type: "TEXT", nullable: false),
                    username_key = table.Column<string>(type: "TEXT", nullable: false),
                    password_enc = table.Column<string>(type: "TEXT", nullable: true),
                    provisioning_state = table.Column<string>(type: "TEXT", nullable: false),
                    send_attempted_at = table.Column<long>(type: "INTEGER", nullable: true),
                    failure_code = table.Column<string>(type: "TEXT", nullable: true),
                    status = table.Column<string>(type: "TEXT", nullable: false),
                    status_reason = table.Column<string>(type: "TEXT", nullable: true),
                    status_read_at = table.Column<long>(type: "INTEGER", nullable: true),
                    first_login_at = table.Column<long>(type: "INTEGER", nullable: true),
                    used_bytes = table.Column<long>(type: "INTEGER", nullable: true),
                    used_seconds = table.Column<long>(type: "INTEGER", nullable: true),
                    created_at = table.Column<long>(type: "INTEGER", nullable: false),
                    deleted_at = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vouchers", x => x.id);
                    table.ForeignKey(
                        name: "FK_vouchers_batches_batch_id",
                        column: x => x.batch_id,
                        principalTable: "batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_vouchers_plan_versions_plan_version_id",
                        column: x => x.plan_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_vouchers_routers_router_id",
                        column: x => x.router_id,
                        principalTable: "routers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_auth_tokens_admin_id",
                table: "auth_tokens",
                column: "admin_id");

            migrationBuilder.CreateIndex(
                name: "IX_auth_tokens_token_hash",
                table: "auth_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_batches_client_request_id",
                table: "batches",
                column: "client_request_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_batches_plan_version_id",
                table: "batches",
                column: "plan_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_batches_router_id_created_at",
                table: "batches",
                columns: new[] { "router_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_operations_router_id",
                table: "operations",
                column: "router_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_versions_plan_id_version_no",
                table: "plan_versions",
                columns: new[] { "plan_id", "version_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_plans_current_version_id",
                table: "plans",
                column: "current_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_router_profiles_plan_version_id",
                table: "router_profiles",
                column: "plan_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_router_profiles_router_id_plan_version_id",
                table: "router_profiles",
                columns: new[] { "router_id", "plan_version_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_router_profiles_router_id_profile_name",
                table: "router_profiles",
                columns: new[] { "router_id", "profile_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_routers_name",
                table: "routers",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_batch_id_provisioning_state",
                table: "vouchers",
                columns: new[] { "batch_id", "provisioning_state" });

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_created_at",
                table: "vouchers",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_plan_version_id",
                table: "vouchers",
                column: "plan_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_router_id_status_id",
                table: "vouchers",
                columns: new[] { "router_id", "status", "id" });

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_router_id_username_key",
                table: "vouchers",
                columns: new[] { "router_id", "username_key" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_vouchers_username_key",
                table: "vouchers",
                column: "username_key");

            migrationBuilder.AddForeignKey(
                name: "FK_batches_plan_versions_plan_version_id",
                table: "batches",
                column: "plan_version_id",
                principalTable: "plan_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_plan_versions_plans_plan_id",
                table: "plan_versions",
                column: "plan_id",
                principalTable: "plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_plans_plan_versions_current_version_id",
                table: "plans");

            migrationBuilder.DropTable(
                name: "auth_tokens");

            migrationBuilder.DropTable(
                name: "operations");

            migrationBuilder.DropTable(
                name: "router_profiles");

            migrationBuilder.DropTable(
                name: "settings");

            migrationBuilder.DropTable(
                name: "vouchers");

            migrationBuilder.DropTable(
                name: "admin");

            migrationBuilder.DropTable(
                name: "batches");

            migrationBuilder.DropTable(
                name: "routers");

            migrationBuilder.DropTable(
                name: "plan_versions");

            migrationBuilder.DropTable(
                name: "plans");
        }
    }
}
