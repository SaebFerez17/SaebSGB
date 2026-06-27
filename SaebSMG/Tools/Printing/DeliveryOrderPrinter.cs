using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace SaebSMG.Tools.Printing
{
    /// <summary>
    /// Datos de una orden de entrega (una por factura). Un envío con varias facturas
    /// produce varias órdenes, cada una impresa por separado en la impresora de recibos.
    /// </summary>
    public class DeliveryOrder
    {
        public string ShipmentCode { get; set; } = string.Empty;
        public string BillLabel { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string FreighterName { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public List<DeliveryOrderItem> Items { get; set; } = new();
    }

    public class DeliveryOrderItem
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
    }

    /// <summary>
    /// Genera e imprime órdenes de entrega en una impresora de recibos (rollo angosto).
    /// Cada factura del envío se imprime como una orden independiente: las órdenes se
    /// separan con salto de página para que la impresora corte entre una y otra.
    /// </summary>
    public static class DeliveryOrderPrinter
    {
        // Tipografías y tamaños pensados para papel térmico angosto (~80mm).
        private const string FontFamilyName = "Consolas";
        private const double BaseFontSize = 11;
        private const double TitleFontSize = 14;
        private const double SmallFontSize = 9;

        // Ancho por defecto del rollo (~80mm ≈ 302px @ 96dpi) si el driver no lo reporta.
        public const double DefaultReceiptWidth = 302;

        /// <summary>
        /// Muestra el diálogo de impresión y manda a imprimir todas las órdenes.
        /// Devuelve false si el usuario cancela el diálogo o no hay órdenes.
        /// </summary>
        public static bool Print(IList<DeliveryOrder> orders)
        {
            if (orders == null || orders.Count == 0)
                return false;

            var printDialog = new PrintDialog();
            if (printDialog.ShowDialog() != true)
                return false;

            double pageWidth = printDialog.PrintableAreaWidth > 0
                ? printDialog.PrintableAreaWidth
                : DefaultReceiptWidth;

            FlowDocument document = BuildDocument(orders, pageWidth);
            IDocumentPaginatorSource source = document;

            string jobName = orders.Count == 1
                ? $"Orden de entrega - Factura {orders[0].BillLabel}"
                : $"Órdenes de entrega - Envío {orders[0].ShipmentCode}";

            printDialog.PrintDocument(source.DocumentPaginator, jobName);
            return true;
        }

        // ── Construcción del documento ──────────────────────────────
        /// <summary>
        /// Arma el documento con una sección (orden de entrega) por factura.
        /// Expuesto para poder previsualizar/probar el formato sin diálogo de impresión.
        /// </summary>
        public static FlowDocument BuildDocument(IList<DeliveryOrder> orders, double pageWidth)
        {
            var document = new FlowDocument
            {
                FontFamily = new FontFamily(FontFamilyName),
                FontSize = BaseFontSize,
                PageWidth = pageWidth,
                ColumnWidth = pageWidth,      // una sola columna a todo el ancho
                PagePadding = new Thickness(6, 8, 6, 8),
                TextAlignment = TextAlignment.Left
            };

            for (int i = 0; i < orders.Count; i++)
            {
                Section section = BuildOrderSection(orders[i]);
                // Cada orden (salvo la primera) arranca en página nueva → corte del recibo.
                if (i > 0)
                    section.BreakPageBefore = true;
                document.Blocks.Add(section);
            }

            return document;
        }

        private static Section BuildOrderSection(DeliveryOrder order)
        {
            var section = new Section();

            // Encabezado
            section.Blocks.Add(Centered("ORDEN DE ENTREGA", TitleFontSize, bold: true));
            section.Blocks.Add(Divider());

            // Datos del envío / factura
            section.Blocks.Add(LabeledLine("Envío:", $"#{order.ShipmentCode}"));
            section.Blocks.Add(LabeledLine("Factura:", order.BillLabel));
            section.Blocks.Add(LabeledLine("Fecha:", order.CreationDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)));
            section.Blocks.Add(Divider());

            // Datos del cliente y entregador
            section.Blocks.Add(LabeledLine("Cliente:", order.ClientName));
            section.Blocks.Add(LabeledLine("Dirección:", order.Address));
            section.Blocks.Add(LabeledLine("Entregador:", order.FreighterName));
            section.Blocks.Add(Divider());

            // Ítems
            section.Blocks.Add(Centered("ARTÍCULOS", BaseFontSize, bold: true));
            section.Blocks.Add(BuildItemsTable(order.Items));
            section.Blocks.Add(Divider());

            // Firma del cliente
            var sign = new Paragraph
            {
                Margin = new Thickness(0, 24, 0, 0),
                TextAlignment = TextAlignment.Center
            };
            sign.Inlines.Add(new Run("______________________________"));
            sign.Inlines.Add(new LineBreak());
            sign.Inlines.Add(new Run("Firma del cliente") { FontSize = SmallFontSize });
            section.Blocks.Add(sign);

            return section;
        }

        // ── Tabla de ítems ──────────────────────────────────────────
        private static Table BuildItemsTable(IList<DeliveryOrderItem> items)
        {
            var table = new Table
            {
                CellSpacing = 0,
                Margin = new Thickness(0, 4, 0, 4),
                FontSize = BaseFontSize
            };
            table.Columns.Add(new TableColumn { Width = new GridLength(2.2, GridUnitType.Star) }); // Código
            table.Columns.Add(new TableColumn { Width = new GridLength(5, GridUnitType.Star) });   // Ítem
            table.Columns.Add(new TableColumn { Width = new GridLength(1.6, GridUnitType.Star) }); // Cant.

            var group = new TableRowGroup();
            table.RowGroups.Add(group);

            // Encabezado
            group.Rows.Add(BuildRow("Cód.", "Artículo", "Cant.", header: true));

            foreach (var item in items)
            {
                string qty = item.Quantity.ToString("0.##", CultureInfo.InvariantCulture);
                group.Rows.Add(BuildRow(item.Code, item.Name, qty, header: false));
            }

            return table;
        }

        private static TableRow BuildRow(string col1, string col2, string col3, bool header)
        {
            var row = new TableRow();
            FontWeight weight = header ? FontWeights.Bold : FontWeights.Normal;

            row.Cells.Add(BuildCell(col1, weight, TextAlignment.Left));
            row.Cells.Add(BuildCell(col2, weight, TextAlignment.Left));
            row.Cells.Add(BuildCell(col3, weight, TextAlignment.Right));
            return row;
        }

        private static TableCell BuildCell(string text, FontWeight weight, TextAlignment alignment)
        {
            return new TableCell(new Paragraph(new Run(text ?? string.Empty))
            {
                FontWeight = weight,
                TextAlignment = alignment,
                Margin = new Thickness(0)
            })
            {
                Padding = new Thickness(0, 1, 2, 1),
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 0, 0, weight == FontWeights.Bold ? 0.5 : 0)
            };
        }

        // ── Helpers de bloques ──────────────────────────────────────
        private static Paragraph Centered(string text, double fontSize, bool bold)
        {
            return new Paragraph(new Run(text))
            {
                FontSize = fontSize,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 2)
            };
        }

        private static Paragraph LabeledLine(string label, string value)
        {
            var paragraph = new Paragraph
            {
                Margin = new Thickness(0, 0, 0, 1),
                TextAlignment = TextAlignment.Left
            };
            paragraph.Inlines.Add(new Run(label + " ") { FontWeight = FontWeights.Bold });
            paragraph.Inlines.Add(new Run(string.IsNullOrWhiteSpace(value) ? "-" : value));
            return paragraph;
        }

        private static Paragraph Divider()
        {
            return new Paragraph(new Run("------------------------------------------"))
            {
                Margin = new Thickness(0, 2, 0, 2),
                TextAlignment = TextAlignment.Center,
                FontSize = SmallFontSize
            };
        }
    }
}
