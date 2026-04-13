using OfficeOpenXml;
using TestTaskApp.Models;

namespace TestTaskApp.Services
{
    public class ExcelService
    {
        public byte[] ExportUsersToExcel(IEnumerable<User> users)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Пользователи");
            
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Имя";
            worksheet.Cells[1, 3].Value = "Фамилия";
            worksheet.Cells[1, 4].Value = "Email";
            worksheet.Cells[1, 5].Value = "Роль";
            worksheet.Cells[1, 6].Value = "Телефоны";
            worksheet.Cells[1, 7].Value = "Дата регистрации";
            
            using (var range = worksheet.Cells[1, 1, 1, 7])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }
            
            int row = 2;
            foreach (var user in users)
            {
                worksheet.Cells[row, 1].Value = user.Id;
                worksheet.Cells[row, 2].Value = user.FirstName;
                worksheet.Cells[row, 3].Value = user.LastName;
                worksheet.Cells[row, 4].Value = user.Email;
                worksheet.Cells[row, 5].Value = user.Role;
                worksheet.Cells[row, 6].Value = string.Join(", ", user.Phones.Select(p => p.Number));
                worksheet.Cells[row, 7].Value = user.CreatedAt.ToString("dd.MM.yyyy");
                row++;
            }
            
            worksheet.Cells.AutoFitColumns();
            return package.GetAsByteArray();
        }
    }
}