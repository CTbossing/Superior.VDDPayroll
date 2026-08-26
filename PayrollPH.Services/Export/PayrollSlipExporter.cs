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
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("PAYROLL SLIP")
                                .FontSize(10).Bold();
                            row.RelativeItem().AlignRight().Text(monthName)
                                .FontSize(9).Bold();
                        });
                        col.Item().PaddingTop(4);

                        col.Item().PaddingTop(2).Column(c =>
                        {
                            c.Item().Text(text =>
                            {
                                text.Span("Employee No: ").Bold();
                                text.Span(employee.EmployeeNumber ?? "-");
                                text.Span("     ");
                                text.Span("Name: ").Bold();
                                text.Span(employee.FullNameLastFirst ?? "-");
                            });
                            c.Item().Text(text =>
                            {
                                text.Span("Company: ").Bold();
                                text.Span(employee.CompanyName ?? "-");
                                text.Span("     ");
                                text.Span("Department: ").Bold();
                                text.Span(employee.Department ?? "-");
                            });
                            c.Item().Text(text =>
                            {
                                text.Span("SSS No: ").Bold();
                                text.Span(string.IsNullOrWhiteSpace(employee.SSSNumber) ? "-" : employee.SSSNumber);
                                text.Span("     ");
                                text.Span("PhilHealth No: ").Bold();
                                text.Span(string.IsNullOrWhiteSpace(employee.PhilHealthNumber) ? "-" : employee.PhilHealthNumber);
                                text.Span("     ");
                                text.Span("Pag-IBIG No: ").Bold();
                                text.Span(string.IsNullOrWhiteSpace(employee.PagIBIGNumber) ? "-" : employee.PagIBIGNumber);
                            });
                        });

                        col.Item().PaddingTop(4);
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
                                earn.Item().PaddingBottom(1)
                                    .Text("EARNINGS").Bold().FontSize(7);

                                // Zero-amount rows are skipped
                                void Earn(string label, decimal amount, bool always = false)
                                {
                                    if (!always && amount == 0m) return;
                                    EarnRow(earn, label, $"Ph {amount:N2}");
                                }

                                Earn($"Basic Pay ({payroll.DaysPresent:N1} days)", payroll.BasicPay, always: true);
                                Earn("Allowance", payroll.Allowance);
                                var otherTax = payroll.OtherEarningTaxable ? " (Taxable)" : " (Non-taxable)";
                                Earn($"Other Earning{otherTax}", payroll.OtherEarning);
                                Earn("Longevity Pay", payroll.LongevityPay);
                                Earn($"Regular Hol. ({payroll.HolidayHours:N2} hrs)", payroll.HolidayPay);
                                Earn($"Special Hol. ({payroll.SpecialHolidayHours:N2} hrs)", payroll.SpecialHolidayPay);
                                Earn($"Night Diff. ({payroll.NightDifferentialHours:N2} hrs)", payroll.NightDifferentialPay);
                                Earn($"Regular OT ({payroll.RegularOTHours:N2} hrs)", payroll.RegularOTPay);
                                Earn($"Rest Day OT ({payroll.RestdayOTHours:N2} hrs)", payroll.RestdayOTPay);
                                Earn($"Reg. Holiday OT ({payroll.HolidayOTHours:N2} hrs)", payroll.HolidayOTPay);
                                Earn($"Hol. Rest Day OT ({payroll.HolidayRestdayOTHours:N2} hrs)", payroll.HolidayRestdayOTPay);
                                Earn($"Spec. Hol. OT ({payroll.SpecialHolidayOTHours:N2} hrs)", payroll.SpecialHolidayOTPay);
                                Earn("Earnings Adjustment", payroll.EarnAdjustment);

                                earn.Item().PaddingTop(2).Row(r =>
                                {
                                    r.RelativeItem().Text("GROSS PAY").Bold().FontSize(7);
                                    r.ConstantItem(90).AlignRight()
                                        .Text($"Ph {payroll.GrossPay:N2}").Bold().FontSize(7);
                                });
                            });

                            row.ConstantItem(14);

                            // ── Deductions ────────────────────────────────
                            row.RelativeItem().Column(ded =>
                            {
                                ded.Item().PaddingBottom(1)
                                    .Text("DEDUCTIONS").Bold().FontSize(7);

                                // Zero-amount rows are skipped
                                void Ded(string label, decimal amount, string? value = null)
                                {
                                    if (amount == 0m) return;
                                    DedRow(ded, label, value ?? $"Ph {amount:N2}");
                                }

                                Ded("SSS", payroll.SSS);
                                Ded("PhilHealth", payroll.PhilHealth);
                                Ded("Pag-IBIG", payroll.PagIBIG);
                                Ded("SSS Refund", payroll.SSSRefund, $"- Ph {payroll.SSSRefund:N2}");
                                Ded("SSS Loan", payroll.SSSLoan);
                                Ded("Cash Advance", payroll.CashAdvance);
                                Ded("SSS Adjustment", payroll.SSSAdjustment);
                                Ded("Meal & Lodging", payroll.MealLodging);
                                Ded("Ded. Adjustment", payroll.DeductionAdjustment);
                                Ded("Withholding Tax", payroll.WithholdingTax);

                                ded.Item().PaddingTop(2).Row(r =>
                                {
                                    r.RelativeItem().Text("TOTAL DEDUCTIONS").Bold().FontSize(7);
                                    r.ConstantItem(90).AlignRight()
                                        .Text($"Ph {payroll.TotalDeductions:N2}").Bold().FontSize(7);
                                });
                            });
                        });

                        // ── Net Pay ───────────────────────────────────────
                        col.Item().PaddingTop(8).AlignRight()
                            .Text($"NET PAY:  Ph {payroll.NetPay:N2}")
                            .Bold().FontSize(13);

                        // ── Signature block ───────────────────────────────
                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Height(22);
                                c.Item().BorderBottom(1).BorderColor("#000000");
                                c.Item().PaddingTop(3).Text("Employee Signature")
                                    .FontSize(7).FontColor("#444444");
                            });
                            row.ConstantItem(80);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Height(22);
                                c.Item().BorderBottom(1).BorderColor("#000000");
                                c.Item().PaddingTop(3).Text("Authorized by")
                                    .FontSize(7).FontColor("#444444");
                            });
                        });
                    });

                    // ── Footer ────────────────────────────────────────────
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span($"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |  System-generated document.")
                            .FontSize(7).FontColor("#666666");
                    });
                });
            });

            document.GeneratePdf(filePath);
            return filePath;
        }

        private static void EarnRow(ColumnDescriptor col, string label, string value)
        {
            col.Item().Padding(1.5f).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(6);
                r.ConstantItem(90).AlignRight().Text(value).FontSize(6);
            });
        }

        private static void DedRow(ColumnDescriptor col, string label, string value)
        {
            col.Item().Padding(1.5f).Row(r =>
            {
                r.RelativeItem().Text(label).FontSize(6);
                r.ConstantItem(90).AlignRight().Text(value).FontSize(6);
            });
        }
    }
}