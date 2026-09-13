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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tblNumbers = new System.Windows.Forms.TableLayoutPanel();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblVal = new System.Windows.Forms.Label();
            this.ststStrip = new System.Windows.Forms.StatusStrip();
            this.tsslblNotify = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl1.SuspendLayout();
            this.tabNumbers.SuspendLayout();
            this.tblNumbers.SuspendLayout();
            this.ststStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabNumbers);
            this.tabControl1.Controls.Add(this.tabPage2);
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
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(192, 67);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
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
            this.tsslblNotify.Size = new System.Drawing.Size(0, 21);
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
            this.tblNumbers.ResumeLayout(false);
            this.tblNumbers.PerformLayout();
            this.ststStrip.ResumeLayout(false);
            this.ststStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabNumbers;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel tblNumbers;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblVal;
        private System.Windows.Forms.StatusStrip ststStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslblNotify;
    }
}