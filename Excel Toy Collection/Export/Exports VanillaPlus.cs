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
            CSV
        }
        public static void Export(this Range rng, ExportFormat frmt)
        {
            if (rng.Areas.Count != 1)
            {
                throw new ArgumentException("Range is not continuos",nameof(rng));
            }
            string[,] data = new string[rng.Rows.Count, rng.Columns.Count];
            for (int i = 0; i<rng.Rows.Count; i++)
            {
                for (int j = 0; j < rng.Columns.Count; j++)
                {
                    data[i, j] = rng.Cells[i, j].Text;
                }
            }
            MessageBox.Show(data.ToString());
            switch(frmt){
                case ExportFormat.CSV:
                    break;
            }
        }

        private static string CSVExport(string[,] data)
        {
            string output = string.Empty;
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j<data.GetLength(1); j++)
                {
                    output += data[i, j].ToString();
                    output += ",";
                }
            }
            return "";
        }
    }
}
