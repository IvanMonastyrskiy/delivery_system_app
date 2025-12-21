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
    public class OrderReportService
    {
        public async Task<string> GenerateExcelAsync(IEnumerable<Order> orders)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            string fileName = $"Orders_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Заказы");

            // Заголовки
            sheet.Cells[1, 1].Value = "ID заказа";
            sheet.Cells[1, 2].Value = "Клиент";
            sheet.Cells[1, 3].Value = "Статус";
            sheet.Cells[1, 4].Value = "Дата";
            sheet.Cells[1, 5].Value = "Сумма";

            int row = 2;

            foreach (var o in orders)
            {
                sheet.Cells[row, 1].Value = o.OrderId;
                sheet.Cells[row, 2].Value = $"{o.Client.FirstName} {o.Client.LastName}";
                sheet.Cells[row, 3].Value = o.Status;
                sheet.Cells[row, 4].Value = o.RegisteredAt.ToString("dd.MM.yyyy HH:mm");
                sheet.Cells[row, 5].Value = o.TotalPrice ?? 0;
                row++;
            }

            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
            await package.SaveAsAsync(new FileInfo(filePath));

            return filePath;
        }

        public string GenerateHtml(IEnumerable<Order> orders)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<html><head><meta charset='utf-8'><title>Заказы</title></head><body>");
            sb.AppendLine("<h3>Список заказов</h3>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<thead>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<th>ID</th>");
            sb.AppendLine("<th>Клиент</th>");
            sb.AppendLine("<th>Статус</th>");
            sb.AppendLine("<th>Дата</th>");
            sb.AppendLine("<th>Сумма</th>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var o in orders)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>#{o.OrderId}</td>");
                sb.AppendLine($"<td>{o.Client.FirstName} {o.Client.LastName}</td>");
                sb.AppendLine($"<td>{o.Status}</td>");
                sb.AppendLine($"<td>{o.RegisteredAt:dd.MM.yyyy HH:mm}</td>");
                sb.AppendLine($"<td>{(o.TotalPrice ?? 0):F2} ₽</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            return sb.ToString();
        }
    }
}
