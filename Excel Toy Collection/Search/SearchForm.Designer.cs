namespace Excel_Toy_Collection.Search
{
    partial class SearchForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.stsStrip = new System.Windows.Forms.StatusStrip();
            this.stslblfound = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReplace = new System.Windows.Forms.Button();
            this.lstFound = new System.Windows.Forms.ListView();
            this.workbook = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.worksheet = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cell = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.value = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.formula = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabFind = new System.Windows.Forms.TabPage();
            this.lblreplacepattern = new System.Windows.Forms.Label();
            this.txtReplace = new System.Windows.Forms.TextBox();
            this.boxRegex = new System.Windows.Forms.GroupBox();
            this.chkGlobal = new System.Windows.Forms.CheckBox();
            this.chkIgnoreCase = new System.Windows.Forms.CheckBox();
            this.chkMulitline = new System.Windows.Forms.CheckBox();
            this.lblpattern = new System.Windows.Forms.Label();
            this.txtRegex = new System.Windows.Forms.TextBox();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.stsStrip.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.tabFind.SuspendLayout();
            this.boxRegex.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // stsStrip
            // 
            this.stsStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.stsStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblfound});
            this.stsStrip.Location = new System.Drawing.Point(0, 252);
            this.stsStrip.Name = "stsStrip";
            this.stsStrip.Size = new System.Drawing.Size(714, 22);
            this.stsStrip.TabIndex = 5;
            this.stsStrip.Text = "statusStrip1";
            // 
            // stslblfound
            // 
            this.stslblfound.Name = "stslblfound";
            this.stslblfound.Size = new System.Drawing.Size(0, 15);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.AutoSize = true;
            this.btnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(630, 5);
            this.btnClose.Margin = new System.Windows.Forms.Padding(5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnClose.Size = new System.Drawing.Size(79, 40);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnFind
            // 
            this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFind.AutoSize = true;
            this.btnFind.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFind.Location = new System.Drawing.Point(511, 5);
            this.btnFind.Margin = new System.Windows.Forms.Padding(5);
            this.btnFind.Name = "btnFind";
            this.btnFind.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnFind.Size = new System.Drawing.Size(109, 40);
            this.btnFind.TabIndex = 0;
            this.btnFind.Text = "Search all";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel1.Controls.Add(this.btnClose);
            this.flowLayoutPanel1.Controls.Add(this.btnFind);
            this.flowLayoutPanel1.Controls.Add(this.btnReplace);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 221);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(714, 50);
            this.flowLayoutPanel1.TabIndex = 6;
            // 
            // btnReplace
            // 
            this.btnReplace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReplace.AutoSize = true;
            this.btnReplace.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReplace.Location = new System.Drawing.Point(339, 5);
            this.btnReplace.Margin = new System.Windows.Forms.Padding(5);
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnReplace.Size = new System.Drawing.Size(162, 40);
            this.btnReplace.TabIndex = 4;
            this.btnReplace.Text = "Replace selected";
            this.btnReplace.UseVisualStyleBackColor = true;
            this.btnReplace.Click += new System.EventHandler(this.btnReplace_Click);
            // 
            // lstFound
            // 
            this.lstFound.Activation = System.Windows.Forms.ItemActivation.TwoClick;
            this.lstFound.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.workbook,
            this.worksheet,
            this.name,
            this.cell,
            this.value,
            this.formula});
            this.lstFound.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstFound.FullRowSelect = true;
            this.lstFound.HideSelection = false;
            this.lstFound.Location = new System.Drawing.Point(0, 271);
            this.lstFound.Name = "lstFound";
            this.lstFound.Size = new System.Drawing.Size(714, 0);
            this.lstFound.TabIndex = 7;
            this.lstFound.UseCompatibleStateImageBehavior = false;
            this.lstFound.View = System.Windows.Forms.View.Details;
            this.lstFound.SelectedIndexChanged += new System.EventHandler(this.updateSelect);
            // 
            // workbook
            // 
            this.workbook.Text = "WorkBook";
            // 
            // worksheet
            // 
            this.worksheet.Text = "WorkSheet";
            // 
            // name
            // 
            this.name.Text = "Name";
            // 
            // cell
            // 
            this.cell.Text = "Cell";
            // 
            // value
            // 
            this.value.Text = "Value";
            // 
            // formula
            // 
            this.formula.Text = "Formula";
            // 
            // tabFind
            // 
            this.tabFind.Controls.Add(this.lblreplacepattern);
            this.tabFind.Controls.Add(this.txtReplace);
            this.tabFind.Controls.Add(this.boxRegex);
            this.tabFind.Controls.Add(this.lblpattern);
            this.tabFind.Controls.Add(this.txtRegex);
            this.tabFind.Location = new System.Drawing.Point(4, 29);
            this.tabFind.Name = "tabFind";
            this.tabFind.Padding = new System.Windows.Forms.Padding(3);
            this.tabFind.Size = new System.Drawing.Size(706, 188);
            this.tabFind.TabIndex = 0;
            this.tabFind.Text = "Find & Replace";
            this.tabFind.UseVisualStyleBackColor = true;
            // 
            // lblreplacepattern
            // 
            this.lblreplacepattern.AutoSize = true;
            this.lblreplacepattern.Location = new System.Drawing.Point(7, 39);
            this.lblreplacepattern.Name = "lblreplacepattern";
            this.lblreplacepattern.Size = new System.Drawing.Size(127, 20);
            this.lblreplacepattern.TabIndex = 8;
            this.lblreplacepattern.Text = "Replace pattern:";
            // 
            // txtReplace
            // 
            this.txtReplace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReplace.Location = new System.Drawing.Point(140, 36);
            this.txtReplace.Name = "txtReplace";
            this.txtReplace.Size = new System.Drawing.Size(560, 26);
            this.txtReplace.TabIndex = 1;
            // 
            // boxRegex
            // 
            this.boxRegex.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.boxRegex.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.boxRegex.Controls.Add(this.chkGlobal);
            this.boxRegex.Controls.Add(this.chkIgnoreCase);
            this.boxRegex.Controls.Add(this.chkMulitline);
            this.boxRegex.Location = new System.Drawing.Point(11, 68);
            this.boxRegex.Name = "boxRegex";
            this.boxRegex.Size = new System.Drawing.Size(200, 114);
            this.boxRegex.TabIndex = 2;
            this.boxRegex.TabStop = false;
            this.boxRegex.Text = "Regex Options";
            // 
            // chkGlobal
            // 
            this.chkGlobal.AutoSize = true;
            this.chkGlobal.Location = new System.Drawing.Point(6, 25);
            this.chkGlobal.Name = "chkGlobal";
            this.chkGlobal.Size = new System.Drawing.Size(81, 24);
            this.chkGlobal.TabIndex = 0;
            this.chkGlobal.Text = "Global";
            this.chkGlobal.UseVisualStyleBackColor = true;
            // 
            // chkIgnoreCase
            // 
            this.chkIgnoreCase.AutoSize = true;
            this.chkIgnoreCase.Location = new System.Drawing.Point(6, 85);
            this.chkIgnoreCase.Name = "chkIgnoreCase";
            this.chkIgnoreCase.Size = new System.Drawing.Size(118, 24);
            this.chkIgnoreCase.TabIndex = 2;
            this.chkIgnoreCase.Text = "IgnoreCase";
            this.chkIgnoreCase.UseVisualStyleBackColor = true;
            // 
            // chkMulitline
            // 
            this.chkMulitline.AutoSize = true;
            this.chkMulitline.Location = new System.Drawing.Point(6, 55);
            this.chkMulitline.Name = "chkMulitline";
            this.chkMulitline.Size = new System.Drawing.Size(92, 24);
            this.chkMulitline.TabIndex = 1;
            this.chkMulitline.Text = "Multiline";
            this.chkMulitline.UseVisualStyleBackColor = true;
            // 
            // lblpattern
            // 
            this.lblpattern.AutoSize = true;
            this.lblpattern.Location = new System.Drawing.Point(7, 7);
            this.lblpattern.Name = "lblpattern";
            this.lblpattern.Size = new System.Drawing.Size(114, 20);
            this.lblpattern.TabIndex = 2;
            this.lblpattern.Text = "Regex pattern:";
            // 
            // txtRegex
            // 
            this.txtRegex.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRegex.Location = new System.Drawing.Point(127, 4);
            this.txtRegex.Name = "txtRegex";
            this.txtRegex.Size = new System.Drawing.Size(573, 26);
            this.txtRegex.TabIndex = 0;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabFind);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(714, 221);
            this.tabControl.TabIndex = 2;
            // 
            // SearchForm
            // 
            this.AcceptButton = this.btnFind;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(714, 274);
            this.Controls.Add(this.lstFound);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.stsStrip);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(736, 330);
            this.Name = "SearchForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Regex Search";
            this.TopMost = true;
            this.stsStrip.ResumeLayout(false);
            this.stsStrip.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.tabFind.ResumeLayout(false);
            this.tabFind.PerformLayout();
            this.boxRegex.ResumeLayout(false);
            this.boxRegex.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip stsStrip;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.ListView lstFound;
        private System.Windows.Forms.ColumnHeader workbook;
        private System.Windows.Forms.ColumnHeader worksheet;
        private System.Windows.Forms.ColumnHeader name;
        private System.Windows.Forms.ColumnHeader cell;
        private System.Windows.Forms.ColumnHeader value;
        private System.Windows.Forms.ColumnHeader formula;
        private System.Windows.Forms.ToolStripStatusLabel stslblfound;
        private System.Windows.Forms.TabPage tabFind;
        private System.Windows.Forms.GroupBox boxRegex;
        private System.Windows.Forms.CheckBox chkGlobal;
        private System.Windows.Forms.CheckBox chkIgnoreCase;
        private System.Windows.Forms.CheckBox chkMulitline;
        private System.Windows.Forms.Label lblpattern;
        private System.Windows.Forms.TextBox txtRegex;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.Label lblreplacepattern;
        private System.Windows.Forms.TextBox txtReplace;
        private System.Windows.Forms.Button btnReplace;
    }
}