namespace UML_diagram_maker
{
    partial class FormClassEditor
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
            textBoxGeneralName = new TextBox();
            labelGeneral = new Label();
            labelName = new Label();
            labelVisibility = new Label();
            labelType = new Label();
            comboBoxGeneralType = new ComboBox();
            comboBoxGeneralVis = new ComboBox();
            labelAttributes = new Label();
            label1 = new Label();
            textBoxAttName = new TextBox();
            label2 = new Label();
            textBoxAttType = new TextBox();
            label3 = new Label();
            comboBoxAttAccess = new ComboBox();
            buttonAddAtt = new Button();
            dataGridViewAtt = new DataGridView();
            buttonAddMeth = new Button();
            comboBoxMethAccess = new ComboBox();
            label4 = new Label();
            textBoxMethType = new TextBox();
            label5 = new Label();
            textBoxMethName = new TextBox();
            label6 = new Label();
            label7 = new Label();
            buttonOk = new Button();
            buttonCancel = new Button();
            checkBoxMethStatic = new CheckBox();
            checkBoxAttReadonly = new CheckBox();
            checkBoxAttStatic = new CheckBox();
            checkBoxMethAb = new CheckBox();
            label8 = new Label();
            textBoxMethPara = new TextBox();
            buttonAttRem = new Button();
            buttonMethRem = new Button();
            dataGridViewMeth = new DataGridView();
            buttonAttUpdate = new Button();
            buttonMethUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAtt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMeth).BeginInit();
            SuspendLayout();
            // 
            // textBoxGeneralName
            // 
            textBoxGeneralName.Location = new Point(75, 77);
            textBoxGeneralName.Name = "textBoxGeneralName";
            textBoxGeneralName.Size = new Size(179, 23);
            textBoxGeneralName.TabIndex = 0;
            // 
            // labelGeneral
            // 
            labelGeneral.AutoSize = true;
            labelGeneral.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelGeneral.Location = new Point(12, 23);
            labelGeneral.Name = "labelGeneral";
            labelGeneral.Size = new Size(88, 30);
            labelGeneral.TabIndex = 1;
            labelGeneral.Text = "General";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            labelName.Location = new Point(48, 53);
            labelName.Name = "labelName";
            labelName.Size = new Size(52, 21);
            labelName.TabIndex = 2;
            labelName.Text = "Name";
            // 
            // labelVisibility
            // 
            labelVisibility.AutoSize = true;
            labelVisibility.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            labelVisibility.Location = new Point(552, 53);
            labelVisibility.Name = "labelVisibility";
            labelVisibility.Size = new Size(69, 21);
            labelVisibility.TabIndex = 3;
            labelVisibility.Text = "Visibility";
            // 
            // labelType
            // 
            labelType.AutoSize = true;
            labelType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            labelType.Location = new Point(302, 53);
            labelType.Name = "labelType";
            labelType.Size = new Size(42, 21);
            labelType.TabIndex = 4;
            labelType.Text = "Type";
            // 
            // comboBoxGeneralType
            // 
            comboBoxGeneralType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGeneralType.FormattingEnabled = true;
            comboBoxGeneralType.Items.AddRange(new object[] { "Class", "Abstract", "Interface", "Enum" });
            comboBoxGeneralType.Location = new Point(323, 77);
            comboBoxGeneralType.Name = "comboBoxGeneralType";
            comboBoxGeneralType.Size = new Size(179, 23);
            comboBoxGeneralType.TabIndex = 5;
            // 
            // comboBoxGeneralVis
            // 
            comboBoxGeneralVis.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGeneralVis.FormattingEnabled = true;
            comboBoxGeneralVis.Items.AddRange(new object[] { "Public (+)", "Internal (~)", "Private (-)", "Protected (#)" });
            comboBoxGeneralVis.Location = new Point(589, 77);
            comboBoxGeneralVis.Name = "comboBoxGeneralVis";
            comboBoxGeneralVis.Size = new Size(179, 23);
            comboBoxGeneralVis.TabIndex = 6;
            // 
            // labelAttributes
            // 
            labelAttributes.AutoSize = true;
            labelAttributes.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelAttributes.Location = new Point(12, 122);
            labelAttributes.Name = "labelAttributes";
            labelAttributes.Size = new Size(112, 30);
            labelAttributes.TabIndex = 7;
            labelAttributes.Text = "Attributes";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(48, 167);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 8;
            label1.Text = "Name";
            // 
            // textBoxAttName
            // 
            textBoxAttName.Location = new Point(64, 191);
            textBoxAttName.Name = "textBoxAttName";
            textBoxAttName.Size = new Size(179, 23);
            textBoxAttName.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(48, 229);
            label2.Name = "label2";
            label2.Size = new Size(42, 21);
            label2.TabIndex = 10;
            label2.Text = "Type";
            // 
            // textBoxAttType
            // 
            textBoxAttType.Location = new Point(64, 253);
            textBoxAttType.Name = "textBoxAttType";
            textBoxAttType.Size = new Size(179, 23);
            textBoxAttType.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.Location = new Point(48, 293);
            label3.Name = "label3";
            label3.Size = new Size(56, 21);
            label3.TabIndex = 14;
            label3.Text = "Access";
            // 
            // comboBoxAttAccess
            // 
            comboBoxAttAccess.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAttAccess.FormattingEnabled = true;
            comboBoxAttAccess.Items.AddRange(new object[] { "Public (+)", "Internal (~)", "Private (-)", "Protected (#)" });
            comboBoxAttAccess.Location = new Point(64, 317);
            comboBoxAttAccess.Name = "comboBoxAttAccess";
            comboBoxAttAccess.Size = new Size(179, 23);
            comboBoxAttAccess.TabIndex = 15;
            // 
            // buttonAddAtt
            // 
            buttonAddAtt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonAddAtt.ForeColor = Color.Orange;
            buttonAddAtt.Location = new Point(158, 122);
            buttonAddAtt.Name = "buttonAddAtt";
            buttonAddAtt.Size = new Size(55, 30);
            buttonAddAtt.TabIndex = 16;
            buttonAddAtt.Text = "Add";
            buttonAddAtt.UseVisualStyleBackColor = true;
            buttonAddAtt.Click += buttonAddAtt_Click;
            // 
            // dataGridViewAtt
            // 
            dataGridViewAtt.AllowUserToAddRows = false;
            dataGridViewAtt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAtt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAtt.Location = new Point(374, 123);
            dataGridViewAtt.MultiSelect = false;
            dataGridViewAtt.Name = "dataGridViewAtt";
            dataGridViewAtt.ReadOnly = true;
            dataGridViewAtt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAtt.Size = new Size(605, 284);
            dataGridViewAtt.TabIndex = 17;
            dataGridViewAtt.SelectionChanged += dataGridViewAtt_SelectionChanged;
            // 
            // buttonAddMeth
            // 
            buttonAddMeth.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonAddMeth.ForeColor = Color.Orange;
            buttonAddMeth.Location = new Point(158, 452);
            buttonAddMeth.Name = "buttonAddMeth";
            buttonAddMeth.Size = new Size(55, 31);
            buttonAddMeth.TabIndex = 27;
            buttonAddMeth.Text = "Add";
            buttonAddMeth.UseVisualStyleBackColor = true;
            buttonAddMeth.Click += buttonAddMeth_Click;
            // 
            // comboBoxMethAccess
            // 
            comboBoxMethAccess.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMethAccess.FormattingEnabled = true;
            comboBoxMethAccess.Items.AddRange(new object[] { "Public (+)", "Internal (~)", "Private (-)", "Protected (#)" });
            comboBoxMethAccess.Location = new Point(64, 648);
            comboBoxMethAccess.Name = "comboBoxMethAccess";
            comboBoxMethAccess.Size = new Size(179, 23);
            comboBoxMethAccess.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label4.Location = new Point(50, 624);
            label4.Name = "label4";
            label4.Size = new Size(56, 21);
            label4.TabIndex = 25;
            label4.Text = "Access";
            // 
            // textBoxMethType
            // 
            textBoxMethType.Location = new Point(64, 584);
            textBoxMethType.Name = "textBoxMethType";
            textBoxMethType.Size = new Size(179, 23);
            textBoxMethType.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label5.Location = new Point(50, 560);
            label5.Name = "label5";
            label5.Size = new Size(91, 21);
            label5.TabIndex = 21;
            label5.Text = "Return type";
            // 
            // textBoxMethName
            // 
            textBoxMethName.Location = new Point(64, 522);
            textBoxMethName.Name = "textBoxMethName";
            textBoxMethName.Size = new Size(179, 23);
            textBoxMethName.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label6.Location = new Point(50, 498);
            label6.Name = "label6";
            label6.Size = new Size(52, 21);
            label6.TabIndex = 19;
            label6.Text = "Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label7.Location = new Point(14, 453);
            label7.Name = "label7";
            label7.Size = new Size(100, 30);
            label7.TabIndex = 18;
            label7.Text = "Methods";
            // 
            // buttonOk
            // 
            buttonOk.BackColor = Color.White;
            buttonOk.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonOk.ForeColor = Color.FromArgb(0, 192, 0);
            buttonOk.Location = new Point(857, 771);
            buttonOk.Margin = new Padding(0);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(55, 30);
            buttonOk.TabIndex = 29;
            buttonOk.Text = "Ok";
            buttonOk.UseVisualStyleBackColor = false;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonCancel.ForeColor = Color.FromArgb(192, 0, 0);
            buttonCancel.Location = new Point(924, 771);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(55, 30);
            buttonCancel.TabIndex = 30;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // checkBoxMethStatic
            // 
            checkBoxMethStatic.AutoSize = true;
            checkBoxMethStatic.Location = new Point(64, 758);
            checkBoxMethStatic.Name = "checkBoxMethStatic";
            checkBoxMethStatic.Size = new Size(55, 19);
            checkBoxMethStatic.TabIndex = 31;
            checkBoxMethStatic.Text = "Static";
            checkBoxMethStatic.UseVisualStyleBackColor = true;
            // 
            // checkBoxAttReadonly
            // 
            checkBoxAttReadonly.AutoSize = true;
            checkBoxAttReadonly.Location = new Point(165, 360);
            checkBoxAttReadonly.Name = "checkBoxAttReadonly";
            checkBoxAttReadonly.Size = new Size(78, 19);
            checkBoxAttReadonly.TabIndex = 32;
            checkBoxAttReadonly.Text = "Read only";
            checkBoxAttReadonly.UseVisualStyleBackColor = true;
            // 
            // checkBoxAttStatic
            // 
            checkBoxAttStatic.AutoSize = true;
            checkBoxAttStatic.Location = new Point(64, 360);
            checkBoxAttStatic.Name = "checkBoxAttStatic";
            checkBoxAttStatic.Size = new Size(55, 19);
            checkBoxAttStatic.TabIndex = 33;
            checkBoxAttStatic.Text = "Static";
            checkBoxAttStatic.UseVisualStyleBackColor = true;
            // 
            // checkBoxMethAb
            // 
            checkBoxMethAb.AutoSize = true;
            checkBoxMethAb.Location = new Point(173, 758);
            checkBoxMethAb.Name = "checkBoxMethAb";
            checkBoxMethAb.Size = new Size(70, 19);
            checkBoxMethAb.TabIndex = 34;
            checkBoxMethAb.Text = "Abstract";
            checkBoxMethAb.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label8.Location = new Point(50, 685);
            label8.Name = "label8";
            label8.Size = new Size(88, 21);
            label8.TabIndex = 35;
            label8.Text = "Parameters";
            // 
            // textBoxMethPara
            // 
            textBoxMethPara.Location = new Point(64, 709);
            textBoxMethPara.Name = "textBoxMethPara";
            textBoxMethPara.Size = new Size(179, 23);
            textBoxMethPara.TabIndex = 36;
            // 
            // buttonAttRem
            // 
            buttonAttRem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonAttRem.ForeColor = Color.FromArgb(192, 0, 0);
            buttonAttRem.Location = new Point(219, 122);
            buttonAttRem.Name = "buttonAttRem";
            buttonAttRem.Size = new Size(65, 30);
            buttonAttRem.TabIndex = 37;
            buttonAttRem.Text = "Remove";
            buttonAttRem.UseVisualStyleBackColor = true;
            buttonAttRem.Click += buttonAttRem_Click;
            // 
            // buttonMethRem
            // 
            buttonMethRem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonMethRem.ForeColor = Color.FromArgb(192, 0, 0);
            buttonMethRem.Location = new Point(219, 452);
            buttonMethRem.Name = "buttonMethRem";
            buttonMethRem.Size = new Size(65, 31);
            buttonMethRem.TabIndex = 39;
            buttonMethRem.Text = "Remove";
            buttonMethRem.UseVisualStyleBackColor = true;
            buttonMethRem.Click += buttonMethRem_Click;
            // 
            // dataGridViewMeth
            // 
            dataGridViewMeth.AllowUserToAddRows = false;
            dataGridViewMeth.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMeth.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMeth.Location = new Point(372, 453);
            dataGridViewMeth.MultiSelect = false;
            dataGridViewMeth.Name = "dataGridViewMeth";
            dataGridViewMeth.ReadOnly = true;
            dataGridViewMeth.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMeth.Size = new Size(607, 284);
            dataGridViewMeth.TabIndex = 40;
            dataGridViewMeth.SelectionChanged += dataGridViewMeth_SelectionChanged;
            // 
            // buttonAttUpdate
            // 
            buttonAttUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonAttUpdate.ForeColor = Color.SteelBlue;
            buttonAttUpdate.Location = new Point(290, 122);
            buttonAttUpdate.Name = "buttonAttUpdate";
            buttonAttUpdate.Size = new Size(65, 30);
            buttonAttUpdate.TabIndex = 41;
            buttonAttUpdate.Text = "Update";
            buttonAttUpdate.UseVisualStyleBackColor = true;
            buttonAttUpdate.Click += buttonAttUpdate_Click;
            // 
            // buttonMethUpdate
            // 
            buttonMethUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonMethUpdate.ForeColor = Color.SteelBlue;
            buttonMethUpdate.Location = new Point(290, 453);
            buttonMethUpdate.Name = "buttonMethUpdate";
            buttonMethUpdate.Size = new Size(65, 30);
            buttonMethUpdate.TabIndex = 42;
            buttonMethUpdate.Text = "Update";
            buttonMethUpdate.UseVisualStyleBackColor = true;
            buttonMethUpdate.Click += buttonMethUpdate_Click;
            // 
            // FormClassEditor
            // 
            AcceptButton = buttonOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(1012, 813);
            Controls.Add(buttonMethUpdate);
            Controls.Add(buttonAttUpdate);
            Controls.Add(dataGridViewMeth);
            Controls.Add(buttonMethRem);
            Controls.Add(buttonAttRem);
            Controls.Add(textBoxMethPara);
            Controls.Add(label8);
            Controls.Add(checkBoxMethAb);
            Controls.Add(checkBoxAttStatic);
            Controls.Add(checkBoxAttReadonly);
            Controls.Add(checkBoxMethStatic);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(buttonAddMeth);
            Controls.Add(comboBoxMethAccess);
            Controls.Add(label4);
            Controls.Add(textBoxMethType);
            Controls.Add(label5);
            Controls.Add(textBoxMethName);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(dataGridViewAtt);
            Controls.Add(buttonAddAtt);
            Controls.Add(comboBoxAttAccess);
            Controls.Add(label3);
            Controls.Add(textBoxAttType);
            Controls.Add(label2);
            Controls.Add(textBoxAttName);
            Controls.Add(label1);
            Controls.Add(labelAttributes);
            Controls.Add(comboBoxGeneralVis);
            Controls.Add(comboBoxGeneralType);
            Controls.Add(labelType);
            Controls.Add(labelVisibility);
            Controls.Add(labelName);
            Controls.Add(labelGeneral);
            Controls.Add(textBoxGeneralName);
            Name = "FormClassEditor";
            Text = "Class Properties";
            ((System.ComponentModel.ISupportInitialize)dataGridViewAtt).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMeth).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxGeneralName;
        private Label labelGeneral;
        private Label labelName;
        private Label labelVisibility;
        private Label labelType;
        private ComboBox comboBoxGeneralType;
        private ComboBox comboBoxGeneralVis;
        private Label labelAttributes;
        private Label label1;
        private TextBox textBoxAttName;
        private Label label2;
        private TextBox textBoxAttType;
        private Label label3;
        private ComboBox comboBoxAttAccess;
        private Button buttonAddAtt;
        private DataGridView dataGridViewAtt;
        private Button buttonAddMeth;
        private ComboBox comboBoxMethAccess;
        private Label label4;
        private TextBox textBoxMethType;
        private Label label5;
        private TextBox textBoxMethName;
        private Label label6;
        private Label label7;
        private Button buttonOk;
        private Button buttonCancel;
        private CheckBox checkBoxMethStatic;
        private CheckBox checkBoxAttReadonly;
        private CheckBox checkBoxAttStatic;
        private CheckBox checkBoxMethAb;
        private Label label8;
        private TextBox textBoxMethPara;
        private Button buttonAttRem;
        private Button buttonMethRem;
        private DataGridView dataGridViewMeth;
        private Button buttonAttUpdate;
        private Button buttonMethUpdate;
    }
}