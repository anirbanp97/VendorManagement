using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendorManagement.Common.Utilities
{
    /// <summary>
    /// Excel (.xlsx) For Export For Helper Class।
    /// </summary>
    public static class ExcelExportHelper
    {
        /// <summary>
        /// Generic list to  Excel Making byte[] return।
        /// </summary>
        public static byte[] ExportToExcel<T>(IEnumerable<T> data, string sheetName = "Data")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            // List -> DataTable 
            var dataTable = ToDataTable(data);
            worksheet.Cell(1, 1).InsertTable(dataTable);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>
        /// List to fnd DataTable Convert (reflection using)
        /// </summary>
        private static DataTable ToDataTable<T>(IEnumerable<T> data)
        {
            var dt = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties();

            foreach (var prop in props)
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);

            foreach (var item in data)
            {
                var row = dt.NewRow();
                foreach (var prop in props)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;

                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
