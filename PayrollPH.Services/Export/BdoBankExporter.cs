using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using PayrollPH.Data.Entities;
using System.Collections.Generic;
using System.Linq;

// Alias the OpenXml types that clash with System.Drawing (WinForms is referenced)
using XlFont = DocumentFormat.OpenXml.Spreadsheet.Font;
using XlColor = DocumentFormat.OpenXml.Spreadsheet.Color;
using XlBorder = DocumentFormat.OpenXml.Spreadsheet.Border;
using XlFill = DocumentFormat.OpenXml.Spreadsheet.Fill;

namespace PayrollPH.Services.Export
{
    public static class BdoBankExporter
    {
        private const string CompanyTitle = "SUPERIOR STOCK FARM IN MILLENI";
        private const string CompanyCode = "H8Z";

        public static string Export(
            List<(Employee Employee, PayrollResult Payroll)> records,
            string filePath)
        {
            using var doc = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var wbPart = doc.AddWorkbookPart();
            wbPart.Workbook = new Workbook();

            var wsPart = wbPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();

            var stylesPart = wbPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = BuildStylesheet();
            stylesPart.Stylesheet.Save();

            var columns = new Columns(
                new Column { Min = 1, Max = 1, Width = 22, CustomWidth = true },
                new Column { Min = 2, Max = 2, Width = 16, CustomWidth = true },
                new Column { Min = 3, Max = 3, Width = 38, CustomWidth = true },
                new Column { Min = 4, Max = 4, Width = 22, CustomWidth = true });

            sheetData.Append(MakeRow(1, new[] { TextCell("A1", CompanyTitle, 1) }));
            sheetData.Append(MakeRow(2, new[] { TextCell("A2", "Upload Date:", 2), BlankStyledCell("B2", 4) }));
            sheetData.Append(MakeRow(3, new[] { TextCell("A3", "Company Code:", 2), TextCell("B3", CompanyCode, 5) }));
            sheetData.Append(MakeRow(4, new[] { TextCell("A4", "Batch:", 2), BlankStyledCell("B4", 4) }));
            sheetData.Append(MakeRow(5, new[] {
                TextCell("A5", "ACCOUNT #", 3), TextCell("B5", "AMOUNT", 3),
                TextCell("C5", "NAME", 3), TextCell("D5", "REMARKS", 3) }));

            uint rowIdx = 6;
            foreach (var (emp, pay) in records.OrderBy(r => r.Employee.EmployeeNumber))
            {
                sheetData.Append(MakeRow(rowIdx, new[] {
                    TextCell($"A{rowIdx}", emp.BankAccount ?? "", 6),
                    NumberCell($"B{rowIdx}", pay.NetPay, 7),
                    TextCell($"C{rowIdx}", emp.FullName ?? "", 6),
                    BlankStyledCell($"D{rowIdx}", 6) }));
                rowIdx++;
            }

            wsPart.Worksheet = new Worksheet();
            wsPart.Worksheet.Append(columns);
            wsPart.Worksheet.Append(sheetData);

            var sheets = wbPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet { Id = wbPart.GetIdOfPart(wsPart), SheetId = 1, Name = "BDO Upload" });
            wbPart.Workbook.Save();
            return filePath;
        }

        private static Row MakeRow(uint index, IEnumerable<Cell> cells)
        {
            var row = new Row { RowIndex = index };
            foreach (var c in cells) row.Append(c);
            return row;
        }

        private static Cell TextCell(string reference, string text, uint styleIndex)
            => new Cell
            {
                CellReference = reference,
                StyleIndex = styleIndex,
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? "")
            };

        private static Cell NumberCell(string reference, decimal value, uint styleIndex)
            => new Cell
            {
                CellReference = reference,
                StyleIndex = styleIndex,
                DataType = CellValues.Number,
                CellValue = new CellValue(value.ToString(System.Globalization.CultureInfo.InvariantCulture))
            };

        private static Cell BlankStyledCell(string reference, uint styleIndex)
            => new Cell { CellReference = reference, StyleIndex = styleIndex };

        private static Stylesheet BuildStylesheet()
        {
            var fonts = new Fonts(
                new XlFont(),
                new XlFont(new Bold(), new FontSize { Val = 11 }),
                new XlFont(new Bold(), new FontSize { Val = 11 }, new XlColor { Rgb = "FF000000" })
            )
            { Count = 3 };

            var fills = new Fills(
                new XlFill(new PatternFill { PatternType = PatternValues.None }),
                new XlFill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new XlFill(new PatternFill(new ForegroundColor { Rgb = "FF4FC3F7" }) { PatternType = PatternValues.Solid }),
                new XlFill(new PatternFill(new ForegroundColor { Rgb = "FFFFC107" }) { PatternType = PatternValues.Solid })
            )
            { Count = 4 };

            var thin = new XlBorder(
                new LeftBorder(new XlColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new RightBorder(new XlColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new TopBorder(new XlColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new BottomBorder(new XlColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new DiagonalBorder());
            var borders = new Borders(new XlBorder(), thin) { Count = 2 };

            var numFmts = new NumberingFormats(
                new NumberingFormat { NumberFormatId = 164, FormatCode = "#,##0.00" })
            { Count = 1 };

            var cellFormats = new CellFormats(
                new CellFormat(),
                new CellFormat { FontId = 1, ApplyFont = true },
                new CellFormat { FontId = 1, FillId = 2, ApplyFont = true, ApplyFill = true },
                new CellFormat { FontId = 1, FillId = 3, BorderId = 1, ApplyFont = true, ApplyFill = true, ApplyBorder = true },
                new CellFormat { BorderId = 1, ApplyBorder = true },
                new CellFormat { BorderId = 1, ApplyBorder = true },
                new CellFormat { BorderId = 1, ApplyBorder = true },
                new CellFormat { NumberFormatId = 164, BorderId = 1, ApplyNumberFormat = true, ApplyBorder = true }
            )
            { Count = 8 };

            return new Stylesheet(numFmts, fonts, fills, borders, cellFormats);
        }
    }
}