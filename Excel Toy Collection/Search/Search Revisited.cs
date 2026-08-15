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
        public static Excel.Range RegexFind(this Excel.Range rng, VBScript_RegExp_55.RegExp rgx)
        {
            try
            {
                rgx.Test("");
            }
            catch(Exception ex) {
                throw new ArgumentException("Invalid Regular Expression", nameof(rgx));
            }
            Range result = null;
            foreach (Excel.Range cell in rng.Cells)
            {
                if (rgx.Test(cell.Text))
                {
                    if (result is null) result = cell;
                    else result = Globals.ThisAddIn.Application.Union(result, cell);
                }
            }
            return result;
        }

        public static void RegexReplace(this Excel.Range rng, VBScript_RegExp_55.RegExp rgx, string replacement)
        {
            try
            {
                rgx.Replace("","");
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Invalid Regular Expression", nameof(rgx));
            }
            Range result = null;
            foreach (Range cell in rng.Cells)
            {
                cell.Value = rgx.Replace(cell.Text, replacement);
            }
            /*
            string[,] cells;

            foreach(var val in cells)
            {
                rgx.Replace(val, replacement);
            }
            string output = string.Join("\t", string.Join("\n", cells));
            MessageBox.Show(output);
            */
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
