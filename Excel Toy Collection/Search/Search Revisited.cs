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
            Range[] matches = new Range[29];
            int matched_count = 0;
            foreach (Excel.Range cell in rng.Cells)
            {
                if (rgx.Test(cell.Text))
                {
                    if (result is null)
                    {
                        result = cell;
                        for (int i = 0; i < matches.Length; i++) matches[i] = result;
                    }
                    else
                    {
                        matches[matched_count++] = cell;
                        if (matched_count  == matches.Length)
                        {
                            matched_count = 0;
                            result = Globals.ThisAddIn.Application.Union(result,
                                matches[0],
                                matches[1],
                                matches[2],
                                matches[3],
                                matches[4],
                                matches[5],
                                matches[6],
                                matches[7],
                                matches[8],
                                matches[9],
                                matches[10],
                                matches[11],
                                matches[12],
                                matches[13],
                                matches[14],
                                matches[15],
                                matches[16],
                                matches[17],    
                                matches[18],
                                matches[19],
                                matches[20],
                                matches[21],
                                matches[22],
                                matches[23],
                                matches[24],
                                matches[25],
                                matches[26],
                                matches[27],
                                matches[28]
                                );
                        }
                    }
                }
            }
            if (!(result is null))
            {
                result = Globals.ThisAddIn.Application.Union(result,
                    matches[0],
                    matches[1],
                    matches[2],
                    matches[3],
                    matches[4],
                    matches[5],
                    matches[6],
                    matches[7],
                    matches[8],
                    matches[9],
                    matches[10],
                    matches[11],
                    matches[12],
                    matches[13],
                    matches[14],
                    matches[15],
                    matches[16],
                    matches[17],
                    matches[18],
                    matches[19],
                    matches[20],
                    matches[21],
                    matches[22],
                    matches[23],
                    matches[24],
                    matches[25],
                    matches[26],
                    matches[27],
                    matches[28]
                    );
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
