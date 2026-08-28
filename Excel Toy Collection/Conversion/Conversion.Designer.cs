namespace Excel_Toy_Collection.Conversion
{
    partial class Conversion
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabConvert = new System.Windows.Forms.TabPage();
            this.txtOutputAddress = new System.Windows.Forms.TextBox();
            this.txtOutputValue = new System.Windows.Forms.TextBox();
            this.txtInputAddress = new System.Windows.Forms.TextBox();
            this.txtInputValue = new System.Windows.Forms.TextBox();
            this.cmbUnit2 = new System.Windows.Forms.ComboBox();
            this.cmbUnit1 = new System.Windows.Forms.ComboBox();
            this.cmbPrefix2 = new System.Windows.Forms.ComboBox();
            this.cmbPrefix1 = new System.Windows.Forms.ComboBox();
            this.tabUnits = new System.Windows.Forms.TabPage();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtSymbol = new System.Windows.Forms.TextBox();
            this.btnAddUnit = new System.Windows.Forms.Button();
            this.txtCoeficient = new System.Windows.Forms.TextBox();
            this.lblCoeficient = new System.Windows.Forms.Label();
            this.lblLuminousIntensity = new System.Windows.Forms.Label();
            this.lblAmountOfSubstance = new System.Windows.Forms.Label();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblMass = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.nudLuminousIntensity = new System.Windows.Forms.NumericUpDown();
            this.nudAmountOfSubstance = new System.Windows.Forms.NumericUpDown();
            this.nudTemperature = new System.Windows.Forms.NumericUpDown();
            this.nudCurrent = new System.Windows.Forms.NumericUpDown();
            this.nudTime = new System.Windows.Forms.NumericUpDown();
            this.lstUnits = new System.Windows.Forms.ListBox();
            this.nudLength = new System.Windows.Forms.NumericUpDown();
            this.nudMass = new System.Windows.Forms.NumericUpDown();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnGetValue = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabConvert.SuspendLayout();
            this.tabUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLuminousIntensity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmountOfSubstance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMass)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabConvert);
            this.tabControl.Controls.Add(this.tabUnits);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(602, 191);
            this.tabControl.TabIndex = 0;
            // 
            // tabConvert
            // 
            this.tabConvert.Controls.Add(this.txtOutputAddress);
            this.tabConvert.Controls.Add(this.txtOutputValue);
            this.tabConvert.Controls.Add(this.txtInputAddress);
            this.tabConvert.Controls.Add(this.txtInputValue);
            this.tabConvert.Controls.Add(this.cmbUnit2);
            this.tabConvert.Controls.Add(this.cmbUnit1);
            this.tabConvert.Controls.Add(this.cmbPrefix2);
            this.tabConvert.Controls.Add(this.cmbPrefix1);
            this.tabConvert.Location = new System.Drawing.Point(4, 29);
            this.tabConvert.Name = "tabConvert";
            this.tabConvert.Padding = new System.Windows.Forms.Padding(3);
            this.tabConvert.Size = new System.Drawing.Size(594, 158);
            this.tabConvert.TabIndex = 0;
            this.tabConvert.Text = "Convert";
            this.tabConvert.UseVisualStyleBackColor = true;
            // 
            // txtOutputAddress
            // 
            this.txtOutputAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutputAddress.Location = new System.Drawing.Point(386, 93);
            this.txtOutputAddress.Name = "txtOutputAddress";
            this.txtOutputAddress.ReadOnly = true;
            this.txtOutputAddress.Size = new System.Drawing.Size(202, 26);
            this.txtOutputAddress.TabIndex = 7;
            // 
            // txtOutputValue
            // 
            this.txtOutputValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutputValue.Location = new System.Drawing.Point(386, 52);
            this.txtOutputValue.Name = "txtOutputValue";
            this.txtOutputValue.ReadOnly = true;
            this.txtOutputValue.Size = new System.Drawing.Size(202, 26);
            this.txtOutputValue.TabIndex = 6;
            // 
            // txtInputAddress
            // 
            this.txtInputAddress.Location = new System.Drawing.Point(8, 93);
            this.txtInputAddress.Name = "txtInputAddress";
            this.txtInputAddress.ReadOnly = true;
            this.txtInputAddress.Size = new System.Drawing.Size(202, 26);
            this.txtInputAddress.TabIndex = 5;
            // 
            // txtInputValue
            // 
            this.txtInputValue.Location = new System.Drawing.Point(8, 52);
            this.txtInputValue.Name = "txtInputValue";
            this.txtInputValue.ReadOnly = true;
            this.txtInputValue.Size = new System.Drawing.Size(202, 26);
            this.txtInputValue.TabIndex = 4;
            // 
            // cmbUnit2
            // 
            this.cmbUnit2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbUnit2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cmbUnit2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUnit2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit2.FormattingEnabled = true;
            this.cmbUnit2.Location = new System.Drawing.Point(467, 6);
            this.cmbUnit2.Name = "cmbUnit2";
            this.cmbUnit2.Size = new System.Drawing.Size(121, 28);
            this.cmbUnit2.TabIndex = 3;
            // 
            // cmbUnit1
            // 
            this.cmbUnit1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cmbUnit1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUnit1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit1.FormattingEnabled = true;
            this.cmbUnit1.Location = new System.Drawing.Point(89, 6);
            this.cmbUnit1.Name = "cmbUnit1";
            this.cmbUnit1.Size = new System.Drawing.Size(121, 28);
            this.cmbUnit1.TabIndex = 2;
            // 
            // cmbPrefix2
            // 
            this.cmbPrefix2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPrefix2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cmbPrefix2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPrefix2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefix2.FormattingEnabled = true;
            this.cmbPrefix2.Location = new System.Drawing.Point(386, 6);
            this.cmbPrefix2.Name = "cmbPrefix2";
            this.cmbPrefix2.Size = new System.Drawing.Size(75, 28);
            this.cmbPrefix2.TabIndex = 1;
            // 
            // cmbPrefix1
            // 
            this.cmbPrefix1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cmbPrefix1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPrefix1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefix1.FormattingEnabled = true;
            this.cmbPrefix1.Location = new System.Drawing.Point(8, 6);
            this.cmbPrefix1.Name = "cmbPrefix1";
            this.cmbPrefix1.Size = new System.Drawing.Size(75, 28);
            this.cmbPrefix1.TabIndex = 0;
            // 
            // tabUnits
            // 
            this.tabUnits.Controls.Add(this.txtDescription);
            this.tabUnits.Controls.Add(this.txtSymbol);
            this.tabUnits.Controls.Add(this.btnAddUnit);
            this.tabUnits.Controls.Add(this.txtCoeficient);
            this.tabUnits.Controls.Add(this.lblCoeficient);
            this.tabUnits.Controls.Add(this.lblLuminousIntensity);
            this.tabUnits.Controls.Add(this.lblAmountOfSubstance);
            this.tabUnits.Controls.Add(this.lblTemperature);
            this.tabUnits.Controls.Add(this.lblCurrent);
            this.tabUnits.Controls.Add(this.lblMass);
            this.tabUnits.Controls.Add(this.lblLength);
            this.tabUnits.Controls.Add(this.lblTime);
            this.tabUnits.Controls.Add(this.nudLuminousIntensity);
            this.tabUnits.Controls.Add(this.nudAmountOfSubstance);
            this.tabUnits.Controls.Add(this.nudTemperature);
            this.tabUnits.Controls.Add(this.nudCurrent);
            this.tabUnits.Controls.Add(this.nudTime);
            this.tabUnits.Controls.Add(this.lstUnits);
            this.tabUnits.Controls.Add(this.nudLength);
            this.tabUnits.Controls.Add(this.nudMass);
            this.tabUnits.Location = new System.Drawing.Point(4, 29);
            this.tabUnits.Name = "tabUnits";
            this.tabUnits.Padding = new System.Windows.Forms.Padding(3);
            this.tabUnits.Size = new System.Drawing.Size(594, 158);
            this.tabUnits.TabIndex = 1;
            this.tabUnits.Text = "Units";
            this.tabUnits.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(325, 90);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(172, 26);
            this.txtDescription.TabIndex = 19;
            // 
            // txtSymbol
            // 
            this.txtSymbol.Location = new System.Drawing.Point(147, 90);
            this.txtSymbol.Name = "txtSymbol";
            this.txtSymbol.Size = new System.Drawing.Size(172, 26);
            this.txtSymbol.TabIndex = 18;
            // 
            // btnAddUnit
            // 
            this.btnAddUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddUnit.AutoSize = true;
            this.btnAddUnit.Location = new System.Drawing.Point(513, 90);
            this.btnAddUnit.Name = "btnAddUnit";
            this.btnAddUnit.Size = new System.Drawing.Size(75, 30);
            this.btnAddUnit.TabIndex = 17;
            this.btnAddUnit.Text = "Add";
            this.btnAddUnit.UseVisualStyleBackColor = true;
            this.btnAddUnit.Click += new System.EventHandler(this.btnAddUnit_Click);
            // 
            // txtCoeficient
            // 
            this.txtCoeficient.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txtCoeficient.Location = new System.Drawing.Point(229, 58);
            this.txtCoeficient.Name = "txtCoeficient";
            this.txtCoeficient.Size = new System.Drawing.Size(346, 26);
            this.txtCoeficient.TabIndex = 16;
            // 
            // lblCoeficient
            // 
            this.lblCoeficient.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblCoeficient.AutoSize = true;
            this.lblCoeficient.Location = new System.Drawing.Point(143, 61);
            this.lblCoeficient.Name = "lblCoeficient";
            this.lblCoeficient.Size = new System.Drawing.Size(80, 20);
            this.lblCoeficient.TabIndex = 15;
            this.lblCoeficient.Text = "Coeficient";
            // 
            // lblLuminousIntensity
            // 
            this.lblLuminousIntensity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblLuminousIntensity.AutoSize = true;
            this.lblLuminousIntensity.Location = new System.Drawing.Point(521, 35);
            this.lblLuminousIntensity.Name = "lblLuminousIntensity";
            this.lblLuminousIntensity.Size = new System.Drawing.Size(26, 20);
            this.lblLuminousIntensity.TabIndex = 14;
            this.lblLuminousIntensity.Text = "cd";
            // 
            // lblAmountOfSubstance
            // 
            this.lblAmountOfSubstance.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAmountOfSubstance.AutoSize = true;
            this.lblAmountOfSubstance.Location = new System.Drawing.Point(457, 35);
            this.lblAmountOfSubstance.Name = "lblAmountOfSubstance";
            this.lblAmountOfSubstance.Size = new System.Drawing.Size(34, 20);
            this.lblAmountOfSubstance.TabIndex = 13;
            this.lblAmountOfSubstance.Text = "mol";
            // 
            // lblTemperature
            // 
            this.lblTemperature.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTemperature.AutoSize = true;
            this.lblTemperature.Location = new System.Drawing.Point(393, 35);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(19, 20);
            this.lblTemperature.TabIndex = 12;
            this.lblTemperature.Text = "K";
            // 
            // lblCurrent
            // 
            this.lblCurrent.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(329, 35);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(20, 20);
            this.lblCurrent.TabIndex = 11;
            this.lblCurrent.Text = "A";
            // 
            // lblMass
            // 
            this.lblMass.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblMass.AutoSize = true;
            this.lblMass.Location = new System.Drawing.Point(265, 35);
            this.lblMass.Name = "lblMass";
            this.lblMass.Size = new System.Drawing.Size(26, 20);
            this.lblMass.TabIndex = 10;
            this.lblMass.Text = "kg";
            // 
            // lblLength
            // 
            this.lblLength.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblLength.AutoSize = true;
            this.lblLength.Location = new System.Drawing.Point(204, 35);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(22, 20);
            this.lblLength.TabIndex = 9;
            this.lblLength.Text = "m";
            // 
            // lblTime
            // 
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(143, 35);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(17, 20);
            this.lblTime.TabIndex = 8;
            this.lblTime.Text = "s";
            // 
            // nudLuminousIntensity
            // 
            this.nudLuminousIntensity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudLuminousIntensity.Location = new System.Drawing.Point(533, 6);
            this.nudLuminousIntensity.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudLuminousIntensity.Name = "nudLuminousIntensity";
            this.nudLuminousIntensity.Size = new System.Drawing.Size(42, 26);
            this.nudLuminousIntensity.TabIndex = 7;
            // 
            // nudAmountOfSubstance
            // 
            this.nudAmountOfSubstance.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudAmountOfSubstance.Location = new System.Drawing.Point(469, 6);
            this.nudAmountOfSubstance.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudAmountOfSubstance.Name = "nudAmountOfSubstance";
            this.nudAmountOfSubstance.Size = new System.Drawing.Size(42, 26);
            this.nudAmountOfSubstance.TabIndex = 6;
            // 
            // nudTemperature
            // 
            this.nudTemperature.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudTemperature.Location = new System.Drawing.Point(405, 6);
            this.nudTemperature.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudTemperature.Name = "nudTemperature";
            this.nudTemperature.Size = new System.Drawing.Size(42, 26);
            this.nudTemperature.TabIndex = 5;
            // 
            // nudCurrent
            // 
            this.nudCurrent.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudCurrent.Location = new System.Drawing.Point(341, 6);
            this.nudCurrent.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudCurrent.Name = "nudCurrent";
            this.nudCurrent.Size = new System.Drawing.Size(42, 26);
            this.nudCurrent.TabIndex = 4;
            // 
            // nudTime
            // 
            this.nudTime.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudTime.Location = new System.Drawing.Point(155, 6);
            this.nudTime.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudTime.Name = "nudTime";
            this.nudTime.Size = new System.Drawing.Size(39, 26);
            this.nudTime.TabIndex = 3;
            // 
            // lstUnits
            // 
            this.lstUnits.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstUnits.FormattingEnabled = true;
            this.lstUnits.ItemHeight = 20;
            this.lstUnits.Location = new System.Drawing.Point(3, 6);
            this.lstUnits.Name = "lstUnits";
            this.lstUnits.Size = new System.Drawing.Size(120, 104);
            this.lstUnits.TabIndex = 2;
            this.lstUnits.SelectedIndexChanged += new System.EventHandler(this.lstUnits_SelectedIndexChanged);
            // 
            // nudLength
            // 
            this.nudLength.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudLength.Location = new System.Drawing.Point(216, 6);
            this.nudLength.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudLength.Name = "nudLength";
            this.nudLength.Size = new System.Drawing.Size(39, 26);
            this.nudLength.TabIndex = 1;
            // 
            // nudMass
            // 
            this.nudMass.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nudMass.Location = new System.Drawing.Point(277, 6);
            this.nudMass.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nudMass.Name = "nudMass";
            this.nudMass.Size = new System.Drawing.Size(42, 26);
            this.nudMass.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.Controls.Add(this.btnOK);
            this.flowLayoutPanel1.Controls.Add(this.btnGetValue);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 155);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(602, 36);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // btnOK
            // 
            this.btnOK.AutoSize = true;
            this.btnOK.Location = new System.Drawing.Point(524, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 30);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Convert";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnGetValue
            // 
            this.btnGetValue.AutoSize = true;
            this.btnGetValue.Location = new System.Drawing.Point(423, 3);
            this.btnGetValue.Name = "btnGetValue";
            this.btnGetValue.Size = new System.Drawing.Size(95, 30);
            this.btnGetValue.TabIndex = 2;
            this.btnGetValue.Text = "Input Data";
            this.btnGetValue.UseVisualStyleBackColor = true;
            this.btnGetValue.Click += new System.EventHandler(this.btnGetValue_Click);
            // 
            // Conversion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 191);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Conversion";
            this.ShowIcon = false;
            this.Text = "Conversion";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Conversion_Load);
            this.tabControl.ResumeLayout(false);
            this.tabConvert.ResumeLayout(false);
            this.tabConvert.PerformLayout();
            this.tabUnits.ResumeLayout(false);
            this.tabUnits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLuminousIntensity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmountOfSubstance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCurrent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMass)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabConvert;
        private System.Windows.Forms.TabPage tabUnits;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.ComboBox cmbPrefix1;
        private System.Windows.Forms.ComboBox cmbUnit2;
        private System.Windows.Forms.ComboBox cmbUnit1;
        private System.Windows.Forms.ComboBox cmbPrefix2;
        private System.Windows.Forms.TextBox txtInputAddress;
        private System.Windows.Forms.TextBox txtInputValue;
        private System.Windows.Forms.TextBox txtOutputAddress;
        private System.Windows.Forms.TextBox txtOutputValue;
        private System.Windows.Forms.Button btnGetValue;
        private System.Windows.Forms.NumericUpDown nudMass;
        private System.Windows.Forms.NumericUpDown nudLength;
        private System.Windows.Forms.ListBox lstUnits;
        private System.Windows.Forms.NumericUpDown nudTime;
        private System.Windows.Forms.NumericUpDown nudTemperature;
        private System.Windows.Forms.NumericUpDown nudCurrent;
        private System.Windows.Forms.NumericUpDown nudLuminousIntensity;
        private System.Windows.Forms.NumericUpDown nudAmountOfSubstance;
        private System.Windows.Forms.Label lblLuminousIntensity;
        private System.Windows.Forms.Label lblAmountOfSubstance;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblMass;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblCoeficient;
        private System.Windows.Forms.TextBox txtCoeficient;
        private System.Windows.Forms.Button btnAddUnit;
        private System.Windows.Forms.TextBox txtSymbol;
        private System.Windows.Forms.TextBox txtDescription;
    }
}