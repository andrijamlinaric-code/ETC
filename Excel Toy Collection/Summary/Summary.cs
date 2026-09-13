using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Tools.Excel;
using Excel = Microsoft.Office.Interop.Excel;

namespace Excel_Toy_Collection.Summary
{
    public partial class Summary : Form
    {
        public Summary()
        {
            InitializeComponent();
        }
        private void CopyLabel_Click(object sender, EventArgs e)
        {
            if (!(sender is Label)) return;
            tsslblNotify.Text = string.Format("Copied {0} to clipboard", ((Label)sender).Text);
            Clipboard.SetText(((Label)sender).Text);
        }

        private void Summary_Load(object sender, EventArgs e)
        {
            if (!(Globals.ThisAddIn.Application.Selection is Excel.Range))
            {
                MessageBox.Show("What you selected is not a range", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            Yet_Another_Summary sel = new Yet_Another_Summary(Globals.ThisAddIn.Application.Selection);
            List<string> NumberDescitption = new List<string>
            {
                "Harmonic mean",
                "Geometric mean",
                "Arithmetic mean",
                "Quadratic mean",
                "Cubic mean",
                "Maximum value",
                "Minimum value",
                "Median",
                "Mode",
            };
            List<double> NumberInicators = new List<double>
            {
                sel.HarmonicMean(),
                sel.GeometricMean(),
                sel.ArithmeticMean(),
                sel.QuadraticMean(),
                sel.CubicMean(),
                sel.Min(),
                sel.Max(),
                sel.Median(),
                sel.Mode()
            };
            List <Label> ListForNumbers = new List<Label>();
            foreach (string desc in NumberDescitption)
            {
                ListForNumbers.Add(new Label
                {
                    Text = desc,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    AutoSize = true
                });
            }
            for (int i = 0; i<ListForNumbers.Count; i++)
            {
                //tblNumbers.RowCount += 1;
                tblNumbers.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                tblNumbers.Controls.Add(ListForNumbers[i]);
                Label lbl = new Label
                {
                    Text = NumberInicators[i].ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    AutoSize = true,
                };
                lbl.Click += CopyLabel_Click;
                tblNumbers.Controls.Add(lbl);
            }
        }
    }
}
