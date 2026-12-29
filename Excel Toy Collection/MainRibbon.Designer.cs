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
            Microsoft.Office.Tools.Ribbon.RibbonDialogLauncher ribbonDialogLauncherImpl1 = this.Factory.CreateRibbonDialogLauncher();
            this.ETCTab = this.Factory.CreateRibbonTab();
            this.grpSQL = this.Factory.CreateRibbonGroup();
            this.btnExecute = this.Factory.CreateRibbonButton();
            this.ebxConnString = this.Factory.CreateRibbonEditBox();
            this.ebxSQLCommand = this.Factory.CreateRibbonEditBox();
            this.grpData = this.Factory.CreateRibbonGroup();
            this.btnRgxSearch = this.Factory.CreateRibbonButton();
            this.btnExport = this.Factory.CreateRibbonSplitButton();
            this.btnExportCSV = this.Factory.CreateRibbonButton();
            this.btnExportMarkdown = this.Factory.CreateRibbonButton();
            this.btnExportHTML = this.Factory.CreateRibbonButton();
            this.btnExportLaTex = this.Factory.CreateRibbonButton();
            this.btnConvert = this.Factory.CreateRibbonButton();
            this.btnSummary = this.Factory.CreateRibbonButton();
            this.btnKeyboard = this.Factory.CreateRibbonButton();
            this.btnTransform = this.Factory.CreateRibbonButton();
            this.TabHome = this.Factory.CreateRibbonTab();
            this.group2 = this.Factory.CreateRibbonGroup();
            this.button2 = this.Factory.CreateRibbonButton();
            this.ETCTab.SuspendLayout();
            this.grpSQL.SuspendLayout();
            this.grpData.SuspendLayout();
            this.TabHome.SuspendLayout();
            this.group2.SuspendLayout();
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
            // grpSQL
            // 
            this.grpSQL.DialogLauncher = ribbonDialogLauncherImpl1;
            this.grpSQL.Items.Add(this.btnExecute);
            this.grpSQL.Items.Add(this.ebxConnString);
            this.grpSQL.Items.Add(this.ebxSQLCommand);
            this.grpSQL.Label = "SQL Driver";
            this.grpSQL.Name = "grpSQL";
            this.grpSQL.DialogLauncherClick += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.grpSQL_DialogLauncherClick);
            // 
            // btnExecute
            // 
            this.btnExecute.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnExecute.Label = "Execute";
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.OfficeImageId = "AdpViewSqlPane";
            this.btnExecute.ShowImage = true;
            this.btnExecute.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnExecute_Click);
            // 
            // ebxConnString
            // 
            this.ebxConnString.Label = "Connection String";
            this.ebxConnString.Name = "ebxConnString";
            this.ebxConnString.Text = null;
            // 
            // ebxSQLCommand
            // 
            this.ebxSQLCommand.Label = "SQL Command";
            this.ebxSQLCommand.Name = "ebxSQLCommand";
            this.ebxSQLCommand.Text = null;
            // 
            // grpData
            // 
            this.grpData.Items.Add(this.btnRgxSearch);
            this.grpData.Items.Add(this.btnExport);
            this.grpData.Items.Add(this.btnConvert);
            this.grpData.Items.Add(this.btnSummary);
            this.grpData.Items.Add(this.btnKeyboard);
            this.grpData.Items.Add(this.btnTransform);
            this.grpData.Label = "Data Manipulation";
            this.grpData.Name = "grpData";
            // 
            // btnRgxSearch
            // 
            this.btnRgxSearch.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnRgxSearch.Label = "Regex Search";
            this.btnRgxSearch.Name = "btnRgxSearch";
            this.btnRgxSearch.OfficeImageId = "ChartQuickExplore";
            this.btnRgxSearch.ShowImage = true;
            this.btnRgxSearch.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnRgxSearch_Click);
            // 
            // btnExport
            // 
            this.btnExport.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnExport.Items.Add(this.btnExportCSV);
            this.btnExport.Items.Add(this.btnExportMarkdown);
            this.btnExport.Items.Add(this.btnExportHTML);
            this.btnExport.Items.Add(this.btnExportLaTex);
            this.btnExport.Label = "Export";
            this.btnExport.Name = "btnExport";
            this.btnExport.OfficeImageId = "ExportLotus";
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
            // btnExportHTML
            // 
            this.btnExportHTML.Label = "HTML";
            this.btnExportHTML.Name = "btnExportHTML";
            this.btnExportHTML.ShowImage = true;
            this.btnExportHTML.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnHTML_Click);
            // 
            // btnExportLaTex
            // 
            this.btnExportLaTex.Label = "LaTex";
            this.btnExportLaTex.Name = "btnExportLaTex";
            this.btnExportLaTex.ShowImage = true;
            this.btnExportLaTex.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnLaTex_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnConvert.Label = "Convert";
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.OfficeImageId = "TableConvertToRange";
            this.btnConvert.ShowImage = true;
            this.btnConvert.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnConvert_Click);
            // 
            // btnSummary
            // 
            this.btnSummary.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnSummary.Label = "Summary";
            this.btnSummary.Name = "btnSummary";
            this.btnSummary.OfficeImageId = "AutoSummaryToolsMenu";
            this.btnSummary.ShowImage = true;
            this.btnSummary.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnSummary_Click);
            // 
            // btnKeyboard
            // 
            this.btnKeyboard.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnKeyboard.Label = "Keyboard Shortcuts";
            this.btnKeyboard.Name = "btnKeyboard";
            this.btnKeyboard.OfficeImageId = "HelpKeyboardShortcuts";
            this.btnKeyboard.ShowImage = true;
            this.btnKeyboard.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKeyboard_Click);
            // 
            // btnTransform
            // 
            this.btnTransform.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnTransform.Label = "Transform";
            this.btnTransform.Name = "btnTransform";
            this.btnTransform.ShowImage = true;
            this.btnTransform.Visible = false;
            this.btnTransform.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTransform_Click);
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
            // button2
            // 
            this.button2.Label = "btn TEST";
            this.button2.Name = "button2";
            this.button2.ShowImage = true;
            this.button2.Visible = false;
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
            this.grpSQL.ResumeLayout(false);
            this.grpSQL.PerformLayout();
            this.grpData.ResumeLayout(false);
            this.grpData.PerformLayout();
            this.TabHome.ResumeLayout(false);
            this.TabHome.PerformLayout();
            this.group2.ResumeLayout(false);
            this.group2.PerformLayout();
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
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExportHTML;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExportLaTex;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup grpSQL;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnExecute;
        internal Microsoft.Office.Tools.Ribbon.RibbonEditBox ebxSQLCommand;
        internal Microsoft.Office.Tools.Ribbon.RibbonEditBox ebxConnString;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnConvert;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnSummary;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKeyboard;
    }

    partial class ThisRibbonCollection
    {
        internal MainRibbon MainRibbon
        {
            get { return this.GetRibbon<MainRibbon>(); }
        }
    }
}
