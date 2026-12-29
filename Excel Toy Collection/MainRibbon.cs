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
using System.Windows.Forms;
using System.Xml;
using Excel_Toy_Collection.SQL;
using Excel_Toy_Collection.Conversion;
using Excel_Toy_Collection.Summary;
using Excel_Toy_Collection.HotKeys;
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
            //TransmutationTable.DoTransform();
            //Search.Search_Revisited.Search("ABC");
            //Globals.ThisAddIn.Application.ActiveCell.Style = Globals.ThisAddIn.Application.ActiveWorkbook.Styles["Custom"];
            //Globals.ThisAddIn.Application.ActiveCell.Value = 99999.99;
        }

        private void btnRgxSearch_Click(object sender, RibbonControlEventArgs e)
        {
            //a.CurrentRegion.RegexFind(@"\d");
            SearchForm search = new SearchForm();
            search.Show();
            //a.Worksheet.Cells
        }

        private void btnExport_Click(object sender, RibbonControlEventArgs e)
        {
            ExportForm export = new ExportForm();
            export.Show();
        }

        private bool btnExport_Check()
        {
            if (!(Globals.ThisAddIn.Application.Selection is Range))
            {
                MessageBox.Show("What you selected is not a range", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if ((Globals.ThisAddIn.Application.Selection as Range).Cells.Count > 100)
            {
                if (MessageBox.Show("You selected many cells. (This might take a long time)\r\n Do you want to continue?", "Sure?", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    return false;
                }
            }
            return true;
        }
        private void btnExportCSV_Click(object sender, RibbonControlEventArgs e)
        {
            if (!btnExport_Check()) return;
            Globals.ThisAddIn.Application.StatusBar = "Output was copied to Clipboard";
            string output = Exports_VanillaPlus.Export(Globals.ThisAddIn.Application.Selection, Exports_VanillaPlus.ExportFormat.CSV);
            Clipboard.SetText(output);
            Globals.ThisAddIn.Application.StatusBar = false;
        }

        private void btnExportMarkdown_Click(object sender, RibbonControlEventArgs e)
        {
            if (!btnExport_Check()) return;
            Globals.ThisAddIn.Application.StatusBar = "Output was copied to Clipboard";
            string output = Exports_VanillaPlus.Export(Globals.ThisAddIn.Application.Selection, Exports_VanillaPlus.ExportFormat.Markdown);
            Clipboard.SetText(output);
            Globals.ThisAddIn.Application.StatusBar = false;
        }

        private void btnHTML_Click(object sender, RibbonControlEventArgs e)
        {
            if (!btnExport_Check()) return;
            Globals.ThisAddIn.Application.StatusBar = "Output was copied to Clipboard";
            string output = Exports_VanillaPlus.Export(Globals.ThisAddIn.Application.Selection, Exports_VanillaPlus.ExportFormat.HTML);
            Clipboard.SetText(output);
            Globals.ThisAddIn.Application.StatusBar = false;
        }

        private void btnLaTex_Click(object sender, RibbonControlEventArgs e)
        {
            if (!btnExport_Check()) return;
            Globals.ThisAddIn.Application.StatusBar = "Output was copied to Clipboard";
            string output = Exports_VanillaPlus.Export(Globals.ThisAddIn.Application.Selection, Exports_VanillaPlus.ExportFormat.LaTex);
            Clipboard.SetText(output);
            Globals.ThisAddIn.Application.StatusBar = false;
        }

        private void btnExecute_Click(object sender, RibbonControlEventArgs e)
        {
            try
            {
                TransmutationTable.SQLfetch(ebxConnString.Text, ebxSQLCommand.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grpSQL_DialogLauncherClick(object sender, RibbonControlEventArgs e)
        {
            SQLForm SQLform = new SQLForm();
            SQLform.Show();
        }

        private void btnConvert_Click(object sender, RibbonControlEventArgs e)
        {
            Conversion.Conversion conversionForm = new Conversion.Conversion();
            conversionForm.Show();
        }

        private void btnSummary_Click(object sender, RibbonControlEventArgs e)
        {
            if (!(Globals.ThisAddIn.Application.Selection is Range))
            {
                MessageBox.Show("What you selected is not a range", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Yet_Another_Summary a = new Yet_Another_Summary(Globals.ThisAddIn.Application.Selection);
            Summary.Summary sumForm = new Summary.Summary();
            sumForm.Show();
        }

        private void btnKeyboard_Click(object sender, RibbonControlEventArgs e)
        {
            Just_Enough_Keybindings searchWindows = new Just_Enough_Keybindings();
            searchWindows.Show();
        }
    }
}
