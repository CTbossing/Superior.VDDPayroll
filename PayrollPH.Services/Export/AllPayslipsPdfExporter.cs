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
    public static class AllPayslipsPdfExporter
    {
        public static string Export(
            List<(Employee Employee, PayrollResult Payroll)> records,
            int year, int month,
            string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            // One section per period; slips within a period sorted by surname
            var periods = records.Select(r => r.Payroll.Period).Distinct().OrderBy(p => p).ToList();
            bool multiPeriod = periods.Count > 1;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(10);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(6.5f));

                    page.Content().Column(col =>
                    {
                        foreach (var p in periods)
                        {
                            var recs = records
                                .Where(r => r.Payroll.Period == p)
                                .OrderBy(r => r.Employee.Surname).ThenBy(r => r.Employee.FirstName)
                                .ToList();

                            if (multiPeriod)
                                col.Item().PaddingTop(4).PaddingBottom(3)
                                    .BorderBottom(1).BorderColor("#000000")
                                    .Text($"PERIOD {p} — {monthName}").FontSize(10).Bold();

                            for (int i = 0; i < recs.Count; i++)
                            {
                                if (i > 0)
                                    col.Item().PaddingVertical(3).LineHorizontal(0.5f).LineColor("#999999");

                                var (emp, pay) = recs[i];
                                // ShowEntire keeps each slip on one page; slips stack
                                // until the page is full (2-3 per page)
                                col.Item().ShowEntire().Column(slip => BuildSlip(slip, emp, pay, monthName));
                            }
                        }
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

        private static void BuildSlip(ColumnDescriptor slip, Employee emp, PayrollResult pay, string monthName)
        {
            // ── Header ────────────────────────────────────────────────────
            slip.Item().Row(row =>
            {
                row.RelativeItem().Text("PAYROLL SLIP").FontSize(9).Bold();
                row.RelativeItem().AlignRight().Text(monthName).FontSize(9).Bold();
            });
            slip.Item().PaddingTop(2);

            slip.Item().PaddingTop(2).Text(text =>
            {
                text.Span("Employee No: ").Bold();
                text.Span(emp.EmployeeNumber ?? "-");
                text.Span("     ");
                text.Span("Name: ").Bold();
                text.Span(emp.FullNameLastFirst ?? "-");
                text.Span("     ");
                text.Span("Company: ").Bold();
                text.Span(emp.CompanyName ?? "-");
                text.Span("     ");
                text.Span("Department: ").Bold();
                text.Span(emp.Department ?? "-");
            });
            slip.Item().Text(text =>
            {
                text.Span("SSS No: ").Bold();
                text.Span(string.IsNullOrWhiteSpace(emp.SSSNumber) ? "-" : emp.SSSNumber);
                text.Span("     ");
                text.Span("PhilHealth No: ").Bold();
                text.Span(string.IsNullOrWhiteSpace(emp.PhilHealthNumber) ? "-" : emp.PhilHealthNumber);
                text.Span("     ");
                text.Span("Pag-IBIG No: ").Bold();
                text.Span(string.IsNullOrWhiteSpace(emp.PagIBIGNumber) ? "-" : emp.PagIBIGNumber);
            });

            // ── Earnings | Deductions ─────────────────────────────────────
            slip.Item().PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Column(earn =>
                {
                    earn.Item().PaddingBottom(1)
                        .Text("EARNINGS").Bold().FontSize(7f);

                    // Zero-amount rows are skipped
                    void Earn(string label, decimal amount, bool always = false)
                    {
                        if (!always && amount == 0m) return;
                        LineRow(earn, label, $"Ph {amount:N2}");
                    }

                    Earn($"Basic Pay ({pay.DaysPresent:N1} days)", pay.BasicPay, always: true);
                    Earn("Allowance", pay.Allowance);
                    var oTax = pay.OtherEarningTaxable ? " (Taxable)" : " (Non-taxable)";
                    Earn($"Other Earning{oTax}", pay.OtherEarning);
                    Earn("Longevity Pay", pay.LongevityPay);
                    Earn($"Regular Hol. ({pay.HolidayHours:N2} hrs)", pay.HolidayPay);
                    Earn($"Special Hol. ({pay.SpecialHolidayHours:N2} hrs)", pay.SpecialHolidayPay);
                    Earn($"Night Diff. ({pay.NightDifferentialHours:N2} hrs)", pay.NightDifferentialPay);
                    Earn($"Regular OT ({pay.RegularOTHours:N2} hrs)", pay.RegularOTPay);
                    Earn($"Rest Day OT ({pay.RestdayOTHours:N2} hrs)", pay.RestdayOTPay);
                    Earn($"Reg. Holiday OT ({pay.HolidayOTHours:N2} hrs)", pay.HolidayOTPay);
                    Earn($"Hol. Rest Day OT ({pay.HolidayRestdayOTHours:N2} hrs)", pay.HolidayRestdayOTPay);
                    Earn($"Spec. Hol. OT ({pay.SpecialHolidayOTHours:N2} hrs)", pay.SpecialHolidayOTPay);
                    Earn("Earnings Adjustment", pay.EarnAdjustment);

                    earn.Item().PaddingTop(1).Row(r =>
                    {
                        r.RelativeItem().Text("GROSS PAY").Bold().FontSize(7f);
                        r.ConstantItem(85).AlignRight()
                            .Text($"Ph {pay.GrossPay:N2}").Bold().FontSize(7f);
                    });
                });

                row.ConstantItem(16);

                row.RelativeItem().Column(ded =>
                {
                    ded.Item().PaddingBottom(1)
                        .Text("DEDUCTIONS").Bold().FontSize(7f);

                    // Zero-amount rows are skipped
                    void Ded(string label, decimal amount, string? value = null)
                    {
                        if (amount == 0m) return;
                        LineRow(ded, label, value ?? $"Ph {amount:N2}");
                    }

                    Ded("SSS", pay.SSS);
                    Ded("PhilHealth", pay.PhilHealth);
                    Ded("Pag-IBIG", pay.PagIBIG);
                    Ded("SSS Refund", pay.SSSRefund, $"- Ph {pay.SSSRefund:N2}");
                    Ded("Withholding Tax", pay.WithholdingTax);
                    Ded("SSS Loan", pay.SSSLoan);
                    Ded("Cash Advance", pay.CashAdvance);
                    Ded("SSS Adjustment", pay.SSSAdjustment);
                    Ded("Meal & Lodging", pay.MealLodging);
                    Ded("Ded. Adjustment", pay.DeductionAdjustment);

                    ded.Item().PaddingTop(1).Row(r =>
                    {
                        r.RelativeItem().Text("TOTAL DEDUCTIONS").Bold().FontSize(7f);
                        r.ConstantItem(85).AlignRight()
                            .Text($"Ph {pay.TotalDeductions:N2}").Bold().FontSize(7f);
                    });
                });
            });

            // ── Net Pay + Signatures ──────────────────────────────────────
            slip.Item().PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Height(10);
                    c.Item().BorderBottom(1).BorderColor("#000000");
                    c.Item().PaddingTop(2).Text("Employee Signature")
                        .FontSize(6).FontColor("#444444");
                });
                row.ConstantItem(40);
                row.RelativeItem().Column(c =>
                {
                    c.Item().Height(10);
                    c.Item().BorderBottom(1).BorderColor("#000000");
                    c.Item().PaddingTop(2).Text("Authorized by")
                        .FontSize(6).FontColor("#444444");
                });
                row.ConstantItem(40);
                row.RelativeItem().AlignRight().AlignBottom()
                    .Text($"NET PAY:  Ph {pay.NetPay:N2}").Bold().FontSize(8);
            });
        }

        private static void LineRow(ColumnDescriptor col, string label, string value)
        {
            col.Item().Padding(1f).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(6.5f);
                r.ConstantItem(85).AlignRight().Text(value).FontSize(6.5f);
            });
        }
    }
}
