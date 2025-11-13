using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows;
using System.Windows.Media;

namespace Новотек
{
    class PrintService
    {
        public static void PrintReport(IEnumerable<dynamic> data, string title = "Ежемесячная статистика")
        {
            try
            {
                var printDialog = new PrintDialog();

                if (printDialog.ShowDialog() != true)
                    return;

                var document = new FlowDocument();
                document.FontFamily = new FontFamily("Arial");
                document.FontSize = 12;
                document.PagePadding = new Thickness(50);

                var header = new Paragraph(new Run(title))
                {
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 20)
                };
                document.Blocks.Add(header);

                var dateInfo = new Paragraph(new Run($"Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm}"))
                {
                    FontSize = 10,
                    FontStyle = FontStyles.Italic,
                    TextAlignment = TextAlignment.Right,
                    Margin = new Thickness(0, 0, 0, 10)
                };
                document.Blocks.Add(dateInfo);

                var table = new Table();
                document.Blocks.Add(table);


                for (int i = 0; i < 4; i++) 
                {
                    table.Columns.Add(new TableColumn());
                }


                var headerGroup = new TableRowGroup();
                table.RowGroups.Add(headerGroup);

                var headerRow = new TableRow { Background = Brushes.LightGray, FontWeight = FontWeights.Bold };
                headerGroup.Rows.Add(headerRow);


                headerRow.Cells.Add(CreateTableCell("Период", TextAlignment.Center));
                headerRow.Cells.Add(CreateTableCell("Количество платежей", TextAlignment.Center));
                headerRow.Cells.Add(CreateTableCell("Общая сумма", TextAlignment.Center));
                headerRow.Cells.Add(CreateTableCell("Средний платеж", TextAlignment.Center));


                var dataGroup = new TableRowGroup();
                table.RowGroups.Add(dataGroup);

                foreach (var item in data)
                {
                    var dataRow = new TableRow();
                    dataGroup.Rows.Add(dataRow);

                    dataRow.Cells.Add(CreateTableCell(item.Период?.ToString() ?? "", TextAlignment.Left));
                    dataRow.Cells.Add(CreateTableCell(item.Количество_платежей.ToString(), TextAlignment.Right));
                    dataRow.Cells.Add(CreateTableCell(item.Общая_сумма.ToString("N2"), TextAlignment.Right));
                    dataRow.Cells.Add(CreateTableCell(item.Средний_платеж.ToString("N2"), TextAlignment.Right));
                }

                printDialog.PrintDocument(
                    ((IDocumentPaginatorSource)document).DocumentPaginator,
                    title);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}");
            }
        }

        private static TableCell CreateTableCell(string content, TextAlignment alignment)
        {
            return new TableCell(new Paragraph(new Run(content))
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(6),
                TextAlignment = alignment
            });
        }
    }
}

