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

            // Month-wide totals for the summary box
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
            decimal totalSSSLoan = records.Sum(r => r.Payroll.SSSLoan);
            decimal totalCashAdvance = records.Sum(r => r.Payroll.CashAdvance);
            decimal totalSSSAdj = records.Sum(r => r.Payroll.SSSAdjustment);
            decimal totalMealLodging = records.Sum(r => r.Payroll.MealLodging);
            decimal totalDeductAdj = records.Sum(r => r.Payroll.DeductionAdjustment);
            decimal totalSSSRefund = records.Sum(r => r.Payroll.SSSRefund);
            decimal totalDed = records.Sum(r => r.Payroll.TotalDeductions);
            decimal totalNet = records.Sum(r => r.Payroll.NetPay);

            // One section per period (Period 1, Period 2, …)
            var periods = records.Select(r => r.Payroll.Period).Distinct().OrderBy(p => p).ToList();
            bool multiPeriod = periods.Count > 1;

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
                        foreach (var p in periods)
                        {
                            var recs = records.Where(r => r.Payroll.Period == p).ToList();
                            if (multiPeriod)
                                col.Item().PaddingTop(6).PaddingBottom(1)
                                    .Text($"Period {p}").Bold().FontSize(8).FontColor("#000000");
                            BuildTable(col, recs, multiPeriod);
                        }

                        if (multiPeriod)
                        {
                            col.Item().PaddingTop(5).BorderTop(1).BorderColor("#000000").PaddingTop(3).Row(row =>
                            {
                                row.RelativeItem().Text($"MONTH GRAND TOTAL — {records.Count} slip(s), {monthName}")
                                    .Bold().FontSize(7).FontColor("#000000");
                                row.ConstantItem(300).AlignRight()
                                    .Text($"Gross Ph {totalGross:N2}    Ded Ph {totalDed:N2}    Net Ph {totalNet:N2}")
                                    .Bold().FontSize(7).FontColor("#000000");
                            });
                        }

                        // ── Summary box (month totals) ─────────────────────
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

                                void SR(string l1, decimal v1, string l2, decimal v2)
                                {
                                    tbl.Cell().Padding(3).Text(l1).Bold().FontSize(6.5f).FontColor("#444444");
                                    tbl.Cell().Padding(3).AlignRight()
                                        .Text(string.IsNullOrEmpty(l1) ? "" : $"Ph {v1:N2}").Bold().FontSize(7f).FontColor("#000000");
                                    tbl.Cell();
                                    tbl.Cell().Padding(3).Text(l2).Bold().FontSize(6.5f).FontColor("#444444");
                                    tbl.Cell().Padding(3).AlignRight()
                                        .Text($"Ph {v2:N2}").Bold().FontSize(7f).FontColor("#000000");
                                }

                                SR("Total Basic Pay", totalBasic, "Total SSS", totalSSS);
                                SR("Total OT Pay", totalOT, "Total PhilHealth", totalPH);
                                SR("Total Allowance", totalAllow, "Total Pag-IBIG", totalPag);
                                SR("Total Other Earning", totalOthEar, "Total Withholding Tax", totalTax);
                                SR("Total Longevity", totalLongevity, "Total SSS Loan", totalSSSLoan);
                                SR("Total Holiday Pay", totalHoliday, "Total Cash Advance", totalCashAdvance);
                                SR("Total Special Holiday", totalSpecHol, "Total SSS Adjustment", totalSSSAdj);
                                SR("Total Night Diff.", totalNightDiff, "Total Meal & Lodging", totalMealLodging);
                                SR("Total Earn Adjustment", totalEarnAdj, "Total Deduction Adjustment", totalDeductAdj);
                                SR("", 0m, "Less: SSS Refund", totalSSSRefund);

                                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4)
                                    .Text("GROSS PAY").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4).AlignRight()
                                    .Text($"Ph {totalGross:N2}").Bold().FontSize(9).FontColor("#000000");
                                tbl.Cell();
                                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4)
                                    .Text("TOTAL DEDUCTIONS").Bold().FontSize(8).FontColor("#000000");
                                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4).AlignRight()
                                    .Text($"Ph {totalDed:N2}").Bold().FontSize(9).FontColor("#000000");

                                tbl.Cell().ColumnSpan(2).BorderTop(1).BorderColor("#000000").Padding(5)
                                    .Text("NET PAY").Bold().FontSize(9).FontColor("#000000");
                                tbl.Cell();
                                tbl.Cell().ColumnSpan(2).BorderTop(1).BorderColor("#000000").Padding(5).AlignRight()
                                    .Text($"Ph {totalNet:N2}").Bold().FontSize(12).FontColor("#000000");
                            });

                            summary.Item().PaddingTop(4).AlignRight()
                                .Text($"Total Employees: {records.Select(r => r.Employee.EmployeeId).Distinct().Count()}")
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

        // Renders one 21-column table (headers + rows + subtotal) for the given records.
        private static void BuildTable(
            ColumnDescriptor col,
            List<(Employee Employee, PayrollResult Payroll)> records,
            bool asSubtotal)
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

                void H(string t, uint cs = 1) =>
                    table.Cell().ColumnSpan(cs)
                        .BorderBottom(0.5f).BorderColor("#000000")
                        .PaddingVertical(2).PaddingHorizontal(2)
                        .AlignCenter().AlignMiddle()
                        .Text(t).Bold().FontSize(5f).FontColor("#000000");

                // Group spans + sub-headers
                H("#"); H("EMPLOYEE", 2); H("DAYS");
                H("EARNINGS", 10); H("DEDUCTIONS", 6); H("NET");

                H("No."); H("Emp No"); H("Name"); H("Days");
                H("Basic Pay"); H("OT Pay"); H("Allow."); H("Other Earn.");
                H("Longev."); H("Reg Hol"); H("Spec Hol"); H("N.Diff"); H("Earn Adj"); H("Gross Pay");
                H("SSS"); H("PhilHlth"); H("Pag-IBIG"); H("W. Tax"); H("Others"); H("Total Ded");
                H("Net Pay");

                var sorted = records.OrderBy(r => r.Employee.Surname).ThenBy(r => r.Employee.FirstName).ToList();
                for (int i = 0; i < sorted.Count; i++)
                {
                    var emp = sorted[i].Employee;
                    var pay = sorted[i].Payroll;

                    void C(string t) =>
                        table.Cell().PaddingVertical(2).PaddingHorizontal(2)
                            .AlignRight().AlignMiddle().Text(t).FontSize(5.5f).FontColor("#000000");
                    void CL(string t) =>
                        table.Cell().PaddingVertical(2).PaddingHorizontal(2)
                            .AlignLeft().AlignMiddle().Text(t).FontSize(5.5f).FontColor("#000000");
                    void CZ(decimal v) => C(v == 0m ? "" : $"{v:N2}");

                    C($"{i + 1}");
                    CL(emp.EmployeeNumber ?? "-");
                    CL(emp.FullNameLastFirst ?? "-");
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
                    C($"{pay.GrossPay:N2}");
                    CZ(pay.SSS);
                    CZ(pay.PhilHealth);
                    CZ(pay.PagIBIG);
                    CZ(pay.WithholdingTax);
                    CZ(pay.SSSLoan + pay.CashAdvance + pay.SSSAdjustment + pay.MealLodging + pay.DeductionAdjustment - pay.SSSRefund);
                    C($"{pay.TotalDeductions:N2}");
                    C($"{pay.NetPay:N2}");
                }

                void TC(string t) =>
                    table.Cell().BorderTop(0.5f).BorderColor("#000000")
                        .PaddingVertical(2).PaddingHorizontal(2)
                        .AlignRight().AlignMiddle().Text(t).Bold().FontSize(5.5f).FontColor("#000000");

                string label = asSubtotal ? $"SUBTOTAL ({records.Count})" : $"TOTAL ({records.Count} employees)";
                table.Cell().ColumnSpan(4).BorderTop(0.5f).BorderColor("#000000")
                    .PaddingVertical(2).PaddingHorizontal(4)
                    .AlignRight().AlignMiddle()
                    .Text(label).Bold().FontSize(6f).FontColor("#000000");
                TC($"{totalBasic:N2}"); TC($"{totalOT:N2}"); TC($"{totalAllow:N2}"); TC($"{totalOthEar:N2}");
                TC($"{totalLongevity:N2}"); TC($"{totalHoliday:N2}"); TC($"{totalSpecHol:N2}"); TC($"{totalNightDiff:N2}"); TC($"{totalEarnAdj:N2}"); TC($"{totalGross:N2}");
                TC($"{totalSSS:N2}"); TC($"{totalPH:N2}"); TC($"{totalPag:N2}"); TC($"{totalTax:N2}"); TC($"{totalOthDed:N2}"); TC($"{totalDed:N2}");
                TC($"{totalNet:N2}");
            });
        }
    }
}
