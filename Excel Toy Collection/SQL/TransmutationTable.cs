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
//using Microsoft.Office.Tools.Excel;
using System.Windows.Forms;
using System.Data.OleDb;
using Microsoft.Vbe.Interop;

namespace Excel_Toy_Collection
{
    public class TransmutationTable
    {
        public static void SQLfetch(string conn, string cmd)
        {
            //ExcelVSTO.Worksheet sheet = Globals.Factory.GetVstoObject(Globals.ThisAddIn.Application.ActiveSheet);
            ADODB.Connection connection = new ADODB.Connection();
            connection.ConnectionString = conn;
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error connecting: {ex.Message}; Connection string maybe invalid");
            }
            ADODB.Recordset recordset = new ADODB.Recordset();
            ADODB.Command command = new ADODB.Command();
            command.CommandType = ADODB.CommandTypeEnum.adCmdText;
            command.CommandText = cmd;
            command.ActiveConnection = connection;
            recordset.Source = command;
            //recordset.ActiveConnection = connection;
            recordset.CursorType = ADODB.CursorTypeEnum.adOpenStatic;

            try
            {
                recordset.Open();
            }
            catch (Exception ex)
            {
                connection.Close();
                throw new ArgumentException($"Error in recordset: {ex.Message}; SQL query maybe invalid");
            }

            Worksheet sheet = Globals.ThisAddIn.Application.Sheets.Add();

            sheet.Cells[2,1].CopyFromRecordset(recordset);

            for (int i = 1; i<=recordset.Fields.Count; i++)
            {
                (sheet.Cells[1, i] as Range).Value = recordset.Fields[i - 1].Name;
            }

            sheet.Columns.AutoFit();

            recordset.Close();
            connection.Close();

            //CodeModule a = Globals.ThisAddIn.Application.VBE.SelectedVBComponent.CodeModule;
            //MessageBox.Show(a.Name);
        }
    }
}
