using Giulipesca.Web.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Giulipesca.Web.Services
{
    public class PdfService
    {
        private readonly IWebHostEnvironment _env;

        public PdfService(IWebHostEnvironment env)
        {
            _env = env;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerarComprobanteDeuda(Odontologo odontologo, List<Pedido> pedidos, List<Pago> pagos)
        {
            var totalPedidos = pedidos.Sum(x => x.Importe);
            var totalPagos = pagos.Sum(x => x.Importe);
            var saldo = totalPedidos - totalPagos;

            var logoPath = Path.Combine(_env.WebRootPath, "img", "logo.png");
            byte[]? logoBytes = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Column(header =>
                    {
                        header.Spacing(8);

                        if (logoBytes != null)
                        {
                            header.Item().AlignCenter().Element(container =>
                            {
                                container.MaxHeight(55).Image(logoBytes, ImageScaling.FitHeight);
                            });
                        }

                        header.Item().AlignCenter().Text("Comprobante de deuda")
                            .FontSize(16)
                            .Bold()
                            .FontColor("#7B4F80");

                        header.Item().LineHorizontal(1).LineColor("#E9CFE5");
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text($"Odontólogo: {odontologo.Nombre}");
                        col.Item().Text($"Teléfono: {odontologo.Telefono}");
                        col.Item().Text($"Dirección: {odontologo.Direccion}");
                        col.Item().Text($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}");

                        col.Item().PaddingTop(10).Text($"Total pedidos: ${totalPedidos:N0}");
                        col.Item().Text($"Total pagos: ${totalPagos:N0}");
                        col.Item().Text($"Saldo pendiente: ${saldo:N0}").Bold();

                        col.Item().PaddingTop(15).Text("Detalle de pedidos")
                            .FontSize(13)
                            .Bold()
                            .FontColor("#7B4F80");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Paciente
                                columns.RelativeColumn(2); // Trabajo
                                columns.RelativeColumn(2); // Fecha
                                columns.RelativeColumn(1); // Importe
                                columns.RelativeColumn(1); // Estado
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#F8D7E8").Padding(6).Text("Paciente").Bold();
                                header.Cell().Background("#F8D7E8").Padding(6).Text("Trabajo").Bold();
                                header.Cell().Background("#F8D7E8").Padding(6).Text("Fecha").Bold();
                                header.Cell().Background("#F8D7E8").Padding(6).AlignRight().Text("Importe").Bold();
                                header.Cell().Background("#F8D7E8").Padding(6).Text("Estado").Bold();
                            });

                            foreach (var pedido in pedidos)
                            {
                                table.Cell().BorderBottom(1).BorderColor("#F3D6E4").Padding(6).Text(pedido.NombrePaciente ?? "");
                                table.Cell().BorderBottom(1).BorderColor("#F3D6E4").Padding(6).Text(pedido.TipoTrabajo);
                                table.Cell().BorderBottom(1).BorderColor("#F3D6E4").Padding(6).Text(pedido.FechaPedido.ToString("dd/MM/yyyy"));
                                table.Cell().BorderBottom(1).BorderColor("#F3D6E4").Padding(6).AlignRight().Text($"${pedido.Importe:N0}");
                                table.Cell().BorderBottom(1).BorderColor("#F3D6E4").Padding(6).Text(pedido.Estado);
                            }
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerarComprobantePago(Odontologo odontologo, Pago pago)
        {
            var logoPath = Path.Combine(_env.WebRootPath, "img", "logo.png");
            byte[]? logoBytes = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Column(header =>
                    {
                        header.Spacing(8);

                        if (logoBytes != null)
                        {
                            header.Item().AlignCenter().Element(container =>
                            {
                                container.MaxHeight(55).Image(logoBytes, ImageScaling.FitHeight);
                            });
                        }

                        header.Item().AlignCenter().Text("Comprobante de pago")
                            .FontSize(16)
                            .Bold()
                            .FontColor("#7B4F80");

                        header.Item().LineHorizontal(1).LineColor("#E9CFE5");
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text($"Odontólogo: {odontologo.Nombre}");
                        col.Item().Text($"Teléfono: {odontologo.Telefono}");
                        col.Item().Text($"Dirección: {odontologo.Direccion}");
                        col.Item().Text($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}");

                        col.Item().PaddingTop(15).Text("Detalle del pago")
                            .FontSize(13)
                            .Bold()
                            .FontColor("#7B4F80");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#D9ECFF").Padding(6).Text("Fecha de pago").Bold();
                                header.Cell().Background("#D9ECFF").Padding(6).Text("Importe").Bold();
                                header.Cell().Background("#D9ECFF").Padding(6).Text("Odontólogo").Bold();
                            });

                            table.Cell().BorderBottom(1).BorderColor("#D9ECFF").Padding(6).Text(pago.FechaPago.ToString("dd/MM/yyyy HH:mm"));
                            table.Cell().BorderBottom(1).BorderColor("#D9ECFF").Padding(6).Text($"${pago.Importe:N0}");
                            table.Cell().BorderBottom(1).BorderColor("#D9ECFF").Padding(6).Text(odontologo.Nombre);
                        });
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });
            });

            return document.GeneratePdf();
        }
    }
}