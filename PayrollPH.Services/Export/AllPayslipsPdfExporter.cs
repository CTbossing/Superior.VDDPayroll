using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PayrollPH.Data.Entities;
using System;
using System.Collections.Generic;
using System.IO;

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

            var document = Document.Create(container =>
            {
                foreach (var (emp, pay) in records)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(18);
                        page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(8));

                        // ── Header ────────────────────────────────────────
                        page.Header().Column(col =>
                        {
                            col.Item().Background("#000000").Padding(6).Row(row =>
                            {
                                row.RelativeItem().Text("PAYROLL SLIP")
                                    .FontSize(14).Bold().FontColor("#FFFFFF");
                                row.RelativeItem().AlignRight().Text(monthName)
                                    .FontSize(12).Bold().FontColor("#FFFFFF");
                            });

                            col.Item().PaddingTop(4).Column(c =>
                            {
                                c.Item().Text(text =>
                                {
                                    text.Span("Employee No: ").Bold();
                                    text.Span(emp.EmployeeNumber ?? "-");
                                    text.Span("     ");
                                    text.Span("Name: ").Bold();
                                    text.Span(emp.FullName ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("Company: ").Bold();
                                    text.Span(emp.CompanyName ?? "-");
                                    text.Span("     ");
                                    text.Span("Department: ").Bold();
                                    text.Span(emp.Department ?? "-");
                                });
                                c.Item().Text(text =>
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
                            });

                            col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#000000");
                        });

                        // ── Content ───────────────────────────────────────
                        page.Content().PaddingTop(6).Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                // Earnings
                                row.RelativeItem().Column(earn =>
                                {
                                    earn.Item().Background("#EEEEEE").Padding(4)
                                        .Text("EARNINGS").Bold().FontSize(9).FontColor("#000000");

                                    // Zero-amount rows are skipped; stripe from a running index
                                    int earnIdx = 0;
                                    void Earn(string label, decimal amount, bool always = false)
                                    {
                                        if (!always && amount == 0m) return;
                                        EarnRow(earn, label, $"Ph {amount:N2}", earnIdx++ % 2 == 1 ? "#F5F5F5" : "#FFFFFF");
                                    }

                                    Earn("Monthly Basic Salary", emp.MonthlyBasicSalary, always: true);
                                    Earn($"Basic Pay ({pay.DaysPresent:N1} days)", pay.BasicPay, always: true);
                                    Earn("Allowance", pay.Allowance);
                                    var oTax = pay.OtherEarningTaxable ? " (Taxable)" : " (Non-taxable)";
                                    Earn($"Other Earning{oTax}", pay.OtherEarning);
                                    Earn("Longevity Pay", pay.LongevityPay);
                                    Earn($"Holiday Pay ({pay.HolidayHours:N2} hrs)", pay.HolidayPay);
                                    Earn($"Night Diff. ({pay.NightDifferentialHours:N2} hrs)", pay.NightDifferentialPay);
                                    Earn($"Regular OT ({pay.RegularOTHours:N2} hrs)", pay.RegularOTPay);
                                    Earn($"Rest Day OT ({pay.RestdayOTHours:N2} hrs)", pay.RestdayOTPay);
                                    Earn($"Holiday OT ({pay.HolidayOTHours:N2} hrs)", pay.HolidayOTPay);

                                    earn.Item().Background("#E0E0E0").Padding(4).Row(r =>
                                    {
                                        r.RelativeItem().Text("GROSS PAY").Bold().FontSize(9).FontColor("#000000");
                                        r.ConstantItem(100).AlignRight()
                                            .Text($"Ph {pay.GrossPay:N2}").Bold().FontSize(9).FontColor("#000000");
                                    });
                                });

                                row.ConstantItem(12);

                                // Deductions
                                row.RelativeItem().Column(ded =>
                                {
                                    ded.Item().Background("#EEEEEE").Padding(4)
                                        .Text("DEDUCTIONS").Bold().FontSize(9).FontColor("#000000");

                                    // Zero-amount rows are skipped; stripe from a running index
                                    int dedIdx = 0;
                                    void Ded(string label, decimal amount, string? value = null)
                                    {
                                        if (amount == 0m) return;
                                        DedRow(ded, label, value ?? $"Ph {amount:N2}", dedIdx++ % 2 == 1 ? "#F7F7F7" : "#FFFFFF");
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
                                    Ded("Earn Adjustment", pay.EarnAdjustment);
                                    Ded("Ded. Adjustment", pay.DeductionAdjustment);

                                    ded.Item().Background("#E0E0E0").Padding(4).Row(r =>
                                    {
                                        r.RelativeItem().Text("TOTAL DEDUCTIONS").Bold().FontSize(9).FontColor("#000000");
                                        r.ConstantItem(100).AlignRight()
                                            .Text($"Ph {pay.TotalDeductions:N2}").Bold().FontSize(9).FontColor("#000000");
                                    });
                                });
                            });

                            // Net Pay
                            col.Item().PaddingTop(8).BorderTop(2).BorderColor("#000000")
                                .PaddingTop(4).AlignRight()
                                .Text($"NET PAY:  Ph {pay.NetPay:N2}")
                                .Bold().FontSize(18).FontColor("#000000");

                            // Signature block
                            col.Item().PaddingTop(16).Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Height(30);
                                    c.Item().BorderBottom(1).BorderColor("#000000");
                                    c.Item().PaddingTop(3).Text("Employee Signature")
                                        .FontSize(7).FontColor("#444444");
                                });
                                row.ConstantItem(80);
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Height(30);
                                    c.Item().BorderBottom(1).BorderColor("#000000");
                                    c.Item().PaddingTop(3).Text("Authorized by")
                                        .FontSize(7).FontColor("#444444");
                                });
                            });
                        });

                        // ── Footer ────────────────────────────────────────
                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.  |  Page ")
                                .FontSize(7).FontColor("#666666");
                            text.CurrentPageNumber().FontSize(7).FontColor("#666666");
                            text.Span(" of ").FontSize(7).FontColor("#666666");
                            text.TotalPages().FontSize(7).FontColor("#666666");
                        });
                    });
                }
            });

            document.GeneratePdf(filePath);
            return filePath;
        }

        // ── Row helpers — no bool parameter, no Bold(bool) call ────────────

        private static void EarnRow(ColumnDescriptor col, string label, string value, string bg = "#FFFFFF")
        {
            col.Item().Background(bg).Padding(3).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(8);
                r.ConstantItem(100).AlignRight().Text(value).FontSize(8);
            });
        }

        private static void DedRow(ColumnDescriptor col, string label, string value, string bg = "#FFFFFF")
        {
            col.Item().Background(bg).Padding(3).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(8);
                r.ConstantItem(100).AlignRight().Text(value).FontSize(8);
            });
        }
    }
}