using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Excel_Toy_Collection.Export
{
    public partial class ExportForm : Form
    {
        public ExportForm()
        {
            InitializeComponent();
        }

        private void ExportForm_Load(object sender, EventArgs e)
        {
            foreach (Export.Exports_VanillaPlus.ExportFormat format in Enum.GetValues(typeof(Export.Exports_VanillaPlus.ExportFormat)))
            {
                lstFormats.Items.Add(format);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lstFormats_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(Globals.ThisAddIn.Application.Selection is Range))
            {
                MessageBox.Show("What you selected is not a range", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Range selection = Globals.ThisAddIn.Application.Selection;

            if (selection.Cells.Count > 100)
            {
                if(MessageBox.Show("You selected many cells. (This might take a long time)\r\n Do you want to continue?", "Sure?", MessageBoxButtons.YesNo)== DialogResult.No)
                {
                    return;
                }
            }

            txtOutput.Text = Export.Exports_VanillaPlus.Export(selection, (Exports_VanillaPlus.ExportFormat)lstFormats.SelectedItem).Replace("\n",Environment.NewLine);
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtOutput.Text);
        }
    }
}
