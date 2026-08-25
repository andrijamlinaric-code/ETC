using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Excel_Toy_Collection.SQL
{
    public partial class SQLForm : Form
    {
        public SQLForm()
        {
            InitializeComponent();
        }

        private void lnkHint_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.connectionstrings.com/");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Globals.Ribbons.MainRibbon.ebxConnString.Text = txtConnString.Text;
            Globals.Ribbons.MainRibbon.ebxSQLCommand.Text = txtSQL.Text;
            Close();
        }

        private void SQLForm_Load(object sender, EventArgs e)
        {

        }

        private void SQLForm_Shown(object sender, EventArgs e)
        {
            txtConnString.Text = Globals.Ribbons.MainRibbon.ebxConnString.Text;
            txtSQL.Text = Globals.Ribbons.MainRibbon.ebxSQLCommand.Text;
        }
    }
}
