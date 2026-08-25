namespace Excel_Toy_Collection.SQL
{
    partial class SQLForm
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOK = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabSQL = new System.Windows.Forms.TabPage();
            this.tabConnString = new System.Windows.Forms.TabPage();
            this.txtSQL = new System.Windows.Forms.TextBox();
            this.txtConnString = new System.Windows.Forms.TextBox();
            this.lnkHint = new System.Windows.Forms.LinkLabel();
            this.flowLayoutPanel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabSQL.SuspendLayout();
            this.tabConnString.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel1.Controls.Add(this.btnOK);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 360);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(608, 50);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.AutoSize = true;
            this.btnOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOK.Location = new System.Drawing.Point(542, 5);
            this.btnOK.Margin = new System.Windows.Forms.Padding(5);
            this.btnOK.Name = "btnOK";
            this.btnOK.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnOK.Size = new System.Drawing.Size(61, 40);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabSQL);
            this.tabControl1.Controls.Add(this.tabConnString);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(608, 360);
            this.tabControl1.TabIndex = 1;
            // 
            // tabSQL
            // 
            this.tabSQL.Controls.Add(this.txtSQL);
            this.tabSQL.Location = new System.Drawing.Point(4, 29);
            this.tabSQL.Name = "tabSQL";
            this.tabSQL.Padding = new System.Windows.Forms.Padding(3);
            this.tabSQL.Size = new System.Drawing.Size(600, 327);
            this.tabSQL.TabIndex = 0;
            this.tabSQL.Text = "SQL Query";
            this.tabSQL.UseVisualStyleBackColor = true;
            // 
            // tabConnString
            // 
            this.tabConnString.Controls.Add(this.lnkHint);
            this.tabConnString.Controls.Add(this.txtConnString);
            this.tabConnString.Location = new System.Drawing.Point(4, 29);
            this.tabConnString.Name = "tabConnString";
            this.tabConnString.Padding = new System.Windows.Forms.Padding(3);
            this.tabConnString.Size = new System.Drawing.Size(600, 327);
            this.tabConnString.TabIndex = 1;
            this.tabConnString.Text = "Connection String";
            this.tabConnString.UseVisualStyleBackColor = true;
            // 
            // txtSQL
            // 
            this.txtSQL.Location = new System.Drawing.Point(7, 7);
            this.txtSQL.Multiline = true;
            this.txtSQL.Name = "txtSQL";
            this.txtSQL.Size = new System.Drawing.Size(585, 314);
            this.txtSQL.TabIndex = 0;
            // 
            // txtConnString
            // 
            this.txtConnString.Location = new System.Drawing.Point(9, 7);
            this.txtConnString.Multiline = true;
            this.txtConnString.Name = "txtConnString";
            this.txtConnString.Size = new System.Drawing.Size(583, 294);
            this.txtConnString.TabIndex = 0;
            // 
            // lnkHint
            // 
            this.lnkHint.AutoSize = true;
            this.lnkHint.LinkArea = new System.Windows.Forms.LinkArea(28, 4);
            this.lnkHint.Location = new System.Drawing.Point(8, 304);
            this.lnkHint.Name = "lnkHint";
            this.lnkHint.Size = new System.Drawing.Size(254, 24);
            this.lnkHint.TabIndex = 2;
            this.lnkHint.TabStop = true;
            this.lnkHint.Text = "You can see example strings here";
            this.lnkHint.UseCompatibleTextRendering = true;
            this.lnkHint.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHint_LinkClicked);
            // 
            // SQLForm
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 410);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "SQLForm";
            this.ShowIcon = false;
            this.Text = "SQLForm";
            this.Load += new System.EventHandler(this.SQLForm_Load);
            this.Shown += new System.EventHandler(this.SQLForm_Shown);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabSQL.ResumeLayout(false);
            this.tabSQL.PerformLayout();
            this.tabConnString.ResumeLayout(false);
            this.tabConnString.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabSQL;
        private System.Windows.Forms.TabPage tabConnString;
        private System.Windows.Forms.TextBox txtSQL;
        private System.Windows.Forms.TextBox txtConnString;
        private System.Windows.Forms.LinkLabel lnkHint;
    }
}