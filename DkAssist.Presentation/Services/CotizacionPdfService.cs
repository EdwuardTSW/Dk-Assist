using DkAssist.Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DkAssist.Presentation.Services;

/// <summary>
/// Genera documentos PDF para cotizaciones.
/// </summary>
public sealed class CotizacionPdfService
{
    static CotizacionPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generar(Cotizacion cotizacion)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(36);
                page.DefaultTextStyle(text => text.FontSize(9).FontFamily(Fonts.Arial));

                page.Content().Column(column =>
                {
                    column.Spacing(18);
                    column.Item().Element(content => Header(content, cotizacion));
                    column.Item().Element(content => ItemsTable(content, cotizacion));
                    column.Item().Element(content => Totals(content, cotizacion));
                    column.Item().Element(content => Notes(content, cotizacion));
                });
            });
        }).GeneratePdf();
    }

    private static void Header(IContainer container, Cotizacion cotizacion)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("DkAssist").FontSize(20).Bold();
                column.Item().Text("Cotización comercial").FontSize(10).FontColor(Colors.Grey.Darken2);
            });

            row.ConstantItem(190).AlignRight().Column(column =>
            {
                column.Item().AlignRight().Text("Detalles").Bold();
                column.Item().AlignRight().Text($"Folio: CO-{cotizacion.Id:0000}");
                column.Item().AlignRight().Text($"Fecha: {cotizacion.Fecha:yyyy-MM-dd}");
                column.Item().AlignRight().Text($"Cliente: {cotizacion.Cliente?.Nombre ?? cotizacion.ClienteId.ToString()}");
                column.Item().AlignRight().Text($"Vigencia: {cotizacion.Vigencia:yyyy-MM-dd}");
            });
        });
    }

    private static void ItemsTable(IContainer container, Cotizacion cotizacion)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(2.2f);
                columns.RelativeColumn(2.8f);
                columns.ConstantColumn(72);
                columns.ConstantColumn(48);
                columns.ConstantColumn(72);
            });

            table.Header(header =>
            {
                HeaderCell(header.Cell(), "Producto");
                HeaderCell(header.Cell(), "Descripción");
                HeaderCell(header.Cell(), "Unitario");
                HeaderCell(header.Cell(), "Cant.");
                HeaderCell(header.Cell(), "Subtotal");
            });

            foreach (var item in cotizacion.Items)
            {
                BodyCell(table.Cell(), item.Producto?.Nombre ?? $"Producto {item.ProductoId}");
                BodyCell(table.Cell(), item.Producto?.Descripcion ?? string.Empty);
                BodyCell(table.Cell(), item.PrecioUnitario.ToString("C"));
                BodyCell(table.Cell(), item.Cantidad.ToString());
                BodyCell(table.Cell(), item.Subtotal.ToString("C"));
            }
        });
    }

    private static void Totals(IContainer container, Cotizacion cotizacion)
    {
        var subtotal = cotizacion.Items.Sum(i => i.Subtotal);

        container.AlignRight().Width(260).Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.ConstantColumn(90);
            });

            HeaderCell(table.Cell(), "Concepto");
            HeaderCell(table.Cell(), "Importe");
            BodyCell(table.Cell(), "Subtotal");
            BodyCell(table.Cell(), subtotal.ToString("C"));
            BodyCell(table.Cell(), "IVA (0%)");
            BodyCell(table.Cell(), 0m.ToString("C"));
            BodyCell(table.Cell(), "TOTAL", true);
            BodyCell(table.Cell(), cotizacion.Total.ToString("C"), true);
        });
    }

    private static void Notes(IContainer container, Cotizacion cotizacion)
    {
        container.Column(column =>
        {
            column.Item().Text("Notas").Bold();
            column.Item().Text(string.IsNullOrWhiteSpace(cotizacion.Notas)
                ? "Precios sujetos a disponibilidad."
                : cotizacion.Notas);
        });
    }

    private static void HeaderCell(IContainer container, string text)
    {
        container.Background(Colors.Black).PaddingVertical(4).PaddingHorizontal(5).Text(text).FontColor(Colors.White).Bold();
    }

    private static void BodyCell(IContainer container, string text, bool bold = false)
    {
        var descriptor = container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(5).Text(text);
        if (bold)
        {
            descriptor.Bold();
        }
    }
}
