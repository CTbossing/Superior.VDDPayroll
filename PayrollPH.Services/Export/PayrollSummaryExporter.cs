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
                    page.Margin(10);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(6));

                    page.Header().Column(col =>
                    {
                        col.Item().PaddingBottom(3).BorderBottom(1).BorderColor("#000000").Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SUMMARY REPORT")
                                .FontSize(11).Bold().FontColor("#000000");
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(10).Bold().FontColor("#000000");
                        });
                    });

                    page.Content().PaddingTop(4).Column(col =>
                    {
                        decimal totalBasic = records.Sum(r => r.Payroll.BasicPay);
                        decimal totalOT = records.Sum(r => r.Payroll.RegularOTPay + r.Payroll.RestdayOTPay + r.Payroll.HolidayOTPay + r.Payroll.HolidayRestdayOTPay + r.Payroll.SpecialHolidayOTPay);
                        decimal totalAllow = records.Sum(r => r.Payroll.Allowance);
                        decimal totalOthEar = records.Sum(r => r.Payroll.OtherEarning);
                        decimal totalLongevity = records.Sum(r => r.Payroll.LongevityPay);
                        decimal totalHoliday = records.Sum(r => r.Payroll.HolidayPay);
                        decimal totalSpecHol = records.Sum(r => r.Payroll.SpecialHolidayPay);
                        decimal totalNightDiff = records.Sum(r => r.Payroll.NightDifferentialPay);
                        decimal totalEarnAdj = records.Sum(r => r.Payroll.EarnAdjustment);
                        decimal totalGross = records.Sum(r => r.Payroll.GrossPay);
                        decimal totalSSS = records.Sum(r => r.Payroll.SSS);
                        decimal totalPH = records.Sum(r => r.Payroll.PhilHealth);
                        decimal totalPag = records.Sum(r => r.Payroll.PagIBIG);
                        decimal totalTax = records.Sum(r => r.Payroll.WithholdingTax);
                        decimal totalOthDed = records.Sum(r => r.Payroll.SSSLoan + r.Payroll.CashAdvance + r.Payroll.SSSAdjustment + r.Payroll.MealLodging + r.Payroll.DeductionAdjustment - r.Payroll.SSSRefund);
                        decimal totalDed = records.Sum(r => r.Payroll.TotalDeductions);
                        decimal totalNet = records.Sum(r => r.Payroll.NetPay);

                        col.Item().Table(table =>
                        {
                            // A4 landscape ~822pt usable. 20 constant cols + relative Name.
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(16);   // #
                                c.ConstantColumn(42);   // Emp No
                                c.RelativeColumn();     // Name
                                c.ConstantColumn(18);   // Days
                                c.ConstantColumn(38);   // Basic Pay
                                c.ConstantColumn(34);   // OT Pay
                                c.ConstantColumn(34);   // Allowance
                                c.ConstantColumn(34);   // Other Earn
                                c.ConstantColumn(34);   // Longevity
                                c.ConstantColumn(32);   // Reg. Holiday
                                c.ConstantColumn(32);   // Spec. Holiday
                                c.ConstantColumn(32);   // Night Diff
                                c.ConstantColumn(34);   // Earn Adj
                                c.ConstantColumn(40);   // Gross Pay
                                c.ConstantColumn(30);   // SSS
                                c.ConstantColumn(34);   // PhilHealth
                                c.ConstantColumn(32);   // PagIBIG
                                c.ConstantColumn(34);   // W. Tax
                                c.ConstantColumn(32);   // Others
                                c.ConstantColumn(40);   // Total Ded
                                c.ConstantColumn(42);   // Net Pay
                            });

                            // Helper — single header cell, no rowspan
                            void H(string t, uint cs = 1, string bg = "#FFFFFF") =>
                                table.Cell().ColumnSpan(cs).Background(bg)
                                    .BorderBottom(0.5f).BorderColor("#000000")
                                    .PaddingVertical(2).PaddingHorizontal(2)
                                    .AlignCenter().AlignMiddle()
                                    .Text(t).Bold().FontSize(5f).FontColor("#000000");

                            // ── Row 1: Group spans ─────────────────────────
                            // # | Employee(2) | Days | Earnings(10) | Deductions(6) | Net
                            H("#", 1, "#FFFFFF");
                            H("EMPLOYEE", 2, "#FFFFFF");
                            H("DAYS", 1, "#FFFFFF");
                            H("EARNINGS", 10, "#FFFFFF");
                            H("DEDUCTIONS", 6, "#FFFFFF");
                            H("NET", 1, "#FFFFFF");

                            // ── Row 2: Sub-headers ─────────────────────────
                            H("No."); H("Emp No"); H("Name"); H("Days");
                            H("Basic Pay"); H("OT Pay"); H("Allow."); H("Other Earn.");
                            H("Longev."); H("Reg Hol"); H("Spec Hol"); H("N.Diff"); H("Earn Adj"); H("Gross Pay");
                            H("SSS"); H("PhilHlth"); H("Pag-IBIG"); H("W. Tax"); H("Others"); H("Total Ded");
                            H("Net Pay");

                            // ── Data rows ──────────────────────────────────
                            var sorted = records.OrderBy(r => r.Employee.EmployeeNumber).ToList();
                            for (int i = 0; i < sorted.Count; i++)
                            {
                                var emp = sorted[i].Employee;
                                var pay = sorted[i].Payroll;
                                string bg = i % 2 == 0 ? "#FFFFFF" : "#FFFFFF";

                                void C(string t, string b = null, string fc = "#000000") =>
                                    table.Cell().Background(b ?? bg)
                                        .PaddingVertical(2).PaddingHorizontal(2)
                                        .AlignRight().AlignMiddle()
                                        .Text(t).FontSize(5.5f).FontColor(fc);
                                void CL(string t) =>
                                    table.Cell().Background(bg)
                                        .PaddingVertical(2).PaddingHorizontal(2)
                                        .AlignLeft().AlignMiddle()
                                        .Text(t).FontSize(5.5f).FontColor("#000000");

                                // Zero amounts print as blank cells
                                void CZ(decimal v) => C(v == 0m ? "" : $"{v:N2}");

                                C($"{i + 1}");
                                CL(emp.EmployeeNumber ?? "-");
                                CL(emp.FullName ?? "-");
                                C($"{pay.DaysPresent:N1}");
                                CZ(pay.BasicPay);
                                CZ(pay.RegularOTPay + pay.RestdayOTPay + pay.HolidayOTPay + pay.HolidayRestdayOTPay + pay.SpecialHolidayOTPay);
                                CZ(pay.Allowance);
                                CZ(pay.OtherEarning);
                                CZ(pay.LongevityPay);
                                CZ(pay.HolidayPay);
                                CZ(pay.SpecialHolidayPay);
                                CZ(pay.NightDifferentialPay);
                                CZ(pay.EarnAdjustment);
                                C($"{pay.GrossPay:N2}", "#FFFFFF", "#000000");
                                CZ(pay.SSS);
                                CZ(pay.PhilHealth);
                                CZ(pay.PagIBIG);
                                CZ(pay.WithholdingTax);
                                CZ(pay.SSSLoan + pay.CashAdvance + pay.SSSAdjustment + pay.MealLodging + pay.DeductionAdjustment - pay.SSSRefund);
                                C($"{pay.TotalDeductions:N2}", "#FFFFFF", "#000000");
                                C($"{pay.NetPay:N2}", "#FFFFFF", "#000000");
                            }

                            // ── Totals row ─────────────────────────────────
                            void TC(string t, string bg = "#FFFFFF") =>
                                table.Cell().Background(bg)
                                    .BorderTop(0.5f).BorderColor("#000000")
                                    .PaddingVertical(2).PaddingHorizontal(2)
                                    .AlignRight().AlignMiddle()
                                    .Text(t).Bold().FontSize(5.5f).FontColor("#000000");

                            table.Cell().ColumnSpan(4).Background("#FFFFFF")
                                .BorderTop(0.5f).BorderColor("#000000")
                                .PaddingVertical(2).PaddingHorizontal(4)
                                .AlignRight().AlignMiddle()
                                .Text($"TOTAL ({records.Count} employees)")
                                .Bold().FontSize(6f).FontColor("#000000");
                            TC($"{totalBasic:N2}");
                            TC($"{totalOT:N2}");
                            TC($"{totalAllow:N2}");
                            TC($"{totalOthEar:N2}");
                            TC($"{totalLongevity:N2}");
                            TC($"{totalHoliday:N2}");
                            TC($"{totalSpecHol:N2}");
                            TC($"{totalNightDiff:N2}");
                            TC($"{totalEarnAdj:N2}");
                            TC($"{totalGross:N2}", "#FFFFFF");
                            TC($"{totalSSS:N2}");
                            TC($"{totalPH:N2}");
                            TC($"{totalPag:N2}");
                            TC($"{totalTax:N2}");
                            TC($"{totalOthDed:N2}");
                            TC($"{totalDed:N2}", "#FFFFFF");
                            TC($"{totalNet:N2}", "#FFFFFF");
                        });

                        // ── Summary box ───────────────────────────────────
                        col.Item().PaddingTop(8).Column(summary =>
                        {
                            summary.Item().PaddingBottom(2).BorderBottom(1).BorderColor("#000000")
                                .Text("SUMMARY OF TOTALS")
                                .Bold().FontSize(7).FontColor("#000000");

                            summary.Item().Table(tbl =>
                            {
                                tbl.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2); c.RelativeColumn(2);
                                    c.ConstantColumn(20);
                                    c.RelativeColumn(2); c.RelativeColumn(2);
                                });

                                void SR(string l1, decimal v1, string l2, decimal v2,
                                    string b1 = "#FFFFFF", string b2 = "#FFFFFF",
                                    string c1 = "#000000", string c2 = "#000000")
                                {
                                    tbl.Cell().Background(b1).Padding(3).Text(l1).Bold().FontSize(6.5f).FontColor("#444444");
                                    tbl.Cell().Background(b1).Padding(3).AlignRight()
                                        .Text($"Ph {v1:N2}").Bold().FontSize(7f).FontColor(c1);
                                    tbl.Cell().Background("#FFFFFF");
                                    tbl.Cell().Background(b2).Padding(3).Text(l2).Bold().FontSize(6.5f).FontColor("#444444");
                                    tbl.Cell().Background(b2).Padding(3).AlignRight()
                                        .Text($"Ph {v2:N2}").Bold().FontSize(7f).FontColor(c2);
                                }

                                SR("Total Basic Pay", totalBasic, "Total SSS", totalSSS);
                                SR("Total OT Pay", totalOT, "Total PhilHealth", totalPH, "#FFFFFF", "#FFFFFF");
                                SR("Total Allowance", totalAllow, "Total Pag-IBIG", totalPag);
                                SR("Total Other Earning", totalOthEar, "Total Withholding Tax", totalTax, "#FFFFFF", "#FFFFFF");
                                SR("", 0m, "Other Deductions", totalOthDed, "#FFFFFF");

                                tbl.Cell().Background("#FFFFFF").Padding(4)
                                    .Text("GROSS PAY").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().Background("#FFFFFF").Padding(4).AlignRight()
                                    .Text($"Ph {totalGross:N2}").Bold().FontSize(9).FontColor("#000000");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().Background("#FFFFFF").Padding(4)
                                    .Text("TOTAL DEDUCTIONS").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().Background("#FFFFFF").Padding(4).AlignRight()
                                    .Text($"Ph {totalDed:N2}").Bold().FontSize(9).FontColor("#000000");

                                tbl.Cell().ColumnSpan(2).Background("#FFFFFF").Padding(5)
                                    .Text("NET PAY").Bold().FontSize(9).FontColor("#000000");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().ColumnSpan(2).Background("#FFFFFF").Padding(5).AlignRight()
                                    .Text($"Ph {totalNet:N2}").Bold().FontSize(12).FontColor("#000000");
                            });

                            summary.Item().PaddingTop(4).AlignRight()
                                .Text($"Total Employees: {records.Count}")
                                .FontSize(6.5f).FontColor("#444444").Bold();
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.  |  Page ")
                            .FontSize(6).FontColor("#666666");
                        text.CurrentPageNumber().FontSize(6).FontColor("#666666");
                        text.Span(" of ").FontSize(6).FontColor("#666666");
                        text.TotalPages().FontSize(6).FontColor("#666666");
                    });
                });
            });

            document.GeneratePdf(filePath);
            return filePath;
        }
    }
}