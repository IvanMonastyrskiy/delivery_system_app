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
    public class ClientReportService
    {
        public async Task<string> GenerateExcelAsync(IEnumerable<Client> clients)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            string fileName = $"Clients_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Клиенты");

            // Заголовки
            sheet.Cells[1, 1].Value = "Имя";
            sheet.Cells[1, 2].Value = "Фамилия";
            sheet.Cells[1, 3].Value = "Телефон";
            sheet.Cells[1, 4].Value = "Email";

            int row = 2;

            foreach (var c in clients)
            {
                sheet.Cells[row, 1].Value = c.FirstName;
                sheet.Cells[row, 2].Value = c.LastName;
                sheet.Cells[row, 3].Value = c.Phone;
                sheet.Cells[row, 4].Value = c.Email;
                row++;
            }

            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
            await package.SaveAsAsync(new FileInfo(filePath));

            return filePath;
        }

        public string GenerateHtml(IEnumerable<Client> clients)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<html><head><meta charset='utf-8'><title>Клиенты</title></head><body>");
            sb.AppendLine("<h3>Список клиентов</h3>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<thead>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<th>Имя</th>");
            sb.AppendLine("<th>Фамилия</th>");
            sb.AppendLine("<th>Телефон</th>");
            sb.AppendLine("<th>Email</th>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var c in clients)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{c.FirstName}</td>");
                sb.AppendLine($"<td>{c.LastName}</td>");
                sb.AppendLine($"<td>{c.Phone}</td>");
                sb.AppendLine($"<td>{c.Email}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            return sb.ToString();
        }
    }
}
