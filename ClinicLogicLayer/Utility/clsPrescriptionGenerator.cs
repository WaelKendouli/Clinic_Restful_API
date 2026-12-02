using ClinicLogicLayer.Interfaces;
using DTOsLayer;
using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ClinicLogicLayer.Utility
{
    public class clsPrescriptionGenerator : IF_FileGenerator
    {
        public string FileName { get; set; }
        public clsPrescriptionGenerator()
        {
            FileName = Guid.NewGuid().ToString() +".pdf";
        }
        // first approach only for pdf later files will be added later
        public byte[] Generate(clsPrescriptionDataContainer data)
        {
            if (data.PersonalData == null || data.liMedications == null)
            {
                throw new Exception("Mandatory data is empty check the fetch method in the container object");
            }

            // License (Community is free for most cases)
            QuestPDF.Settings.License = LicenseType.Community;
            try
            {
                return Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(40);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Lato"));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("Al shefaa clinic").FontSize(20).Bold();
                            col.Item().Text($"Doctor: {data.PersonalData.DoctorName}");
                            col.Item().Text($"Date: {data.PersonalData.IssueDate:yyyy-MM-dd HH:mm}");
                            col.Item().Text($"Height: {data.PersonalData.Height:yyyy-MM-dd HH:mm}");
                            col.Item().Text($"Weight: {data.PersonalData.Weight:yyyy-MM-dd HH:mm}");
                            col.Item().Text($"Blood pressure: {data.PersonalData.BloodPressure:yyyy-MM-dd HH:mm}");
                            col.Item().Text($"Puls: {data.PersonalData.Pulse:yyyy-MM-dd HH:mm}");
                            col.Item().PaddingTop(5).LineHorizontal(1);
                        });

                        page.Content().PaddingVertical(15).Column(col =>
                        {
                            col.Item().Text($"Patient: {data.PersonalData.PatientName}");
                            col.Item().PaddingTop(10).Text("Prescription").FontSize(14).Bold();

                            col.Item().PaddingTop(8).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(3); // name
                                    c.RelativeColumn(2); // dosage
                                    c.RelativeColumn(2); // frequency
                                    c.RelativeColumn(2); // start
                                    c.RelativeColumn(2); // end
                                    c.RelativeColumn(2); 
                                    c.RelativeColumn(2);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Medication").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Category").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Form").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Dosage").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Frequency").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("Start time").Bold();
                                    h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("End time").Bold();

                                });

                                foreach (var med in data.liMedications)
                                {
                                    table.Cell().Padding(4).Text(med.MedicationName);
                                    table.Cell().Padding(4).Text(med.CategoryName);
                                    table.Cell().Padding(4).Text(med.FormName);
                                    table.Cell().Padding(4).Text(med.Dosage);
                                    table.Cell().Padding(4).Text(med.Frequancy);
                                    table.Cell().Padding(4).Text(med.StartDate.ToString());
                                    table.Cell().Padding(4).Text(med.EndDate.ToString());
                                }
                            });


                        });

                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("Generated on ");
                            t.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm")).Bold();
                        });
                    });
                }).GeneratePdf();

            }
            catch (Exception e)
            {
                throw new Exception("PDF generation failed", e);

            }
        }
    }
}
