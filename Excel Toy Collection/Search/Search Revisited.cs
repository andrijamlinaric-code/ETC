using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelVSTO = Microsoft.Office.Tools.Excel;
using Office = Microsoft.Office.Core;
using Microsoft.Office.Tools.Excel;
using System.Windows.Forms;
using System.Data.OleDb;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Core;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;

namespace Excel_Toy_Collection.Search
{
    public static class Search_Revisited
    {
        public static void RegexFind(this Excel.Range rng, string pattern)
        {
            Excel.Worksheet worksheet = Globals.ThisAddIn.Application.ActiveSheet;
            Regex rgx = new Regex(pattern);
            foreach (Excel.Range cell in rng.Cells)
            {
                if (rgx.IsMatch(cell.Text))
                    MessageBox.Show(cell.Address);
            }
        }
        public static void Ssearch(string pattern)
        {

            /*
            Excel.Workbook b = Globals.ThisAddIn.Application.ActiveWorkbook;
            Excel.Worksheet c = b.Worksheets[1];
            var val = c.Cells.Find(a).Value;
            MessageBox.Show(val);
            */
        }
    }
}
