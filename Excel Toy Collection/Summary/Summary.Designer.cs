namespace Excel_Toy_Collection.Summary
{
    partial class Summary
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabNumbers = new System.Windows.Forms.TabPage();
            this.tabStrings = new System.Windows.Forms.TabPage();
            this.tblNumbers = new System.Windows.Forms.TableLayoutPanel();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblVal = new System.Windows.Forms.Label();
            this.ststStrip = new System.Windows.Forms.StatusStrip();
            this.tsslblNotify = new System.Windows.Forms.ToolStripStatusLabel();
            this.tblStrings = new System.Windows.Forms.TableLayoutPanel();
            this.lblDesc2 = new System.Windows.Forms.Label();
            this.lblVal2 = new System.Windows.Forms.Label();
            this.tabDates = new System.Windows.Forms.TabPage();
            this.tblDates = new System.Windows.Forms.TableLayoutPanel();
            this.lblDesc3 = new System.Windows.Forms.Label();
            this.lblVal3 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabNumbers.SuspendLayout();
            this.tabStrings.SuspendLayout();
            this.tblNumbers.SuspendLayout();
            this.ststStrip.SuspendLayout();
            this.tblStrings.SuspendLayout();
            this.tabDates.SuspendLayout();
            this.tblDates.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabNumbers);
            this.tabControl1.Controls.Add(this.tabStrings);
            this.tabControl1.Controls.Add(this.tabDates);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(316, 428);
            this.tabControl1.TabIndex = 0;
            // 
            // tabNumbers
            // 
            this.tabNumbers.Controls.Add(this.tblNumbers);
            this.tabNumbers.Location = new System.Drawing.Point(4, 29);
            this.tabNumbers.Name = "tabNumbers";
            this.tabNumbers.Padding = new System.Windows.Forms.Padding(3);
            this.tabNumbers.Size = new System.Drawing.Size(308, 395);
            this.tabNumbers.TabIndex = 0;
            this.tabNumbers.Text = "Numbers";
            this.tabNumbers.UseVisualStyleBackColor = true;
            // 
            // tabStrings
            // 
            this.tabStrings.Controls.Add(this.tblStrings);
            this.tabStrings.Location = new System.Drawing.Point(4, 29);
            this.tabStrings.Name = "tabStrings";
            this.tabStrings.Padding = new System.Windows.Forms.Padding(3);
            this.tabStrings.Size = new System.Drawing.Size(308, 395);
            this.tabStrings.TabIndex = 1;
            this.tabStrings.Text = "Strings";
            this.tabStrings.UseVisualStyleBackColor = true;
            // 
            // tblNumbers
            // 
            this.tblNumbers.AutoSize = true;
            this.tblNumbers.ColumnCount = 2;
            this.tblNumbers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblNumbers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblNumbers.Controls.Add(this.lblDesc, 0, 0);
            this.tblNumbers.Controls.Add(this.lblVal, 1, 0);
            this.tblNumbers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblNumbers.Location = new System.Drawing.Point(3, 3);
            this.tblNumbers.Name = "tblNumbers";
            this.tblNumbers.RowCount = 1;
            this.tblNumbers.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblNumbers.Size = new System.Drawing.Size(302, 389);
            this.tblNumbers.TabIndex = 0;
            // 
            // lblDesc
            // 
            this.lblDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(3, 0);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(89, 389);
            this.lblDesc.TabIndex = 0;
            this.lblDesc.Text = "Description";
            this.lblDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVal
            // 
            this.lblVal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVal.AutoSize = true;
            this.lblVal.Location = new System.Drawing.Point(98, 0);
            this.lblVal.Name = "lblVal";
            this.lblVal.Size = new System.Drawing.Size(201, 389);
            this.lblVal.TabIndex = 1;
            this.lblVal.Text = "Value";
            this.lblVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ststStrip
            // 
            this.ststStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.ststStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslblNotify});
            this.ststStrip.Location = new System.Drawing.Point(0, 428);
            this.ststStrip.Name = "ststStrip";
            this.ststStrip.Size = new System.Drawing.Size(316, 22);
            this.ststStrip.TabIndex = 1;
            this.ststStrip.Text = "stsStrip";
            // 
            // tsslblNotify
            // 
            this.tsslblNotify.Name = "tsslblNotify";
            this.tsslblNotify.Size = new System.Drawing.Size(0, 15);
            // 
            // tblStrings
            // 
            this.tblStrings.AutoSize = true;
            this.tblStrings.ColumnCount = 2;
            this.tblStrings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblStrings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblStrings.Controls.Add(this.lblDesc2, 0, 0);
            this.tblStrings.Controls.Add(this.lblVal2, 1, 0);
            this.tblStrings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblStrings.Location = new System.Drawing.Point(3, 3);
            this.tblStrings.Name = "tblStrings";
            this.tblStrings.RowCount = 1;
            this.tblStrings.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblStrings.Size = new System.Drawing.Size(302, 389);
            this.tblStrings.TabIndex = 1;
            // 
            // lblDesc2
            // 
            this.lblDesc2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc2.AutoSize = true;
            this.lblDesc2.Location = new System.Drawing.Point(3, 0);
            this.lblDesc2.Name = "lblDesc2";
            this.lblDesc2.Size = new System.Drawing.Size(89, 389);
            this.lblDesc2.TabIndex = 0;
            this.lblDesc2.Text = "Description";
            this.lblDesc2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVal2
            // 
            this.lblVal2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVal2.AutoSize = true;
            this.lblVal2.Location = new System.Drawing.Point(98, 0);
            this.lblVal2.Name = "lblVal2";
            this.lblVal2.Size = new System.Drawing.Size(201, 389);
            this.lblVal2.TabIndex = 1;
            this.lblVal2.Text = "Value";
            this.lblVal2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabDates
            // 
            this.tabDates.Controls.Add(this.tblDates);
            this.tabDates.Location = new System.Drawing.Point(4, 29);
            this.tabDates.Name = "tabDates";
            this.tabDates.Padding = new System.Windows.Forms.Padding(3);
            this.tabDates.Size = new System.Drawing.Size(308, 395);
            this.tabDates.TabIndex = 2;
            this.tabDates.Text = "Dates";
            this.tabDates.UseVisualStyleBackColor = true;
            // 
            // tblDates
            // 
            this.tblDates.AutoSize = true;
            this.tblDates.ColumnCount = 2;
            this.tblDates.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblDates.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblDates.Controls.Add(this.lblDesc3, 0, 0);
            this.tblDates.Controls.Add(this.lblVal3, 1, 0);
            this.tblDates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblDates.Location = new System.Drawing.Point(3, 3);
            this.tblDates.Name = "tblDates";
            this.tblDates.RowCount = 1;
            this.tblDates.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDates.Size = new System.Drawing.Size(302, 389);
            this.tblDates.TabIndex = 1;
            // 
            // lblDesc3
            // 
            this.lblDesc3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc3.AutoSize = true;
            this.lblDesc3.Location = new System.Drawing.Point(3, 0);
            this.lblDesc3.Name = "lblDesc3";
            this.lblDesc3.Size = new System.Drawing.Size(89, 389);
            this.lblDesc3.TabIndex = 0;
            this.lblDesc3.Text = "Description";
            this.lblDesc3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVal3
            // 
            this.lblVal3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVal3.AutoSize = true;
            this.lblVal3.Location = new System.Drawing.Point(98, 0);
            this.lblVal3.Name = "lblVal3";
            this.lblVal3.Size = new System.Drawing.Size(201, 389);
            this.lblVal3.TabIndex = 1;
            this.lblVal3.Text = "Value";
            this.lblVal3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Summary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(316, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.ststStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "Summary";
            this.ShowIcon = false;
            this.Text = "Summary";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Summary_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabNumbers.ResumeLayout(false);
            this.tabNumbers.PerformLayout();
            this.tabStrings.ResumeLayout(false);
            this.tabStrings.PerformLayout();
            this.tblNumbers.ResumeLayout(false);
            this.tblNumbers.PerformLayout();
            this.ststStrip.ResumeLayout(false);
            this.ststStrip.PerformLayout();
            this.tblStrings.ResumeLayout(false);
            this.tblStrings.PerformLayout();
            this.tabDates.ResumeLayout(false);
            this.tabDates.PerformLayout();
            this.tblDates.ResumeLayout(false);
            this.tblDates.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabNumbers;
        private System.Windows.Forms.TabPage tabStrings;
        private System.Windows.Forms.TableLayoutPanel tblNumbers;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblVal;
        private System.Windows.Forms.StatusStrip ststStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslblNotify;
        private System.Windows.Forms.TableLayoutPanel tblStrings;
        private System.Windows.Forms.Label lblDesc2;
        private System.Windows.Forms.Label lblVal2;
        private System.Windows.Forms.TabPage tabDates;
        private System.Windows.Forms.TableLayoutPanel tblDates;
        private System.Windows.Forms.Label lblDesc3;
        private System.Windows.Forms.Label lblVal3;
    }
}