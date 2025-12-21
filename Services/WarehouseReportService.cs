using DeliverySystemApp.Models;
using OfficeOpenXml;
using System.IO;
using System.Text;

namespace DeliverySystemApp.Services
{
    public class WarehouseReportService
    {
        public async Task<string> GenerateExcelAsync(IEnumerable<Warehouse> warehouses)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            string fileName = $"WarehouseReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Склады");

            // Заголовки
            sheet.Cells[1, 1].Value = "Склад";
            sheet.Cells[1, 2].Value = "Товар";
            sheet.Cells[1, 3].Value = "Категория";
            sheet.Cells[1, 4].Value = "Цена";
            sheet.Cells[1, 5].Value = "Количество";

            int row = 2;

            foreach (var warehouse in warehouses)
            {
                if (warehouse.WarehouseProducts == null) continue;

                foreach (var wp in warehouse.WarehouseProducts)
                {
                    sheet.Cells[row, 1].Value = warehouse.Name;
                    sheet.Cells[row, 2].Value = wp.Product?.Name;
                    sheet.Cells[row, 3].Value = wp.Product?.Category?.Name;
                    sheet.Cells[row, 4].Value = wp.Product?.Price;
                    sheet.Cells[row, 5].Value = wp.Quantity;
                    row++;
                }
            }

            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
            await package.SaveAsAsync(new FileInfo(filePath));

            return filePath;
        }

        public string GenerateHtml(IEnumerable<Warehouse> warehouses)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<html><head><meta charset='utf-8'><title>Отчёт по складам</title></head><body>");
            sb.AppendLine("<h3>Отчёт по складам</h3>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<thead>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<th>Склад</th>");
            sb.AppendLine("<th>Товар</th>");
            sb.AppendLine("<th>Категория</th>");
            sb.AppendLine("<th>Цена</th>");
            sb.AppendLine("<th>Количество</th>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</thead><tbody>");

            foreach (var warehouse in warehouses)
            {
                if (warehouse.WarehouseProducts == null) continue;

                foreach (var wp in warehouse.WarehouseProducts)
                {
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td>{warehouse.Name}</td>");
                    sb.AppendLine($"<td>{wp.Product?.Name}</td>");
                    sb.AppendLine($"<td>{wp.Product?.Category?.Name}</td>");
                    sb.AppendLine($"<td>{wp.Product?.Price:C2}</td>");
                    sb.AppendLine($"<td>{wp.Quantity}</td>");
                    sb.AppendLine("</tr>");
                }
            }

            sb.AppendLine("</tbody></table></body></html>");
            return sb.ToString();
        }
    }
}
