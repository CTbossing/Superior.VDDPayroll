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
                        col.Item().Background("#000000").Padding(5).Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SUMMARY REPORT")
                                .FontSize(11).Bold().FontColor("#FFFFFF");
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(10).Bold().FontColor("#FFFFFF");
                        });
                    });

                    page.Content().PaddingTop(4).Column(col =>
                    {
                        decimal totalBasic = records.Sum(r => r.Payroll.BasicPay);
                        decimal totalOT = records.Sum(r => r.Payroll.RegularOTPay + r.Payroll.RestdayOTPay + r.Payroll.HolidayOTPay + r.Payroll.HolidayRestdayOTPay + r.Payroll.SpecialHolidayOTPay);
                        decimal totalAllow = records.Sum(r => r.Payroll.Allowance);
                        decimal totalOthEar = records.Sum(r => r.Payroll.OtherEarning);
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
                            // A4 landscape ~785pt usable
                            // Fixed cols total: 22+50+22+46+40+40+44+46+34+40+34+40+34+44+48 = 628pt
                            // Relative Name = 785-628 = 157pt
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(22);   // #
                                c.ConstantColumn(50);   // Emp No
                                c.RelativeColumn();     // Name  (~157pt)
                                c.ConstantColumn(22);   // Days
                                c.ConstantColumn(46);   // Basic Pay
                                c.ConstantColumn(40);   // OT Pay
                                c.ConstantColumn(40);   // Allowance
                                c.ConstantColumn(44);   // Other Earn
                                c.ConstantColumn(46);   // Gross Pay
                                c.ConstantColumn(34);   // SSS
                                c.ConstantColumn(40);   // PhilHealth
                                c.ConstantColumn(34);   // PagIBIG
                                c.ConstantColumn(40);   // W. Tax
                                c.ConstantColumn(34);   // Others
                                c.ConstantColumn(44);   // Total Ded
                                c.ConstantColumn(48);   // Net Pay
                            });

                            // Helper — single header cell, no rowspan
                            void H(string t, uint cs = 1, string bg = "#000000") =>
                                table.Cell().ColumnSpan(cs).Background(bg)
                                    .PaddingVertical(2).PaddingHorizontal(2)
                                    .AlignCenter().AlignMiddle()
                                    .Text(t).Bold().FontSize(5.5f).FontColor("#FFFFFF");

                            // ── Row 1: Group spans ─────────────────────────
                            // # | Employee(2) | Days | Earnings(5) | Deductions(6) | Net
                            H("#");
                            H("EMPLOYEE", 2);
                            H("DAYS");
                            H("EARNINGS", 5, "#000000");
                            H("DEDUCTIONS", 6, "#000000");
                            H("NET", 1, "#000000");

                            // ── Row 2: Sub-headers ─────────────────────────
                            H("No."); H("Emp No"); H("Name"); H("Days");
                            H("Basic Pay"); H("OT Pay"); H("Allow."); H("Other Earn."); H("Gross Pay");
                            H("SSS"); H("PhilHlth"); H("Pag-IBIG"); H("W. Tax"); H("Others"); H("Total Ded");
                            H("Net Pay", 1, "#000000");

                            // ── Data rows ──────────────────────────────────
                            var sorted = records.OrderBy(r => r.Employee.EmployeeNumber).ToList();
                            for (int i = 0; i < sorted.Count; i++)
                            {
                                var emp = sorted[i].Employee;
                                var pay = sorted[i].Payroll;
                                string bg = i % 2 == 0 ? "#FFFFFF" : "#F7F7F7";

                                void C(string t, string b = null, string fc = "#000000") =>
                                    table.Cell().Background(b ?? bg)
                                        .PaddingVertical(2).PaddingHorizontal(2)
                                        .AlignRight().AlignMiddle()
                                        .Text(t).FontSize(6f).FontColor(fc);
                                void CL(string t) =>
                                    table.Cell().Background(bg)
                                        .PaddingVertical(2).PaddingHorizontal(2)
                                        .AlignLeft().AlignMiddle()
                                        .Text(t).FontSize(6f).FontColor("#000000");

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
                                C($"{pay.GrossPay:N2}", "#EEEEEE", "#000000");
                                CZ(pay.SSS);
                                CZ(pay.PhilHealth);
                                CZ(pay.PagIBIG);
                                CZ(pay.WithholdingTax);
                                CZ(pay.SSSLoan + pay.CashAdvance + pay.SSSAdjustment + pay.MealLodging + pay.DeductionAdjustment - pay.SSSRefund);
                                C($"{pay.TotalDeductions:N2}", "#EEEEEE", "#000000");
                                C($"{pay.NetPay:N2}", "#EEEEEE", "#000000");
                            }

                            // ── Totals row ─────────────────────────────────
                            void TC(string t, string bg = "#000000") =>
                                table.Cell().Background(bg)
                                    .PaddingVertical(2).PaddingHorizontal(2)
                                    .AlignRight().AlignMiddle()
                                    .Text(t).Bold().FontSize(6f).FontColor("#FFFFFF");

                            table.Cell().ColumnSpan(4).Background("#000000")
                                .PaddingVertical(2).PaddingHorizontal(4)
                                .AlignRight().AlignMiddle()
                                .Text($"TOTAL ({records.Count} employees)")
                                .Bold().FontSize(6f).FontColor("#FFFFFF");
                            TC($"{totalBasic:N2}");
                            TC($"{totalOT:N2}");
                            TC($"{totalAllow:N2}");
                            TC($"{totalOthEar:N2}");
                            TC($"{totalGross:N2}", "#000000");
                            TC($"{totalSSS:N2}");
                            TC($"{totalPH:N2}");
                            TC($"{totalPag:N2}");
                            TC($"{totalTax:N2}");
                            TC($"{totalOthDed:N2}");
                            TC($"{totalDed:N2}", "#000000");
                            TC($"{totalNet:N2}", "#000000");
                        });

                        // ── Summary box ───────────────────────────────────
                        col.Item().PaddingTop(8).Column(summary =>
                        {
                            summary.Item().Background("#000000").Padding(4)
                                .Text("SUMMARY OF TOTALS")
                                .Bold().FontSize(7).FontColor("#FFFFFF");

                            summary.Item().Table(tbl =>
                            {
                                tbl.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2); c.RelativeColumn(2);
                                    c.ConstantColumn(20);
                                    c.RelativeColumn(2); c.RelativeColumn(2);
                                });

                                void SR(string l1, decimal v1, string l2, decimal v2,
                                    string b1 = "#F7F7F7", string b2 = "#F7F7F7",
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
                                SR("Total OT Pay", totalOT, "Total PhilHealth", totalPH, "#EEEEEE", "#EEEEEE");
                                SR("Total Allowance", totalAllow, "Total Pag-IBIG", totalPag);
                                SR("Total Other Earning", totalOthEar, "Total Withholding Tax", totalTax, "#EEEEEE", "#EEEEEE");
                                SR("", 0m, "Other Deductions", totalOthDed, "#FFFFFF");

                                tbl.Cell().Background("#E0E0E0").Padding(4)
                                    .Text("GROSS PAY").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().Background("#E0E0E0").Padding(4).AlignRight()
                                    .Text($"Ph {totalGross:N2}").Bold().FontSize(9).FontColor("#000000");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().Background("#E0E0E0").Padding(4)
                                    .Text("TOTAL DEDUCTIONS").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().Background("#E0E0E0").Padding(4).AlignRight()
                                    .Text($"Ph {totalDed:N2}").Bold().FontSize(9).FontColor("#000000");

                                tbl.Cell().ColumnSpan(2).Background("#000000").Padding(5)
                                    .Text("NET PAY").Bold().FontSize(9).FontColor("#FFFFFF");
                                tbl.Cell().Background("#FFFFFF");
                                tbl.Cell().ColumnSpan(2).Background("#000000").Padding(5).AlignRight()
                                    .Text($"Ph {totalNet:N2}").Bold().FontSize(12).FontColor("#FFFFFF");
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