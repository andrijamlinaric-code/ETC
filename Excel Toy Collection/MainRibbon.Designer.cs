namespace Excel_Toy_Collection
{
    partial class MainRibbon : Microsoft.Office.Tools.Ribbon.RibbonBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public MainRibbon()
            : base(Globals.Factory.GetRibbonFactory())
        {
            InitializeComponent();
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ETCTab = this.Factory.CreateRibbonTab();
            this.grpData = this.Factory.CreateRibbonGroup();
            this.TabHome = this.Factory.CreateRibbonTab();
            this.group2 = this.Factory.CreateRibbonGroup();
            this.btnTransform = this.Factory.CreateRibbonButton();
            this.btnRgxSearch = this.Factory.CreateRibbonButton();
            this.btnExport = this.Factory.CreateRibbonSplitButton();
            this.btnExportCSV = this.Factory.CreateRibbonButton();
            this.btnExportMarkdown = this.Factory.CreateRibbonButton();
            this.btnHTML = this.Factory.CreateRibbonButton();
            this.btnLaTex = this.Factory.CreateRibbonButton();
            this.button2 = this.Factory.CreateRibbonButton();
            this.grpSQL = this.Factory.CreateRibbonGroup();
            this.btnExecute = this.Factory.CreateRibbonButton();
            this.ebxSQLCommand = this.Factory.CreateRibbonEditBox();
            this.ebxConnString = this.Factory.CreateRibbonEditBox();
            this.ETCTab.SuspendLayout();
            this.grpData.SuspendLayout();
            this.TabHome.SuspendLayout();
            this.group2.SuspendLayout();
            this.grpSQL.SuspendLayout();
            this.SuspendLayout();
            // 
            // ETCTab
            // 
            this.ETCTab.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.ETCTab.Groups.Add(this.grpSQL);
            this.ETCTab.Groups.Add(this.grpData);
            this.ETCTab.Label = "ETC";
            this.ETCTab.Name = "ETCTab";
            // 
            // grpData
            // 
            this.grpData.Items.Add(this.btnTransform);
            this.grpData.Items.Add(this.btnRgxSearch);
            this.grpData.Items.Add(this.btnExport);
            this.grpData.Label = "Data Manipulation";
            this.grpData.Name = "grpData";
            // 
            // TabHome
            // 
            this.TabHome.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.TabHome.ControlId.OfficeId = "TabHome";
            this.TabHome.Groups.Add(this.group2);
            this.TabHome.Label = "TabHome";
            this.TabHome.Name = "TabHome";
            // 
            // group2
            // 
            this.group2.Items.Add(this.button2);
            this.group2.Label = "group2";
            this.group2.Name = "group2";
            // 
            // btnTransform
            // 
            this.btnTransform.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnTransform.Label = "Transform";
            this.btnTransform.Name = "btnTransform";
            this.btnTransform.ShowImage = true;
            this.btnTransform.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTransform_Click);
            // 
            // btnRgxSearch
            // 
            this.btnRgxSearch.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnRgxSearch.Label = "Regex Search";
            this.btnRgxSearch.Name = "btnRgxSearch";
            this.btnRgxSearch.ShowImage = true;
            this.btnRgxSearch.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnRgxSearch_Click);
            // 
            // btnExport
            // 
            this.btnExport.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnExport.Items.Add(this.btnExportCSV);
            this.btnExport.Items.Add(this.btnExportMarkdown);
            this.btnExport.Items.Add(this.btnHTML);
            this.btnExport.Items.Add(this.btnLaTex);
            this.btnExport.Label = "Export";
            this.btnExport.Name = "btnExport";
            this.btnExport.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnExport_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.Label = "CSV";
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.ShowImage = true;
            this.btnExportCSV.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnExportCSV_Click);
            // 
            // btnExportMarkdown
            // 
            this.btnExportMarkdown.Label = "Markdown";
            this.btnExportMarkdown.Name = "btnExportMarkdown";
            this.btnExportMarkdown.ShowImage = true;
            this.btnExportMarkdown.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnExportMarkdown_Click);
            // 
            // btnHTML
            // 
            this.btnHTML.Label = "HTML";
            this.btnHTML.Name = "btnHTML";
            this.btnHTML.ShowImage = true;
            this.btnHTML.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnHTML_Click);
            // 
            // btnLaTex
            // 
            this.btnLaTex.Label = "LaTex";
            this.btnLaTex.Name = "btnLaTex";
            this.btnLaTex.ShowImage = true;
            this.btnLaTex.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnLaTex_Click);
            // 
            // button2
            // 
            this.button2.Label = "btn TEST";
            this.button2.Name = "button2";
            this.button2.ShowImage = true;
            // 
            // grpSQL
            // 
            this.grpSQL.Items.Add(this.btnExecute);
            this.grpSQL.Items.Add(this.ebxSQLCommand);
            this.grpSQL.Items.Add(this.ebxConnString);
            this.grpSQL.Label = "SQL Driver";
            this.grpSQL.Name = "grpSQL";
            // 
            // btnExecute
            // 
            this.btnExecute.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnExecute.Label = "Execute";
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.ShowImage = true;
            // 
            // ebxSQLCommand
            // 
            this.ebxSQLCommand.Label = "SQL Command";
            this.ebxSQLCommand.Name = "ebxSQLCommand";
            // 
            // ebxConnString
            // 
            this.ebxConnString.Label = "Connection String";
            this.ebxConnString.Name = "ebxConnString";
            // 
            // MainRibbon
            // 
            this.Name = "MainRibbon";
            this.RibbonType = "Microsoft.Excel.Workbook";
            this.Tabs.Add(this.ETCTab);
            this.Tabs.Add(this.TabHome);
            this.Load += new Microsoft.Office.Tools.Ribbon.RibbonUIEventHandler(this.MainRibbon_Load);
            this.ETCTab.ResumeLayout(false);
            this.ETCTab.PerformLayout();
            this.grpData.ResumeLayout(false);
            this.grpData.PerformLayout();
            this.TabHome.ResumeLayout(false);
            this.TabHome.PerformLayout();
            this.group2.ResumeLayout(false);
            this.group2.PerformLayout();
            this.grpSQL.ResumeLayout(false);
            this.grpSQL.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal Microsoft.Office.Tools.Ribbon.RibbonTab ETCTab;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup grpData;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTransform;
        internal Microsoft.Office.Tools.Ribbon.RibbonTab TabHome;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup group2;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton button2;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnRgxSearch;
        internal Microsoft.Office.Tools.Ribbon.RibbonSplitButton btnExport;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExportCSV;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExportMarkdown;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnHTML;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnLaTex;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup grpSQL;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExecute;
        internal Microsoft.Office.Tools.Ribbon.RibbonEditBox ebxSQLCommand;
        internal Microsoft.Office.Tools.Ribbon.RibbonEditBox ebxConnString;
    }

    partial class ThisRibbonCollection
    {
        internal MainRibbon MainRibbon
        {
            get { return this.GetRibbon<MainRibbon>(); }
        }
    }
}
