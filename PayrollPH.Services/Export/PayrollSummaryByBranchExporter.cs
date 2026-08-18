using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PayrollPH.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PayrollPH.Services.Export
{
    public static class PayrollSummaryByBranchExporter
    {
        public static string Export(
            List<(Employee Employee, PayrollResult Payroll)> records,
            int year, int month,
            string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            // Group by branch; blank/null branch → "(No Branch)"
            var groups = records
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Employee.Branch) ? "(No Branch)" : r.Employee.Branch)
                .OrderBy(g => g.Key)
                .ToList();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(10);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(6));

                    page.Header().Column(col =>
                    {
                        col.Item().PaddingBottom(2).Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SUMMARY REPORT — BY BRANCH")
                                .FontSize(11).Bold();
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(10).Bold();
                        });
                        col.Item().BorderBottom(0.5f).BorderColor("#AAAAAA");
                    });

                    page.Content().PaddingTop(4).Column(col =>
                    {
                        var periods = records.Select(r => r.Payroll.Period).Distinct().OrderBy(p => p).ToList();
                        bool multiPeriod = periods.Count > 1;

                        foreach (var p in periods)
                        {
                            var periodRecords = records.Where(r => r.Payroll.Period == p).ToList();

                            if (multiPeriod)
                                col.Item().PaddingTop(8).PaddingBottom(2)
                                    .BorderBottom(1).BorderColor("#000000")
                                    .Text($"PERIOD {p}").FontSize(9).Bold();

                            var periodGroups = periodRecords
                                .GroupBy(r => string.IsNullOrWhiteSpace(r.Employee.Branch) ? "(No Branch)" : r.Employee.Branch)
                                .OrderBy(g => g.Key)
                                .ToList();

                            foreach (var group in periodGroups)
                            {
                                string branchName = group.Key;
                                var branchRecords = group.ToList();

                                // ── Branch header ──────────────────────────
                                col.Item().PaddingTop(10).Row(row =>
                                {
                                    row.RelativeItem().Text($"Branch: {branchName}")
                                        .FontSize(8).Bold();
                                    row.ConstantItem(120).AlignRight()
                                        .Text($"{branchRecords.Count} employee(s)")
                                        .FontSize(7).FontColor("#444444");
                                });

                                BuildBranchTable(col, branchRecords);
                            }

                            if (multiPeriod)
                            {
                                col.Item().PaddingTop(6).Text($"Period {p} — Subtotal (All Branches)")
                                    .FontSize(8).Bold();
                                BuildGrandTotals(col, periodRecords, periodGroups.Count);
                            }
                        }

                        // ── Grand Total (whole month) ─────────────────────────
                        col.Item().PaddingTop(12)
                            .Text("Grand Total — All Branches" + (multiPeriod ? " & Periods" : ""))
                            .FontSize(9).Bold();

                        BuildGrandTotals(col, records, groups.Count);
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

        private static void BuildBranchTable(
            ColumnDescriptor col,
            List<(Employee Employee, PayrollResult Payroll)> records)
        {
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

                void H(string t, uint cs = 1, string bg = "#FFFFFF") =>
                    table.Cell().ColumnSpan(cs).Background(bg)
                        .BorderBottom(0.5f).BorderColor("#000000")
                        .PaddingVertical(2).PaddingHorizontal(2)
                        .AlignCenter().AlignMiddle()
                        .Text(t).Bold().FontSize(5f).FontColor("#000000");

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
                    C($"{pay.GrossPay:N2}", "#FFFFFF");
                    CZ(pay.SSS);
                    CZ(pay.PhilHealth);
                    CZ(pay.PagIBIG);
                    CZ(pay.WithholdingTax);
                    CZ(pay.SSSLoan + pay.CashAdvance + pay.SSSAdjustment + pay.MealLodging + pay.DeductionAdjustment - pay.SSSRefund);
                    C($"{pay.TotalDeductions:N2}", "#FFFFFF");
                    C($"{pay.NetPay:N2}", "#FFFFFF");
                }

                // Branch subtotal row
                void TC(string t) =>
                    table.Cell()
                        .BorderTop(0.5f).BorderColor("#000000")
                        .PaddingVertical(2).PaddingHorizontal(2)
                        .AlignRight().AlignMiddle()
                        .Text(t).Bold().FontSize(5.5f).FontColor("#000000");

                table.Cell().ColumnSpan(4)
                    .BorderTop(0.5f).BorderColor("#000000")
                    .PaddingVertical(2).PaddingHorizontal(4)
                    .AlignRight().AlignMiddle()
                    .Text($"Subtotal ({records.Count})")
                    .Bold().FontSize(6f).FontColor("#000000");
                TC($"{records.Sum(r => r.Payroll.BasicPay):N2}");
                TC($"{records.Sum(r => r.Payroll.RegularOTPay + r.Payroll.RestdayOTPay + r.Payroll.HolidayOTPay + r.Payroll.HolidayRestdayOTPay + r.Payroll.SpecialHolidayOTPay):N2}");
                TC($"{records.Sum(r => r.Payroll.Allowance):N2}");
                TC($"{records.Sum(r => r.Payroll.OtherEarning):N2}");
                TC($"{records.Sum(r => r.Payroll.LongevityPay):N2}");
                TC($"{records.Sum(r => r.Payroll.HolidayPay):N2}");
                TC($"{records.Sum(r => r.Payroll.SpecialHolidayPay):N2}");
                TC($"{records.Sum(r => r.Payroll.NightDifferentialPay):N2}");
                TC($"{records.Sum(r => r.Payroll.EarnAdjustment):N2}");
                TC($"{records.Sum(r => r.Payroll.GrossPay):N2}");
                TC($"{records.Sum(r => r.Payroll.SSS):N2}");
                TC($"{records.Sum(r => r.Payroll.PhilHealth):N2}");
                TC($"{records.Sum(r => r.Payroll.PagIBIG):N2}");
                TC($"{records.Sum(r => r.Payroll.WithholdingTax):N2}");
                TC($"{records.Sum(r => r.Payroll.SSSLoan + r.Payroll.CashAdvance + r.Payroll.SSSAdjustment + r.Payroll.MealLodging + r.Payroll.DeductionAdjustment - r.Payroll.SSSRefund):N2}");
                TC($"{records.Sum(r => r.Payroll.TotalDeductions):N2}");
                TC($"{records.Sum(r => r.Payroll.NetPay):N2}");
            });
        }

        private static void BuildGrandTotals(
            ColumnDescriptor col,
            List<(Employee Employee, PayrollResult Payroll)> all,
            int branchCount)
        {
            decimal totalBasic = all.Sum(r => r.Payroll.BasicPay);
            decimal totalOT    = all.Sum(r => r.Payroll.RegularOTPay + r.Payroll.RestdayOTPay + r.Payroll.HolidayOTPay + r.Payroll.HolidayRestdayOTPay + r.Payroll.SpecialHolidayOTPay);
            decimal totalAllow = all.Sum(r => r.Payroll.Allowance);
            decimal totalOthEar = all.Sum(r => r.Payroll.OtherEarning);
            decimal totalGross  = all.Sum(r => r.Payroll.GrossPay);
            decimal totalSSS    = all.Sum(r => r.Payroll.SSS);
            decimal totalPH     = all.Sum(r => r.Payroll.PhilHealth);
            decimal totalPag    = all.Sum(r => r.Payroll.PagIBIG);
            decimal totalTax    = all.Sum(r => r.Payroll.WithholdingTax);
            decimal totalOthDed = all.Sum(r => r.Payroll.SSSLoan + r.Payroll.CashAdvance + r.Payroll.SSSAdjustment + r.Payroll.MealLodging + r.Payroll.DeductionAdjustment - r.Payroll.SSSRefund);
            decimal totalDed    = all.Sum(r => r.Payroll.TotalDeductions);
            decimal totalNet    = all.Sum(r => r.Payroll.NetPay);

            col.Item().PaddingTop(4).Table(tbl =>
            {
                tbl.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(2); c.RelativeColumn(2);
                    c.ConstantColumn(20);
                    c.RelativeColumn(2); c.RelativeColumn(2);
                });

                void SR(string l1, decimal v1, string l2, decimal v2)
                {
                    tbl.Cell().Padding(3).Text(l1).FontSize(6.5f).FontColor("#444444");
                    tbl.Cell().Padding(3).AlignRight()
                        .Text(v1 == 0m && string.IsNullOrEmpty(l1) ? "" : $"Ph {v1:N2}").FontSize(7f);
                    tbl.Cell();
                    tbl.Cell().Padding(3).Text(l2).FontSize(6.5f).FontColor("#444444");
                    tbl.Cell().Padding(3).AlignRight()
                        .Text($"Ph {v2:N2}").FontSize(7f);
                }

                SR("Total Basic Pay",     totalBasic,  "Total SSS",            totalSSS);
                SR("Total OT Pay",        totalOT,     "Total PhilHealth",      totalPH);
                SR("Total Allowance",     totalAllow,  "Total Pag-IBIG",        totalPag);
                SR("Total Other Earning", totalOthEar, "Total Withholding Tax", totalTax);
                SR("",                    0m,          "Other Deductions",      totalOthDed);

                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4)
                    .Text("Gross Pay").Bold().FontSize(8);
                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4).AlignRight()
                    .Text($"Ph {totalGross:N2}").Bold().FontSize(9);
                tbl.Cell().BorderTop(0.5f).BorderColor("#000000");
                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4)
                    .Text("Total Deductions").Bold().FontSize(8);
                tbl.Cell().BorderTop(0.5f).BorderColor("#000000").Padding(4).AlignRight()
                    .Text($"Ph {totalDed:N2}").Bold().FontSize(9);

                tbl.Cell().ColumnSpan(2).Padding(4)
                    .Text("Net Pay").Bold().FontSize(9);
                tbl.Cell();
                tbl.Cell().ColumnSpan(2).Padding(4).AlignRight()
                    .Text($"Ph {totalNet:N2}").Bold().FontSize(12);
            });

            col.Item().PaddingTop(4).AlignRight()
                .Text($"Total Employees: {all.Count}  |  Branches: {branchCount}")
                .FontSize(6.5f).FontColor("#444444").Bold();
        }
    }
}
