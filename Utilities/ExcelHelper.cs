using System;
using System.IO;
using NPOI.XSSF.UserModel;

namespace SeleniumParaBank.Utilities
{
    public class ExcelHelper
    {
        static string file;
        static string sheetName;

        // ✅ THÊM
        public void OpenExcel(string path)
        {
            file = path;
        }

        // ✅ THÊM
        public void CloseExcel()
        {
            // Không cần làm gì vì NPOI đã đóng stream
        }

        public void SetSheet(string name)
        {
            sheetName = name;
        }

        public string GetCellValue(int row, int col)
        {
            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    XSSFWorkbook wb = new XSSFWorkbook(fs);
                    var sheet = wb.GetSheet(sheetName);

                    var r = sheet?.GetRow(row);
                    var cell = r?.GetCell(col);

                    return cell?.ToString() ?? "";
                }
            }
            catch
            {
                return "";
            }
        }

        public static void WriteResult(int row, string actual, string status, string screenshot)
        {
            try
            {
                XSSFWorkbook wb;

                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    wb = new XSSFWorkbook(fs);
                }

                var sheet = wb.GetSheet(sheetName);
                var r = sheet.GetRow(row) ?? sheet.CreateRow(row);

                r.CreateCell(11).SetCellValue(actual);
                r.CreateCell(12).SetCellValue(status);
                r.CreateCell(13).SetCellValue(screenshot);

                using (FileStream outFile = new FileStream(file, FileMode.Create, FileAccess.Write))
                {
                    wb.Write(outFile);
                }

                wb.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ghi Excel: " + ex.Message);
                throw;
            }
        }
    }
}