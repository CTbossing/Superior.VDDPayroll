using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PayrollPH.Data.Entities;
using System;
using System.IO;

namespace PayrollPH.Services.Export
{
    public static class PayrollSlipExporter
    {
        public static string Export(Employee employee, PayrollResult payroll, string outputFolder)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            string monthName = new DateTime(payroll.Year, payroll.Month, 1).ToString("MMMM yyyy");
            string fileName = $"PayrollSlip_{employee.EmployeeNumber}_{payroll.Year}{payroll.Month:D2}.pdf";
            string filePath = Path.Combine(outputFolder, fileName);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(10);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(6));

                    // ── Header ────────────────────────────────────────────
                    page.Header().Column(col =>
                    {
                        col.Item().Background("#0D6EFD").Padding(5).Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SLIP")
                                .FontSize(10).Bold().FontColor("#FFFFFF");
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(9).Bold().FontColor("#FFFFFF");
                        });

                        col.Item().PaddingTop(2).Row(row =>
                        {
                            // Left — personal info
                            row.RelativeItem(3).Column(c =>
                            {
                                c.Item().Text(text =>
                                {
                                    text.Span("Employee No: ").Bold();
                                    text.Span(employee.EmployeeNumber ?? "-");
                                    text.Span("     ");
                                    text.Span("Name: ").Bold();
                                    text.Span(employee.FullName ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("Department: ").Bold();
                                    text.Span(employee.Department ?? "-");
                                    text.Span("     ");
                                    text.Span("Position: ").Bold();
                                    text.Span(employee.Position ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("Employee Type: ").Bold();
                                    text.Span(employee.EmployeeType.ToString());
                                    text.Span("     ");
                                    text.Span("Tax Status: ").Bold();
                                    text.Span(employee.TaxStatus ?? "-");
                                    text.Span("     ");
                                    text.Span("Birth Date: ").Bold();
                                    text.Span(employee.BirthDate?.ToString("MMMM dd, yyyy") ?? "-");
                                });
                            });

                            // Right — government IDs
                            row.RelativeItem(2).Column(c =>
                            {
                                c.Item().Text(text =>
                                {
                                    text.Span("SSS No: ").Bold();
                                    text.Span(employee.SSSNumber ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("PhilHealth No: ").Bold();
                                    text.Span(employee.PhilHealthNumber ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("Pag-IBIG No: ").Bold();
                                    text.Span(employee.PagIBIGNumber ?? "-");
                                });
                                c.Item().Text(text =>
                                {
                                    text.Span("TIN: ").Bold();
                                    text.Span(employee.TIN ?? "-");
                                });
                            });
                        });

                        col.Item().PaddingTop(2).LineHorizontal(1).LineColor("#0D6EFD");
                    });

                    // ── Content ───────────────────────────────────────────
                    page.Content().PaddingTop(4).Column(col =>
                    {
                        // Earnings | Deductions side by side
                        col.Item().Row(row =>
                        {
                            // ── Earnings ──────────────────────────────────
                            row.RelativeItem().Column(earn =>
                            {
                                earn.Item().Background("#E8F4E8").Padding(2)
                                    .Text("EARNINGS").Bold().FontSize(7).FontColor("#155724");

                                EarnRow(earn, "Monthly Basic Salary", $"Ph {employee.MonthlyBasicSalary:N2}");
                                EarnRow(earn, $"Basic Pay ({payroll.DaysPresent:N1} days)", $"Ph {payroll.BasicPay:N2}", "#F5F5F5");
                                EarnRow(earn, "Allowance", $"Ph {payroll.Allowance:N2}");
                                var otherTax = payroll.OtherEarningTaxable ? " (Taxable)" : " (Non-taxable)";
                                EarnRow(earn, $"Other Earning{otherTax}", $"Ph {payroll.OtherEarning:N2}", "#F5F5F5");
                                EarnRow(earn, "Longevity Pay", $"Ph {payroll.LongevityPay:N2}");
                                EarnRow(earn, $"Holiday Pay ({payroll.HolidayHours:N2} hrs)", $"Ph {payroll.HolidayPay:N2}");
                                EarnRow(earn, $"Night Diff. ({payroll.NightDifferentialHours:N2} hrs)", $"Ph {payroll.NightDifferentialPay:N2}", "#F5F5F5");
                                EarnRow(earn, $"Regular OT ({payroll.RegularOTHours:N2} hrs)", $"Ph {payroll.RegularOTPay:N2}");
                                EarnRow(earn, $"Rest Day OT ({payroll.RestdayOTHours:N2} hrs)", $"Ph {payroll.RestdayOTPay:N2}", "#F5F5F5");
                                EarnRow(earn, $"Holiday OT ({payroll.HolidayOTHours:N2} hrs)", $"Ph {payroll.HolidayOTPay:N2}");

                                earn.Item().Background("#D4EDDA").Padding(3).Row(r =>
                                {
                                    r.RelativeItem().Text("GROSS PAY").Bold().FontSize(7).FontColor("#155724");
                                    r.ConstantItem(90).AlignRight()
                                        .Text($"Ph {payroll.GrossPay:N2}").Bold().FontSize(7).FontColor("#155724");
                                });
                            });

                            row.ConstantItem(14);

                            // ── Deductions ────────────────────────────────
                            row.RelativeItem().Column(ded =>
                            {
                                ded.Item().Background("#FFE8E8").Padding(2)
                                    .Text("DEDUCTIONS").Bold().FontSize(7).FontColor("#721C24");

                                DedRow(ded, "SSS", $"Ph {payroll.SSS:N2}");
                                DedRow(ded, "PhilHealth", $"Ph {payroll.PhilHealth:N2}", "#FFF5F5");
                                DedRow(ded, "Pag-IBIG", $"Ph {payroll.PagIBIG:N2}");
                                DedRow(ded, "SSS Refund", $"- Ph {payroll.SSSRefund:N2}", "#FFF5F5");
                                DedRow(ded, "SSS Loan", $"Ph {payroll.SSSLoan:N2}");
                                DedRow(ded, "Cash Advance", $"Ph {payroll.CashAdvance:N2}", "#FFF5F5");
                                DedRow(ded, "SSS Adjustment", $"Ph {payroll.SSSAdjustment:N2}");
                                DedRow(ded, "Meal & Lodging", $"Ph {payroll.MealLodging:N2}", "#FFF5F5");
                                DedRow(ded, "Earn Adjustment", $"Ph {payroll.EarnAdjustment:N2}");
                                DedRow(ded, "Ded. Adjustment", $"Ph {payroll.DeductionAdjustment:N2}", "#FFF5F5");
                                DedRow(ded, "Withholding Tax", $"Ph {payroll.WithholdingTax:N2}");

                                ded.Item().Background("#F8D7DA").Padding(3).Row(r =>
                                {
                                    r.RelativeItem().Text("TOTAL DEDUCTIONS").Bold().FontSize(7).FontColor("#721C24");
                                    r.ConstantItem(90).AlignRight()
                                        .Text($"Ph {payroll.TotalDeductions:N2}").Bold().FontSize(7).FontColor("#721C24");
                                });
                            });
                        });

                        // ── Net Pay ───────────────────────────────────────
                        col.Item().PaddingTop(5)
                            .BorderTop(1).BorderColor("#0D6EFD")
                            .PaddingTop(5).AlignRight()
                            .Text($"NET PAY:  Ph {payroll.NetPay:N2}")
                            .Bold().FontSize(13).FontColor("#0D6EFD");

                        // ── Signature block ───────────────────────────────
                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Height(22);
                                c.Item().BorderBottom(1).BorderColor("#333333");
                                c.Item().PaddingTop(3).Text("Employee Signature")
                                    .FontSize(7).FontColor("#555555");
                            });
                            row.ConstantItem(80);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Height(22);
                                c.Item().BorderBottom(1).BorderColor("#333333");
                                c.Item().PaddingTop(3).Text("Authorized by")
                                    .FontSize(7).FontColor("#555555");
                            });
                        });
                    });

                    // ── Footer ────────────────────────────────────────────
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.")
                            .FontSize(7).FontColor("#888888");
                    });
                });
            });

            document.GeneratePdf(filePath);
            return filePath;
        }

        private static void EarnRow(ColumnDescriptor col, string label, string value, string bg = "#FFFFFF")
        {
            col.Item().Background(bg).Padding(1.5f).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(6);
                r.ConstantItem(90).AlignRight().Text(value).FontSize(6);
            });
        }

        private static void DedRow(ColumnDescriptor col, string label, string value, string bg = "#FFFFFF")
        {
            col.Item().Background(bg).Padding(1.5f).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(6);
                r.ConstantItem(90).AlignRight().Text(value).FontSize(6);
            });
        }
    }
}