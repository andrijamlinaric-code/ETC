using Microsoft.Office.Interop.Excel;
using System;
using System.CodeDom;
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
using Microsoft.Vbe.Interop;

namespace Excel_Toy_Collection
{
    public class TransmutationTable
    {
        public static void DoTransform()
        {
            Globals.ThisAddIn.Application.ActiveCell.Value = "ABC";
            ExcelVSTO.Worksheet sheet =
                Globals.Factory.GetVstoObject(Globals.ThisAddIn.Application.ActiveSheet);
            ADODB.Connection connection;
            ADODB.Recordset recordset;
            CodeModule a = Globals.ThisAddIn.Application.VBE.SelectedVBComponent.CodeModule;
            MessageBox.Show(a.Name);
        }
    }
}
