using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using Office = Microsoft.Office.Core;
using Microsoft.Office.Tools.Excel;
using Excel_Toy_Collection.Search;
//using Application = Globals.ThisAddIn.Application;

namespace Excel_Toy_Collection
{
    public partial class MainRibbon
    {
        private void MainRibbon_Load(object sender, RibbonUIEventArgs e)
        {
            
        }

        private void btnTransform_Click(object sender, RibbonControlEventArgs e)
        {
            TransmutationTable.DoTransform();
            //Search.Search_Revisited.Search("ABC");
            Globals.ThisAddIn.Application.ActiveCell.Style = Globals.ThisAddIn.Application.ActiveWorkbook.Styles["Custom"];
            Globals.ThisAddIn.Application.ActiveCell.Value = 99999.99;
        }

        private void btnRgxSearch_Click(object sender, RibbonControlEventArgs e)
        {
            Excel.Range a = Globals.ThisAddIn.Application.ActiveCell;
            Excel.Range b = Globals.ThisAddIn.Application.Selection;
            a.CurrentRegion.RegexFind(@"[0-9]");

            //a.Worksheet.Cells
        }
    }
}
