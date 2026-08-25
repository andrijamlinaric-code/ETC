using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using ExcelVSTO = Microsoft.Office.Tools.Excel;
using Office = Microsoft.Office.Core;
using Microsoft.Office.Tools.Excel;
using Excel_Toy_Collection.Search;
using System.Text.RegularExpressions;
using Microsoft.Office.Interop.Excel;

namespace Excel_Toy_Collection.Search
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
        }

        private void updateSelect(object sender, EventArgs e)
        {
            Range toSelect = null;
            foreach (ListViewItem foundCell in lstFound.SelectedItems)
            {
                Range cell = foundCell.Tag as Range;
                if (toSelect is null) toSelect = cell;
                toSelect = Globals.ThisAddIn.Application.Union(toSelect, cell);
            }
            if (!(toSelect is null))
                toSelect.Select();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string pattern = "";
            pattern = txtRegex.Text;

            Range all = Globals.ThisAddIn.Application.ActiveSheet.UsedRange.Cells;
            Range selection = Globals.ThisAddIn.Application.Range["A1"];
            try
            {
                selection = Globals.ThisAddIn.Application.Intersect(Globals.ThisAddIn.Application.Selection, all);
            }
            catch (Exception ex)
            {
                selection = all;
            }

            Range searchField = all;
            if (!(selection is null))
            {
                searchField = (selection.Count == 1 ? all : selection);
            }

            VBScript_RegExp_55.RegExp regex = new VBScript_RegExp_55.RegExp();

            regex.Pattern = pattern;

            regex.Global = chkGlobal.Checked;
            regex.Multiline = chkMulitline.Checked;
            regex.IgnoreCase = chkIgnoreCase.Checked;

            lstFound.Items.Clear();
            stslblfound.Text = "";
            try
            {
                regex.Test("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in Regex expression", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRegex.Select();
                return;
            }

            Range found = searchField.RegexFind(regex);
            if (found == null)
            {
                MessageBox.Show("Not found");
                return;
            }

            this.Height = (this.Height == this.MinimumSize.Height ? 420 : this.Height);
            
            stslblfound.Text = string.Format("Found {0} matched cells", found.Count);
            foreach (Range cell in found)
            {
                string[] cellDescription = new string[6];
                cellDescription[0] = cell.Parent.Parent.Name;
                cellDescription[1] = cell.Worksheet.Name;
                try
                {
                    cellDescription[2] = cell.Name.Name;
                }
                catch
                {
                    cellDescription[2] = "";
                }
                cellDescription[3] = cell.Address;
                cellDescription[4] = cell.Value.ToString();
                cellDescription[5] = cell.Formula;

                var row = new ListViewItem(cellDescription);
                row.Tag = cell;
                lstFound.Items.Add(row);
            }
            lstFound.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            lstFound.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            found.Select();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            string pattern = txtRegex.Text;
            string patternreplace = txtReplace.Text;

            VBScript_RegExp_55.RegExp regex = new VBScript_RegExp_55.RegExp();

            regex.Pattern = pattern;

            regex.Global = chkGlobal.Checked;
            regex.Multiline = chkMulitline.Checked;
            regex.IgnoreCase = chkIgnoreCase.Checked;

            try
            {
                regex.Replace("","");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in Regex expression", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRegex.Select();
                return;
            }

            Range all = Globals.ThisAddIn.Application.ActiveSheet.UsedRange.Cells;
            Range selection = Globals.ThisAddIn.Application.Range["A1"];
            try
            {
                selection = Globals.ThisAddIn.Application.Intersect(Globals.ThisAddIn.Application.Selection, all);
            }
            catch (Exception ex)
            {
                selection = all;
            }

            Range searchField = (selection.Count == 1 ? all : selection);

            searchField.RegexReplace(regex, patternreplace);

        }
    }
}
