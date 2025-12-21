using DeliverySystemApp.Models;
using Microsoft.Maui.Storage;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace DeliverySystemApp.Services
{
    public class WarehouseLogReportService
    {
        public async Task<string> GenerateExcelAsync(IEnumerable<WarehouseLog> logs)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            string fileName = $"WarehouseLogs_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Логи складов");

            // Заголовки
            sheet.Cells[1, 1].Value = "Дата и время";
            sheet.Cells[1, 2].Value = "Склад";
            sheet.Cells[1, 3].Value = "Товар";
            sheet.Cells[1, 4].Value = "Действие";
            sheet.Cells[1, 5].Value = "Было";
            sheet.Cells[1, 6].Value = "Стало";
            sheet.Cells[1, 7].Value = "Пользователь";

            int row = 2;

            foreach (var log in logs)
            {
                sheet.Cells[row, 1].Value = log.Timestamp.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                sheet.Cells[row, 2].Value = log.WarehouseName;
                sheet.Cells[row, 3].Value = log.ProductName;
                sheet.Cells[row, 4].Value = log.Action;
                sheet.Cells[row, 5].Value = log.OldQuantity ?? 0;
                sheet.Cells[row, 6].Value = log.NewQuantity ?? 0;
                sheet.Cells[row, 7].Value = string.IsNullOrEmpty(log.UserName) ? "Система" : log.UserName;
                row++;
            }

            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
            await package.SaveAsAsync(new FileInfo(filePath));

            return filePath;
        }

        public string GenerateHtml(IEnumerable<WarehouseLog> logs)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<html><head><meta charset='utf-8'><title>Логи складов</title></head><body>");
            sb.AppendLine("<h3>История операций по складам</h3>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<thead>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<th>Дата и время</th>");
            sb.AppendLine("<th>Склад</th>");
            sb.AppendLine("<th>Товар</th>");
            sb.AppendLine("<th>Действие</th>");
            sb.AppendLine("<th>Было</th>");
            sb.AppendLine("<th>Стало</th>");
            sb.AppendLine("<th>Пользователь</th>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var log in logs)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{log.Timestamp.ToLocalTime():dd.MM.yyyy HH:mm}</td>");
                sb.AppendLine($"<td>{log.WarehouseName}</td>");
                sb.AppendLine($"<td>{log.ProductName}</td>");
                sb.AppendLine($"<td>{log.Action}</td>");
                sb.AppendLine($"<td>{log.OldQuantity ?? 0}</td>");
                sb.AppendLine($"<td>{log.NewQuantity ?? 0}</td>");
                sb.AppendLine($"<td>{(string.IsNullOrEmpty(log.UserName) ? "Система" : log.UserName)}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            return sb.ToString();
        }
    }
}
