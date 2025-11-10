using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DeliverySystemApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Оставьте пустым - не создаем таблицы, так как они уже существуют
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Оставьте пустым - не удаляем таблицы
        }
    }
}
