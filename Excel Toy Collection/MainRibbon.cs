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
using Excel_Toy_Collection.Export;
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
            Range a = Globals.ThisAddIn.Application.ActiveCell;
            Range b = Globals.ThisAddIn.Application.Selection;
            //a.CurrentRegion.RegexFind(@"\d");
            SearchForm search = new SearchForm();
            search.Show();
            //a.Worksheet.Cells
        }

        private void btnExport_Click(object sender, RibbonControlEventArgs e)
        {
            (Globals.ThisAddIn.Application.Selection as Range).Export();
        }
    }
}
