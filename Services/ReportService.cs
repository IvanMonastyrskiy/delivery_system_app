using DeliverySystemApp.Models;
using OfficeOpenXml;
using System.IO;
using System.Text;

namespace DeliverySystemApp.Services
{
    public class ReportService
    {
        public async Task<string> GenerateExcelFileAsync(IEnumerable<Employee> employees, IEnumerable<Position> positions)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string fileName = $"Employees_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Employees");

            sheet.Cells[1, 1].Value = "ID";
            sheet.Cells[1, 2].Value = "Имя";
            sheet.Cells[1, 3].Value = "Фамилия";
            sheet.Cells[1, 4].Value = "Телефон";
            sheet.Cells[1, 5].Value = "Роль";

            int row = 2;
            foreach (var e in employees)
            {
                var roleName = positions.FirstOrDefault(p => p.PositionId == e.PositionId)?.Name ?? "Не назначена";
                sheet.Cells[row, 1].Value = e.EmployeeId;
                sheet.Cells[row, 2].Value = e.FirstName;
                sheet.Cells[row, 3].Value = e.LastName;
                sheet.Cells[row, 4].Value = e.Phone;
                sheet.Cells[row, 5].Value = roleName;
                row++;
            }

            await package.SaveAsAsync(new FileInfo(filePath));
            return filePath;
        }


        public string GenerateHtmlReport(IEnumerable<Employee> employees, IEnumerable<Position> positions)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<html><head><meta charset='utf-8'><title>Сотрудники</title></head><body>");
            sb.AppendLine("<h3>Список сотрудников</h3>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<thead><tr><th>ID</th><th>Имя</th><th>Фамилия</th><th>Телефон</th><th>Роль</th></tr></thead>");
            sb.AppendLine("<tbody>");
            foreach (var e in employees)
            {
                var roleName = positions.FirstOrDefault(p => p.PositionId == e.PositionId)?.Name ?? "Не назначена";
                sb.AppendLine($"<tr><td>{e.EmployeeId}</td><td>{e.FirstName}</td><td>{e.LastName}</td><td>{e.Phone}</td><td>{roleName}</td></tr>");
            }
            sb.AppendLine("</tbody></table></body></html>");
            return sb.ToString();
        }
    }
}
