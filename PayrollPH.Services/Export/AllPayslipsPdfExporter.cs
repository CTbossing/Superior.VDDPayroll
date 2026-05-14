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
                            col.Item().Background("#0D6EFD").Padding(6).Row(row =>
                            {
                                row.RelativeItem().Text("PAYROLL SLIP")
                                    .FontSize(14).Bold().FontColor("#FFFFFF");
                                row.RelativeItem().AlignRight().Text(monthName)
                                    .FontSize(12).Bold().FontColor("#FFFFFF");
                            });

                            col.Item().PaddingTop(4).Row(row =>
                            {
                                row.RelativeItem(3).Column(c =>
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
                                        text.Span("Department: ").Bold();
                                        text.Span(emp.Department ?? "-");
                                        text.Span("     ");
                                        text.Span("Position: ").Bold();
                                        text.Span(emp.Position ?? "-");
                                    });
                                    c.Item().Text(text =>
                                    {
                                        text.Span("Tax Status: ").Bold();
                                        text.Span(emp.TaxStatus ?? "-");
                                        text.Span("     ");
                                        text.Span("Type: ").Bold();
                                        text.Span(emp.EmployeeType.ToString());
                                    });
                                });

                                row.RelativeItem(2).Column(c =>
                                {
                                    c.Item().Text(text =>
                                    {
                                        text.Span("SSS No: ").Bold();
                                        text.Span(emp.SSSNumber ?? "-");
                                    });
                                    c.Item().Text(text =>
                                    {
                                        text.Span("PhilHealth No: ").Bold();
                                        text.Span(emp.PhilHealthNumber ?? "-");
                                    });
                                    c.Item().Text(text =>
                                    {
                                        text.Span("Pag-IBIG No: ").Bold();
                                        text.Span(emp.PagIBIGNumber ?? "-");
                                    });
                                    c.Item().Text(text =>
                                    {
                                        text.Span("TIN: ").Bold();
                                        text.Span(emp.TIN ?? "-");
                                    });
                                });
                            });

                            col.Item().PaddingTop(4).LineHorizontal(1).LineColor("#0D6EFD");
                        });

                        // ── Content ───────────────────────────────────────
                        page.Content().PaddingTop(6).Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                // Earnings
                                row.RelativeItem().Column(earn =>
                                {
                                    earn.Item().Background("#E8F4E8").Padding(4)
                                        .Text("EARNINGS").Bold().FontSize(9).FontColor("#155724");

                                    EarnRow(earn, "Monthly Basic Salary", $"Ph {emp.MonthlyBasicSalary:N2}");
                                    EarnRow(earn, $"Basic Pay ({pay.DaysPresent:N1} days)", $"Ph {pay.BasicPay:N2}", "#F5F5F5");
                                    EarnRow(earn, "Allowance", $"Ph {pay.Allowance:N2}");
                                    var oTax = pay.OtherEarningTaxable ? " (Taxable)" : " (Non-taxable)";
                                    EarnRow(earn, $"Other Earning{oTax}", $"Ph {pay.OtherEarning:N2}", "#F5F5F5");
                                    EarnRow(earn, "Longevity Pay", $"Ph {pay.LongevityPay:N2}");
                                    EarnRow(earn, $"Holiday Pay ({pay.HolidayHours:N2} hrs)", $"Ph {pay.HolidayPay:N2}");
                                    EarnRow(earn, $"Night Diff. ({pay.NightDifferentialHours:N2} hrs)", $"Ph {pay.NightDifferentialPay:N2}", "#F5F5F5");
                                    EarnRow(earn, $"Regular OT ({pay.RegularOTHours:N2} hrs)", $"Ph {pay.RegularOTPay:N2}");
                                    EarnRow(earn, $"Rest Day OT ({pay.RestdayOTHours:N2} hrs)", $"Ph {pay.RestdayOTPay:N2}", "#F5F5F5");
                                    EarnRow(earn, $"Holiday OT ({pay.HolidayOTHours:N2} hrs)", $"Ph {pay.HolidayOTPay:N2}");

                                    earn.Item().Background("#D4EDDA").Padding(4).Row(r =>
                                    {
                                        r.RelativeItem().Text("GROSS PAY").Bold().FontSize(9).FontColor("#155724");
                                        r.ConstantItem(100).AlignRight()
                                            .Text($"Ph {pay.GrossPay:N2}").Bold().FontSize(9).FontColor("#155724");
                                    });
                                });

                                row.ConstantItem(12);

                                // Deductions
                                row.RelativeItem().Column(ded =>
                                {
                                    ded.Item().Background("#FFE8E8").Padding(4)
                                        .Text("DEDUCTIONS").Bold().FontSize(9).FontColor("#721C24");

                                    DedRow(ded, "SSS", $"Ph {pay.SSS:N2}");
                                    DedRow(ded, "PhilHealth", $"Ph {pay.PhilHealth:N2}", "#FFF5F5");
                                    DedRow(ded, "Pag-IBIG", $"Ph {pay.PagIBIG:N2}");
                                    DedRow(ded, "SSS Refund", $"- Ph {pay.SSSRefund:N2}", "#FFF5F5");
                                    DedRow(ded, "Withholding Tax", $"Ph {pay.WithholdingTax:N2}");
                                    DedRow(ded, "SSS Loan", $"Ph {pay.SSSLoan:N2}", "#FFF5F5");
                                    DedRow(ded, "Cash Advance", $"Ph {pay.CashAdvance:N2}");
                                    DedRow(ded, "SSS Adjustment", $"Ph {pay.SSSAdjustment:N2}", "#FFF5F5");
                                    DedRow(ded, "Meal & Lodging", $"Ph {pay.MealLodging:N2}");
                                    DedRow(ded, "Earn Adjustment", $"Ph {pay.EarnAdjustment:N2}", "#FFF5F5");
                                    DedRow(ded, "Ded. Adjustment", $"Ph {pay.DeductionAdjustment:N2}");

                                    ded.Item().Background("#F8D7DA").Padding(4).Row(r =>
                                    {
                                        r.RelativeItem().Text("TOTAL DEDUCTIONS").Bold().FontSize(9).FontColor("#721C24");
                                        r.ConstantItem(100).AlignRight()
                                            .Text($"Ph {pay.TotalDeductions:N2}").Bold().FontSize(9).FontColor("#721C24");
                                    });
                                });
                            });

                            // Net Pay
                            col.Item().PaddingTop(8).BorderTop(2).BorderColor("#0D6EFD")
                                .PaddingTop(4).AlignRight()
                                .Text($"NET PAY:  Ph {pay.NetPay:N2}")
                                .Bold().FontSize(18).FontColor("#0D6EFD");

                            // Signature block
                            col.Item().PaddingTop(16).Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Height(30);
                                    c.Item().BorderBottom(1).BorderColor("#333333");
                                    c.Item().PaddingTop(3).Text("Employee Signature")
                                        .FontSize(7).FontColor("#555555");
                                });
                                row.ConstantItem(80);
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Height(30);
                                    c.Item().BorderBottom(1).BorderColor("#333333");
                                    c.Item().PaddingTop(3).Text("Authorized by")
                                        .FontSize(7).FontColor("#555555");
                                });
                            });
                        });

                        // ── Footer ────────────────────────────────────────
                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.  |  Page ")
                                .FontSize(7).FontColor("#888888");
                            text.CurrentPageNumber().FontSize(7).FontColor("#888888");
                            text.Span(" of ").FontSize(7).FontColor("#888888");
                            text.TotalPages().FontSize(7).FontColor("#888888");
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