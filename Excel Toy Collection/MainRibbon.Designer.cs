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
            this.group1 = this.Factory.CreateRibbonGroup();
            this.TabHome = this.Factory.CreateRibbonTab();
            this.group2 = this.Factory.CreateRibbonGroup();
            this.btnTransform = this.Factory.CreateRibbonButton();
            this.btnRgxSearch = this.Factory.CreateRibbonButton();
            this.button2 = this.Factory.CreateRibbonButton();
            this.btnExport = this.Factory.CreateRibbonSplitButton();
            this.ETCTab.SuspendLayout();
            this.group1.SuspendLayout();
            this.TabHome.SuspendLayout();
            this.group2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ETCTab
            // 
            this.ETCTab.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.ETCTab.Groups.Add(this.group1);
            this.ETCTab.Label = "ETC";
            this.ETCTab.Name = "ETCTab";
            // 
            // group1
            // 
            this.group1.Items.Add(this.btnTransform);
            this.group1.Items.Add(this.btnRgxSearch);
            this.group1.Items.Add(this.btnExport);
            this.group1.Label = "group1";
            this.group1.Name = "group1";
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
            // button2
            // 
            this.button2.Label = "btn TEST";
            this.button2.Name = "button2";
            this.button2.ShowImage = true;
            // 
            // btnExport
            // 
            this.btnExport.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnExport.Label = "Export";
            this.btnExport.Name = "btnExport";
            this.btnExport.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnExport_Click);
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
            this.group1.ResumeLayout(false);
            this.group1.PerformLayout();
            this.TabHome.ResumeLayout(false);
            this.TabHome.PerformLayout();
            this.group2.ResumeLayout(false);
            this.group2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal Microsoft.Office.Tools.Ribbon.RibbonTab ETCTab;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup group1;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTransform;
        internal Microsoft.Office.Tools.Ribbon.RibbonTab TabHome;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup group2;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton button2;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnRgxSearch;
        internal Microsoft.Office.Tools.Ribbon.RibbonSplitButton btnExport;
    }

    partial class ThisRibbonCollection
    {
        internal MainRibbon MainRibbon
        {
            get { return this.GetRibbon<MainRibbon>(); }
        }
    }
}
