using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelVSTO = Microsoft.Office.Tools.Excel;
using Office = Microsoft.Office.Core;
using Microsoft.Office.Tools.Excel;
using Microsoft.Office.Interop.Excel;
using System.Windows.Forms;

namespace Excel_Toy_Collection.Export
{
    public static class Exports_VanillaPlus
    {
        public enum ExportFormat
        {
            Markdown,
            CSV,
            HTML,
            LaTex
        }
        public static string Export(Range rng, ExportFormat frmt)
        {
            if (rng.Areas.Count != 1)
            {
                throw new ArgumentException("Range is not continuos",nameof(rng));
            }
            string result = string.Empty;
            switch(frmt){
                case ExportFormat.CSV:
                    result = CSVExport(rng);
                    break;
                case ExportFormat.Markdown:
                    result = MarkdownExport(rng);
                    break;
                case ExportFormat.HTML:
                    result = HTMLExport(rng);
                    break;
                case ExportFormat.LaTex:
                    result = LaTexExport(rng);
                    break;
            }
            return result;
        }
        private static string LaTexExport(Range data)
        {
            string output = string.Empty;
            output += @"\begin{tabular}";
            output += "{";
            for (int j = 1; j <= data.Columns.Count; j++)
            {
                switch((data.Cells[1, j] as Range).Borders[XlBordersIndex.xlEdgeLeft].LineStyle)
                {
                    case XlLineStyle.xlContinuous:
                        output += "|";
                        break;
                    case XlLineStyle.xlDouble:
                        output += "||";
                        break;
                }
                output += "c";
            }
            switch ((data.Cells[1, data.Columns.Count] as Range).Borders[XlBordersIndex.xlEdgeRight].LineStyle)
            {
                case XlLineStyle.xlContinuous:
                    output += "|";
                    break;
                case XlLineStyle.xlDouble:
                    output += "||";
                    break;
            }
            output += "}";
            output += "\n";
            for (int i = 1; i <= data.Rows.Count; i++)
            {
                output += "\t";
                for (int j = 1; j <= data.Columns.Count; j++)
                {
                    output += data.Cells[i, j].Text;
                    if (j < data.Columns.Count) output += " & ";
                }
                if (i < data.Rows.Count) output += @" \\";
                output += "\n";
            }
            output += @"\end{tabular}";
            return output;
        }
        private static string HTMLExport(Range data)
        {
            string output = string.Empty;
            output += "<table>\n";
            for (int i = 1; i<=data.Rows.Count; i++)
            {
                output += "\t<tr>\n";
                for (int j = 1; j<=data.Columns.Count; j++)
                {
                    if (string.IsNullOrEmpty((data.Cells[i, j] as Range).Text) && (data.Cells[i, j] as Range).MergeCells) continue;
                    output += "\t\t";
                    output += (i != 1 ? "<td" : "<th");
                    if ((data.Cells[i,j] as Range).MergeCells)
                    {
                        if ((data.Cells[i, j] as Range).MergeArea.Columns.Count != 1)
                            output += $" colspan={(data.Cells[i, j] as Range).MergeArea.Columns.Count}";
                        if ((data.Cells[i, j] as Range).MergeArea.Rows.Count != 1)
                            output += $" rowspan={(data.Cells[i, j] as Range).MergeArea.Rows.Count}";
                    }
                    output += ">";
                    output += (data.Cells[i, j] as Range).Text.ToString();
                    output += (i != 1 ? "</td>" : "</th>");
                    output += "\n";
                }
                output += "\t</tr>\n";
            }
            output += "</table>";
            return output;
        }
        private static string MarkdownExport(Range data)
        {
            string output = string.Empty;
            int[] width = new int[data.Columns.Count + 1];
            for (int i = 1; i<=data.Rows.Count; i++)
                for (int j = 1; j<=data.Columns.Count; j++)
                {
                    Range cell = data.Cells[i, j];
                    width[j] = Math.Max(width[j], cell.Text.ToString().Length);
                }

            for (int i = 1; i <= data.Rows.Count; i++)
            {
                output += "|";
                for (int j = 1; j <= data.Columns.Count; j++)
                {
                    output += " ";
                    string val = "";
                    try
                    {
                        val = (data.Cells[i, j] as Range).Text.ToString();
                    }
                    catch
                    {

                    }
                    output += val;
                    output += new string(' ', width[j] - val.Length);
                    output += " |";
                }
                output += "\n";
                if (i == 1)
                {
                    output += "|";
                    for (int j = 1; j <= data.Columns.Count; j++)
                    {
                        if ((data.Cells[1, j] as Range).HorizontalAlignment == -4131 || (data.Cells[1, j] as Range).HorizontalAlignment == -4108)
                            output += ":";
                        else output += " ";
                        output += new string('-', width[j]);
                        if ((data.Cells[1, j] as Range).HorizontalAlignment == -4152 || (data.Cells[1, j] as Range).HorizontalAlignment == -4108)
                            output += ":";
                        else output += " ";
                        output += "|";
                    }
                    output += "\n";
                }
            }

            return output;
        }
        private static string CSVExport(Range rng)
        {
            string output = string.Empty;
            for (int i = 1; i <= rng.Rows.Count; i++)
            {
                for (int j = 1; j <= rng.Columns.Count; j++)
                {
                    try
                    {
                        output += "\"" + rng.Cells[i, j].Value2.ToString() + "\"";
                    }
                    catch
                    {
                        output += "";
                    }
                    if (j < rng.Columns.Count) output += ",";
                }
                output += "\n";
            }
            return output;
        }
    }
}
