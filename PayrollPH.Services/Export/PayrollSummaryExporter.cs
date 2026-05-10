using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PayrollPH.Data.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PayrollPH.Services.Export
{
    public static class PayrollSummaryExporter
    {
        public static string Export(
            List<(Employee Employee, PayrollResult Payroll)> records,
            int year, int month,
            string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(18);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(8));

                    // ── Header ────────────────────────────────────────────
                    page.Header().Column(col =>
                    {
                        col.Item().Background("#0D6EFD").Padding(8).Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SUMMARY REPORT")
                                .FontSize(14).Bold().FontColor("#FFFFFF");
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(12).Bold().FontColor("#FFFFFF");
                        });
                        col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#0D6EFD");
                    });

                    // ── Content ───────────────────────────────────────────
                    page.Content().PaddingTop(8).Column(col =>
                    {
                        // ── Pre-compute totals (outer scope for both tables) ──
                        decimal totalBasic = records.Sum(r => r.Payroll.BasicPay);
                        decimal totalOT = records.Sum(r => r.Payroll.RegularOTPay + r.Payroll.RestdayOTPay + r.Payroll.HolidayOTPay);
                        decimal totalLeave = 0m;
                        decimal totalGross = records.Sum(r => r.Payroll.GrossPay);
                        decimal totalSSS = records.Sum(r => r.Payroll.SSS);
                        decimal totalPH = records.Sum(r => r.Payroll.PhilHealth);
                        decimal totalPag = records.Sum(r => r.Payroll.PagIBIG);
                        decimal totalTax = records.Sum(r => r.Payroll.WithholdingTax);
                        decimal totalOther = records.Sum(r => r.Payroll.SSSLoan + r.Payroll.CashAdvance + r.Payroll.SSSAdjustment + r.Payroll.MealLodging);
                        decimal totalDed = records.Sum(r => r.Payroll.TotalDeductions);
                        decimal totalNet = records.Sum(r => r.Payroll.NetPay);

                        // ── Table header row ──────────────────────────────
                        col.Item().Table(table =>
                        {
                            // Define columns
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(18);    // #
                                c.ConstantColumn(50);    // Emp No
                                c.RelativeColumn();      // Name (remaining)
                                c.ConstantColumn(28);    // Days
                                c.ConstantColumn(52);    // Basic Pay
                                c.ConstantColumn(45);    // OT Pay
                                c.ConstantColumn(45);    // Leave Pay
                                c.ConstantColumn(52);    // Gross Pay
                                c.ConstantColumn(36);    // SSS
                                c.ConstantColumn(46);    // PhilHealth
                                c.ConstantColumn(36);    // Pag-IBIG
                                c.ConstantColumn(45);    // W. Tax
                                c.ConstantColumn(38);    // Others
                                c.ConstantColumn(50);    // Total Ded
                                c.ConstantColumn(52);    // Net Pay
                                // Fixed total: 593 -> Name ~213pt
                            });

                            // ── Table header cells ─────────────────────────
                            void Hdr(string text, uint col = 1, uint row = 1) =>
                                table.Cell().RowSpan(row).ColumnSpan(col)
                                    .Background("#1A3A5C").Padding(3)
                                    .AlignCenter().AlignMiddle()
                                    .Text(text).Bold().FontSize(7).FontColor("#FFFFFF");

                            // Group headers
                            table.Cell().ColumnSpan(3).Background("#1A3A5C").Padding(3)
                                .AlignCenter().Text("EMPLOYEE").Bold().FontSize(7).FontColor("#FFFFFF");
                            table.Cell().ColumnSpan(1).Background("#1A3A5C").Padding(3)
                                .AlignCenter().Text("ATTENDANCE").Bold().FontSize(7).FontColor("#FFFFFF");
                            table.Cell().ColumnSpan(4).Background("#1E6B3A").Padding(3)
                                .AlignCenter().Text("EARNINGS").Bold().FontSize(7).FontColor("#FFFFFF");
                            table.Cell().ColumnSpan(6).Background("#6B1A1A").Padding(3)
                                .AlignCenter().Text("DEDUCTIONS").Bold().FontSize(7).FontColor("#FFFFFF");
                            table.Cell().ColumnSpan(1).Background("#0D6EFD").Padding(3)
                                .AlignCenter().Text("NET").Bold().FontSize(7).FontColor("#FFFFFF");

                            // Sub-headers
                            Hdr("#");
                            Hdr("Emp No");
                            Hdr("Name");
                            Hdr("Days");
                            Hdr("Basic Pay");
                            Hdr("OT Pay");
                            Hdr("Leave Pay");
                            Hdr("Gross Pay");
                            Hdr("SSS");
                            Hdr("PhilHealth");
                            Hdr("Pag-IBIG");
                            Hdr("W. Tax");
                            Hdr("Others");
                            Hdr("Total Ded");
                            Hdr("Net Pay");

                            // ── Data rows ──────────────────────────────────
                            var sorted = records
                                .OrderBy(r => r.Employee.EmployeeNumber)
                                .ToList();

                            for (int i = 0; i < sorted.Count; i++)
                            {
                                var emp = sorted[i].Employee;
                                var pay = sorted[i].Payroll;
                                string rowBg = i % 2 == 0 ? "#FFFFFF" : "#F4F7FF";

                                void Cell(string text, string bg = null, bool bold = false, string color = "#222222") =>
                                    table.Cell().Background(bg ?? rowBg).Padding(3)
                                        .AlignRight().AlignMiddle()
                                        .Text(text)
                                        .Bold()
                                        .FontSize(7.5f)
                                        .FontColor(color);

                                void CellL(string text, string bg = null) =>
                                    table.Cell().Background(bg ?? rowBg).Padding(3)
                                        .AlignLeft().AlignMiddle()
                                        .Text(text).FontSize(7.5f).FontColor("#222222");

                                Cell($"{i + 1}", rowBg);
                                CellL(emp.EmployeeNumber ?? "-");
                                CellL(emp.FullName ?? "-");
                                Cell($"{pay.DaysPresent:N1}");
                                Cell($"{pay.BasicPay:N2}");
                                Cell($"{(pay.RegularOTPay + pay.RestdayOTPay + pay.HolidayOTPay):N2}");
                                Cell($"{0m:N2}");
                                Cell($"{pay.GrossPay:N2}", "#E8F4E8", true, "#155724");
                                Cell($"{pay.SSS:N2}");
                                Cell($"{pay.PhilHealth:N2}");
                                Cell($"{pay.PagIBIG:N2}");
                                Cell($"{0m:N2}");
                                Cell($"{(pay.SSSLoan + pay.CashAdvance + pay.SSSAdjustment + pay.MealLodging):N2}");
                                Cell($"{pay.TotalDeductions:N2}", "#FFE8E8", true, "#721C24");
                                Cell($"{pay.NetPay:N2}", "#E8F4E8", true, "#0D6EFD");
                            }

                            // ── Totals row ─────────────────────────────────

                            void TotalCell(string text, string bg = "#1A3A5C", string color = "#FFFFFF") =>
                                table.Cell().Background(bg).Padding(3)
                                    .AlignRight().AlignMiddle()
                                    .Text(text).Bold().FontSize(7.5f).FontColor(color);

                            // TOTAL label spans 4 columns
                            table.Cell().ColumnSpan(4).Background("#1A3A5C").Padding(3)
                                .AlignRight().AlignMiddle()
                                .Text($"TOTAL ({records.Count} employees)")
                                .Bold().FontSize(7.5f).FontColor("#FFFFFF");
                            TotalCell($"{totalBasic:N2}");
                            TotalCell($"{totalOT:N2}");
                            TotalCell($"{totalLeave:N2}");
                            TotalCell($"{totalGross:N2}", "#1E6B3A");
                            TotalCell($"{totalSSS:N2}");
                            TotalCell($"{totalPH:N2}");
                            TotalCell($"{totalPag:N2}");
                            TotalCell($"{totalTax:N2}");
                            TotalCell($"{totalOther:N2}");
                            TotalCell($"{totalDed:N2}", "#6B1A1A");
                            TotalCell($"{totalNet:N2}", "#0D6EFD");
                        });

                        // ── Summary Totals Table (2-column format) ─────────
                        col.Item().PaddingTop(16).Column(summary =>
                        {
                            // Title
                            summary.Item().Background("#1A3A5C").Padding(6)
                                .Text("SUMMARY OF TOTALS")
                                .Bold().FontSize(10).FontColor("#FFFFFF");

                            summary.Item().Table(tbl =>
                            {
                                tbl.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);   // Left label
                                    c.RelativeColumn(2);   // Left value
                                    c.ConstantColumn(30);  // spacer
                                    c.RelativeColumn(2);   // Right label
                                    c.RelativeColumn(2);   // Right value
                                });

                                void SumRow(string lbl1, decimal val1, string lbl2, decimal val2,
                                    string bg1 = "#F4F7FF", string bg2 = "#F4F7FF",
                                    string col1 = "#222222", string col2 = "#222222")
                                {
                                    tbl.Cell().Background(bg1).Padding(5)
                                        .Text(lbl1).Bold().FontSize(8).FontColor("#444444");
                                    tbl.Cell().Background(bg1).Padding(5).AlignRight()
                                        .Text($"Ph {val1:N2}").Bold().FontSize(8.5f).FontColor(col1);
                                    tbl.Cell().Background("#FFFFFF"); // spacer
                                    tbl.Cell().Background(bg2).Padding(5)
                                        .Text(lbl2).Bold().FontSize(8).FontColor("#444444");
                                    tbl.Cell().Background(bg2).Padding(5).AlignRight()
                                        .Text($"Ph {val2:N2}").Bold().FontSize(8.5f).FontColor(col2);
                                }

                                // Earnings side | Deductions side
                                SumRow("Total Basic Pay", totalBasic,
                                       "Total SSS", totalSSS);
                                SumRow("Total OT Pay", totalOT,
                                       "Total PhilHealth", totalPH,
                                       "#EAEEF8", "#EAEEF8");
                                SumRow("Total Leave Pay", totalLeave,
                                       "Total Pag-IBIG", totalPag);
                                SumRow("", 0,
                                       "Total Withholding Tax", totalTax,
                                       "#FFFFFF", "#EAEEF8");
                                SumRow("", 0,
                                       "Other Deductions", totalOther,
                                       "#FFFFFF", "#FFFFFF");

                                // Gross Pay | Total Deductions (highlighted)
                                tbl.Cell().Background("#D4EDDA").Padding(5)
                                    .Text("GROSS PAY").Bold().FontSize(9).FontColor("#155724");
                                tbl.Cell().Background("#D4EDDA").Padding(5).AlignRight()
                                    .Text($"Ph {totalGross:N2}").Bold().FontSize(10).FontColor("#155724");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().Background("#F8D7DA").Padding(5)
                                    .Text("TOTAL DEDUCTIONS").Bold().FontSize(9).FontColor("#721C24");
                                tbl.Cell().Background("#F8D7DA").Padding(5).AlignRight()
                                    .Text($"Ph {totalDed:N2}").Bold().FontSize(10).FontColor("#721C24");

                                // NET PAY spanning both columns
                                tbl.Cell().ColumnSpan(2).Background("#0D6EFD").Padding(6)
                                    .Text("NET PAY").Bold().FontSize(10).FontColor("#FFFFFF");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().ColumnSpan(2).Background("#0D6EFD").Padding(6).AlignRight()
                                    .Text($"Ph {totalNet:N2}").Bold().FontSize(14).FontColor("#FFFFFF");
                            });

                            // Employees count note
                            summary.Item().PaddingTop(6).AlignRight()
                                .Text($"Total Employees: {records.Count}")
                                .FontSize(8).FontColor("#555555").Bold();
                        });
                    });

                    // ── Footer ────────────────────────────────────────────
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.  |  Page ")
                            .FontSize(7).FontColor("#888888");
                        text.CurrentPageNumber().FontSize(7).FontColor("#888888");
                        text.Span(" of ").FontSize(7).FontColor("#888888");
                        text.TotalPages().FontSize(7).FontColor("#888888");
                    });
                });
            });

            document.GeneratePdf(filePath);
            return filePath;
        }

    }
}