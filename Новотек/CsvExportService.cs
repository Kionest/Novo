using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Новотек
{
    class CsvExportService
    {
        public static void ExportToCsv(IEnumerable<dynamic> data, string defaultFileName = "report")
        {
            try
            {
                if (data == null || !data.Any())
                {
                    MessageBox.Show("Нет данных для экспорта.");
                    return;
                }

                decimal totalAmount = 0;
                int totalCount = 0;

                var htmlContent = new StringBuilder();
                htmlContent.AppendLine("<!DOCTYPE html>");
                htmlContent.AppendLine("<html>");
                htmlContent.AppendLine("<head>");
                htmlContent.AppendLine("<meta charset=\"UTF-8\">");
                htmlContent.AppendLine("<title>Отчет по платежам</title>");
                htmlContent.AppendLine("<style>");
                htmlContent.AppendLine("body { font-family: Arial, sans-serif; margin: 40px; }");
                htmlContent.AppendLine("table { border-collapse: collapse; width: 100%; margin: 20px 0; }");
                htmlContent.AppendLine("th, td { border: 1px solid #000; padding: 8px; text-align: center; }");
                htmlContent.AppendLine("th { background-color: #f2f2f2; font-weight: bold; }");
                htmlContent.AppendLine(".header { font-size: 16px; font-weight: bold; margin-bottom: 10px; }");
                htmlContent.AppendLine(".footer { margin-top: 20px; font-size: 12px; }");
                htmlContent.AppendLine(".total-row { font-weight: bold; background-color: #e6f3ff; }");
                htmlContent.AppendLine("</style>");
                htmlContent.AppendLine("</head>");
                htmlContent.AppendLine("<body>");


                htmlContent.AppendLine($"<div class=\"header\">Отчет: Ежемесячная статистика платежей</div>");
                htmlContent.AppendLine($"<div>Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}</div>");
                htmlContent.AppendLine("<br>");


                htmlContent.AppendLine("<table>");


                htmlContent.AppendLine("<tr>");
                htmlContent.AppendLine("<th>Период</th>");
                htmlContent.AppendLine("<th>Количество платежей</th>");
                htmlContent.AppendLine("<th>Общая сумма</th>");
                htmlContent.AppendLine("<th>Средний платеж</th>");
                htmlContent.AppendLine("</tr>");

                foreach (var item in data)
                {
                    htmlContent.AppendLine("<tr>");
                    htmlContent.AppendLine($"<td>{item.Период}</td>");
                    htmlContent.AppendLine($"<td>{item.Количество_платежей}</td>");
                    htmlContent.AppendLine($"<td>{Convert.ToDecimal(item.Общая_сумма):N2}</td>");
                    htmlContent.AppendLine($"<td>{Convert.ToDecimal(item.Средний_платеж):N2}</td>");
                    htmlContent.AppendLine("</tr>");

                    totalAmount += Convert.ToDecimal(item.Общая_сумма);
                    totalCount += Convert.ToInt32(item.Количество_платежей);
                }


                htmlContent.AppendLine("<tr class=\"total-row\">");
                htmlContent.AppendLine("<td>ИТОГО</td>");
                htmlContent.AppendLine($"<td>{totalCount}</td>");
                htmlContent.AppendLine($"<td>{totalAmount:N2}</td>");
                htmlContent.AppendLine($"<td>{(totalCount > 0 ? totalAmount / totalCount : 0):N2}</td>");
                htmlContent.AppendLine("</tr>");

                htmlContent.AppendLine("</table>");


                htmlContent.AppendLine("<div class=\"footer\">");
                htmlContent.AppendLine($"<div>Всего записей: {data.Count()}</div>");
                htmlContent.AppendLine($"<div>Общая сумма всех платежей: {totalAmount:N2}</div>");
                htmlContent.AppendLine($"<div>Средний платеж по всем периодам: {(totalCount > 0 ? totalAmount / totalCount : 0):N2}</div>");
                htmlContent.AppendLine("</div>");

                htmlContent.AppendLine("</body>");
                htmlContent.AppendLine("</html>");


                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "HTML файлы (*.html)|*.html|Все файлы (*.*)|*.*",
                    FileName = $"Отчет_платежи_{DateTime.Now:yyyyMMdd_HHmmss}.html",
                    Title = "Сохранить отчет"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    System.IO.File.WriteAllText(saveFileDialog.FileName, htmlContent.ToString(), Encoding.UTF8);

                    var result = MessageBox.Show("HTML отчет создан! Хотите открыть его сейчас?",
                                              "Успешно",
                                              MessageBoxButton.YesNo,
                                              MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}

