using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Excel = Microsoft.Office.Interop.Excel;
using Office = Microsoft.Office.Core;
using Microsoft.Office.Tools.Excel;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Core;
using System.Windows.Forms;

namespace Excel_Toy_Collection
{
    public partial class ThisAddIn
    {
        private void ThisAddIn_Startup(object sender, System.EventArgs e)
        {
            /*
            try
            {
                Excel.Style myStyle = Globals.ThisAddIn.Application.ActiveWorkbook.Styles.Add("Custom");
                myStyle.IncludeNumber = true;
                myStyle.NumberFormat = "0,00#.##";
                myStyle.IncludePatterns = false;
                myStyle.IncludeProtection = false;
                myStyle.IncludeFont = false;
                myStyle.IncludeBorder = false;
                myStyle.IncludeAlignment = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            */
        }

        private void ThisAddIn_Shutdown(object sender, System.EventArgs e)
        {
        }

        #region VSTO generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InternalStartup()
        {
            this.Startup += new System.EventHandler(ThisAddIn_Startup);
            this.Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
        }
        
        #endregion
    }
}
