using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Vouchers.Api.Data.Migrations;

// Written by hand because NuGet was unreachable when it was created. See docs/pending-verification.md.
// plans.current_version_id points at a table created later; SQLite allows that.
[DbContext(typeof(VouchersDbContext))]
[Migration("20270101000000_InitialCreate")]
public sealed class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "admin",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                username = table.Column<string>(name: "username", type: "TEXT", nullable: false),
                password_hash = table.Column<string>(name: "password_hash", type: "TEXT", nullable: false),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "routers",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(name: "name", type: "TEXT", nullable: false),
                host = table.Column<string>(name: "host", type: "TEXT", nullable: false),
                port = table.Column<int>(name: "port", type: "INTEGER", nullable: false),
                use_tls = table.Column<bool>(name: "use_tls", type: "INTEGER", nullable: false),
                tls_fingerprint = table.Column<string?>(name: "tls_fingerprint", type: "TEXT", nullable: true),
                username = table.Column<string>(name: "username", type: "TEXT", nullable: false),
                password_enc = table.Column<string>(name: "password_enc", type: "TEXT", nullable: false),
                um_customer = table.Column<string>(name: "um_customer", type: "TEXT", nullable: false),
                ros_version = table.Column<string?>(name: "ros_version", type: "TEXT", nullable: true),
                clock_offset_seconds = table.Column<long?>(name: "clock_offset_seconds", type: "INTEGER", nullable: true),
                last_connected_at = table.Column<long?>(name: "last_connected_at", type: "INTEGER", nullable: true),
                last_error_code = table.Column<string?>(name: "last_error_code", type: "TEXT", nullable: true),
                last_refresh_at = table.Column<long?>(name: "last_refresh_at", type: "INTEGER", nullable: true),
                archived_at = table.Column<long?>(name: "archived_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_routers", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "plans",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(name: "name", type: "TEXT", nullable: false),
                is_imported = table.Column<bool>(name: "is_imported", type: "INTEGER", nullable: false),
                current_version_id = table.Column<long?>(name: "current_version_id", type: "INTEGER", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                archived_at = table.Column<long?>(name: "archived_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_plans", x => x.id);
                table.ForeignKey("FK_plans_plan_versions_current_version_id", x => x.current_version_id, "plan_versions", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "plan_versions",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                plan_id = table.Column<long>(name: "plan_id", type: "INTEGER", nullable: false),
                version_no = table.Column<int>(name: "version_no", type: "INTEGER", nullable: false),
                download_bps = table.Column<long?>(name: "download_bps", type: "INTEGER", nullable: true),
                upload_bps = table.Column<long?>(name: "upload_bps", type: "INTEGER", nullable: true),
                validity_seconds = table.Column<long?>(name: "validity_seconds", type: "INTEGER", nullable: true),
                data_limit_bytes = table.Column<long?>(name: "data_limit_bytes", type: "INTEGER", nullable: true),
                uptime_limit_seconds = table.Column<long?>(name: "uptime_limit_seconds", type: "INTEGER", nullable: true),
                price_milli = table.Column<long?>(name: "price_milli", type: "INTEGER", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_plan_versions", x => x.id);
                table.ForeignKey("FK_plan_versions_plans_plan_id", x => x.plan_id, "plans", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "settings",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false),
                network_name = table.Column<string>(name: "network_name", type: "TEXT", nullable: false),
                currency_code = table.Column<string>(name: "currency_code", type: "TEXT", nullable: false)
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
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                admin_id = table.Column<long>(name: "admin_id", type: "INTEGER", nullable: false),
                token_hash = table.Column<string>(name: "token_hash", type: "TEXT", nullable: false),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                expires_at = table.Column<long>(name: "expires_at", type: "INTEGER", nullable: false),
                revoked_at = table.Column<long?>(name: "revoked_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_auth_tokens", x => x.id);
                table.ForeignKey("FK_auth_tokens_admin_admin_id", x => x.admin_id, "admin", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "batches",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                client_request_id = table.Column<string>(name: "client_request_id", type: "TEXT", nullable: false),
                router_id = table.Column<long>(name: "router_id", type: "INTEGER", nullable: false),
                plan_version_id = table.Column<long>(name: "plan_version_id", type: "INTEGER", nullable: false),
                quantity = table.Column<int>(name: "quantity", type: "INTEGER", nullable: false),
                code_prefix = table.Column<string>(name: "code_prefix", type: "TEXT", nullable: false),
                code_length = table.Column<int>(name: "code_length", type: "INTEGER", nullable: false),
                charset = table.Column<string>(name: "charset", type: "TEXT", nullable: false),
                password_mode = table.Column<string>(name: "password_mode", type: "TEXT", nullable: false),
                state = table.Column<string>(name: "state", type: "TEXT", nullable: false),
                error_code = table.Column<string?>(name: "error_code", type: "TEXT", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                finished_at = table.Column<long?>(name: "finished_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_batches", x => x.id);
                table.ForeignKey("FK_batches_plan_versions_plan_version_id", x => x.plan_version_id, "plan_versions", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_batches_routers_router_id", x => x.router_id, "routers", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "operations",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                router_id = table.Column<long>(name: "router_id", type: "INTEGER", nullable: false),
                type = table.Column<string>(name: "type", type: "TEXT", nullable: false),
                state = table.Column<string>(name: "state", type: "TEXT", nullable: false),
                result_json = table.Column<string?>(name: "result_json", type: "TEXT", nullable: true),
                error_code = table.Column<string?>(name: "error_code", type: "TEXT", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                finished_at = table.Column<long?>(name: "finished_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_operations", x => x.id);
                table.ForeignKey("FK_operations_routers_router_id", x => x.router_id, "routers", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "router_profiles",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                router_id = table.Column<long>(name: "router_id", type: "INTEGER", nullable: false),
                plan_version_id = table.Column<long>(name: "plan_version_id", type: "INTEGER", nullable: false),
                profile_name = table.Column<string>(name: "profile_name", type: "TEXT", nullable: false),
                limitation_name = table.Column<string?>(name: "limitation_name", type: "TEXT", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                verified_at = table.Column<long?>(name: "verified_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_router_profiles", x => x.id);
                table.ForeignKey("FK_router_profiles_plan_versions_plan_version_id", x => x.plan_version_id, "plan_versions", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_router_profiles_routers_router_id", x => x.router_id, "routers", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "vouchers",
            columns: table => new
            {
                id = table.Column<long>(name: "id", type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                router_id = table.Column<long>(name: "router_id", type: "INTEGER", nullable: false),
                plan_version_id = table.Column<long>(name: "plan_version_id", type: "INTEGER", nullable: false),
                batch_id = table.Column<long?>(name: "batch_id", type: "INTEGER", nullable: true),
                username = table.Column<string>(name: "username", type: "TEXT", nullable: false),
                username_key = table.Column<string>(name: "username_key", type: "TEXT", nullable: false),
                password_enc = table.Column<string?>(name: "password_enc", type: "TEXT", nullable: true),
                provisioning_state = table.Column<string>(name: "provisioning_state", type: "TEXT", nullable: false),
                send_attempted_at = table.Column<long?>(name: "send_attempted_at", type: "INTEGER", nullable: true),
                failure_code = table.Column<string?>(name: "failure_code", type: "TEXT", nullable: true),
                status = table.Column<string>(name: "status", type: "TEXT", nullable: false),
                status_reason = table.Column<string?>(name: "status_reason", type: "TEXT", nullable: true),
                status_read_at = table.Column<long?>(name: "status_read_at", type: "INTEGER", nullable: true),
                first_login_at = table.Column<long?>(name: "first_login_at", type: "INTEGER", nullable: true),
                used_bytes = table.Column<long?>(name: "used_bytes", type: "INTEGER", nullable: true),
                used_seconds = table.Column<long?>(name: "used_seconds", type: "INTEGER", nullable: true),
                created_at = table.Column<long>(name: "created_at", type: "INTEGER", nullable: false),
                deleted_at = table.Column<long?>(name: "deleted_at", type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_vouchers", x => x.id);
                table.ForeignKey("FK_vouchers_batches_batch_id", x => x.batch_id, "batches", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_vouchers_plan_versions_plan_version_id", x => x.plan_version_id, "plan_versions", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_vouchers_routers_router_id", x => x.router_id, "routers", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_routers_name", table: "routers", column: "name", unique: true);
        migrationBuilder.CreateIndex(name: "IX_plans_current_version_id", table: "plans", column: "current_version_id");
        migrationBuilder.CreateIndex(name: "IX_plan_versions_plan_id_version_no", table: "plan_versions", columns: new[] { "plan_id", "version_no" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_auth_tokens_admin_id", table: "auth_tokens", column: "admin_id");
        migrationBuilder.CreateIndex(name: "IX_auth_tokens_token_hash", table: "auth_tokens", column: "token_hash", unique: true);
        migrationBuilder.CreateIndex(name: "IX_batches_client_request_id", table: "batches", column: "client_request_id", unique: true);
        migrationBuilder.CreateIndex(name: "IX_batches_plan_version_id", table: "batches", column: "plan_version_id");
        migrationBuilder.CreateIndex(name: "IX_batches_router_id_created_at", table: "batches", columns: new[] { "router_id", "created_at" });
        migrationBuilder.CreateIndex(name: "IX_operations_router_id", table: "operations", column: "router_id");
        migrationBuilder.CreateIndex(name: "IX_router_profiles_plan_version_id", table: "router_profiles", column: "plan_version_id");
        migrationBuilder.CreateIndex(name: "IX_router_profiles_router_id_plan_version_id", table: "router_profiles", columns: new[] { "router_id", "plan_version_id" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_router_profiles_router_id_profile_name", table: "router_profiles", columns: new[] { "router_id", "profile_name" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_vouchers_batch_id_provisioning_state", table: "vouchers", columns: new[] { "batch_id", "provisioning_state" });
        migrationBuilder.CreateIndex(name: "IX_vouchers_created_at", table: "vouchers", column: "created_at");
        migrationBuilder.CreateIndex(name: "IX_vouchers_plan_version_id", table: "vouchers", column: "plan_version_id");
        migrationBuilder.CreateIndex(name: "IX_vouchers_router_id_username_key", table: "vouchers", columns: new[] { "router_id", "username_key" }, unique: true, filter: "deleted_at IS NULL");
        migrationBuilder.CreateIndex(name: "IX_vouchers_router_id_status_id", table: "vouchers", columns: new[] { "router_id", "status", "id" });
        migrationBuilder.CreateIndex(name: "IX_vouchers_username_key", table: "vouchers", column: "username_key");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "vouchers");
        migrationBuilder.DropTable(name: "router_profiles");
        migrationBuilder.DropTable(name: "operations");
        migrationBuilder.DropTable(name: "batches");
        migrationBuilder.DropTable(name: "auth_tokens");
        migrationBuilder.DropTable(name: "settings");
        migrationBuilder.DropTable(name: "plan_versions");
        migrationBuilder.DropTable(name: "plans");
        migrationBuilder.DropTable(name: "routers");
        migrationBuilder.DropTable(name: "admin");
    }
}
