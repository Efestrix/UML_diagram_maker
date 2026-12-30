namespace UML_diagram_maker.Forms
{
    partial class FormRelationEditor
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
            buttonRelUpdate = new Button();
            buttonRelRem = new Button();
            label6 = new Label();
            label7 = new Label();
            buttonAddRel = new Button();
            label2 = new Label();
            textBoxRelName = new TextBox();
            label1 = new Label();
            labelSecondClass = new Label();
            labelFirstClass = new Label();
            comboBoxSecondClass = new ComboBox();
            comboBoxFirstClass = new ComboBox();
            comboBoxRelDir = new ComboBox();
            label9 = new Label();
            comboBoxMultiA = new ComboBox();
            comboBoxMultiB = new ComboBox();
            label10 = new Label();
            listBoxRel = new ListBox();
            label3 = new Label();
            buttonCancel = new Button();
            buttonOk = new Button();
            SuspendLayout();
            // 
            // buttonRelUpdate
            // 
            buttonRelUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonRelUpdate.ForeColor = Color.SteelBlue;
            buttonRelUpdate.Location = new Point(411, 296);
            buttonRelUpdate.Name = "buttonRelUpdate";
            buttonRelUpdate.Size = new Size(65, 30);
            buttonRelUpdate.TabIndex = 78;
            buttonRelUpdate.Text = "Update";
            buttonRelUpdate.UseVisualStyleBackColor = true;
            buttonRelUpdate.Click += buttonRelUpdate_Click;
            // 
            // buttonRelRem
            // 
            buttonRelRem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonRelRem.ForeColor = Color.FromArgb(192, 0, 0);
            buttonRelRem.Location = new Point(482, 296);
            buttonRelRem.Name = "buttonRelRem";
            buttonRelRem.Size = new Size(65, 30);
            buttonRelRem.TabIndex = 75;
            buttonRelRem.Text = "Remove";
            buttonRelRem.UseVisualStyleBackColor = true;
            buttonRelRem.Click += buttonRelRem_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label6.Location = new Point(63, 221);
            label6.Name = "label6";
            label6.Size = new Size(101, 21);
            label6.TabIndex = 60;
            label6.Text = "Multiplicity A";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label7.Location = new Point(21, 108);
            label7.Name = "label7";
            label7.Size = new Size(177, 30);
            label7.TabIndex = 59;
            label7.Text = "Relation settings";
            // 
            // buttonAddRel
            // 
            buttonAddRel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonAddRel.ForeColor = Color.Orange;
            buttonAddRel.Location = new Point(350, 296);
            buttonAddRel.Name = "buttonAddRel";
            buttonAddRel.Size = new Size(55, 30);
            buttonAddRel.TabIndex = 57;
            buttonAddRel.Text = "Add";
            buttonAddRel.UseVisualStyleBackColor = true;
            buttonAddRel.Click += buttonAddRel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(332, 153);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 53;
            label2.Text = "Direction";
            // 
            // textBoxRelName
            // 
            textBoxRelName.Location = new Point(102, 177);
            textBoxRelName.Name = "textBoxRelName";
            textBoxRelName.Size = new Size(160, 23);
            textBoxRelName.TabIndex = 52;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(63, 153);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 51;
            label1.Text = "Name";
            // 
            // labelSecondClass
            // 
            labelSecondClass.AutoSize = true;
            labelSecondClass.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            labelSecondClass.Location = new Point(332, 39);
            labelSecondClass.Name = "labelSecondClass";
            labelSecondClass.Size = new Size(98, 21);
            labelSecondClass.TabIndex = 46;
            labelSecondClass.Text = "Second class";
            // 
            // labelFirstClass
            // 
            labelFirstClass.AutoSize = true;
            labelFirstClass.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            labelFirstClass.Location = new Point(63, 39);
            labelFirstClass.Name = "labelFirstClass";
            labelFirstClass.Size = new Size(77, 21);
            labelFirstClass.TabIndex = 45;
            labelFirstClass.Text = "First class";
            // 
            // comboBoxSecondClass
            // 
            comboBoxSecondClass.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSecondClass.FormattingEnabled = true;
            comboBoxSecondClass.Location = new Point(387, 63);
            comboBoxSecondClass.Name = "comboBoxSecondClass";
            comboBoxSecondClass.Size = new Size(160, 23);
            comboBoxSecondClass.TabIndex = 80;
            // 
            // comboBoxFirstClass
            // 
            comboBoxFirstClass.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFirstClass.FormattingEnabled = true;
            comboBoxFirstClass.Location = new Point(102, 63);
            comboBoxFirstClass.Name = "comboBoxFirstClass";
            comboBoxFirstClass.Size = new Size(160, 23);
            comboBoxFirstClass.TabIndex = 81;
            // 
            // comboBoxRelDir
            // 
            comboBoxRelDir.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRelDir.FormattingEnabled = true;
            comboBoxRelDir.Items.AddRange(new object[] { "unidirectional", "bidirectional", "unspecified", "self/reflexive" });
            comboBoxRelDir.Location = new Point(387, 177);
            comboBoxRelDir.Name = "comboBoxRelDir";
            comboBoxRelDir.Size = new Size(160, 23);
            comboBoxRelDir.TabIndex = 83;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label9.Location = new Point(332, 221);
            label9.Name = "label9";
            label9.Size = new Size(100, 21);
            label9.TabIndex = 84;
            label9.Text = "Multiplicity B";
            // 
            // comboBoxMultiA
            // 
            comboBoxMultiA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMultiA.FormattingEnabled = true;
            comboBoxMultiA.Items.AddRange(new object[] { "1", "*", "0..1", "1..*", "0..*" });
            comboBoxMultiA.Location = new Point(102, 245);
            comboBoxMultiA.Name = "comboBoxMultiA";
            comboBoxMultiA.Size = new Size(160, 23);
            comboBoxMultiA.TabIndex = 85;
            // 
            // comboBoxMultiB
            // 
            comboBoxMultiB.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMultiB.FormattingEnabled = true;
            comboBoxMultiB.Items.AddRange(new object[] { "1", "*", "0..1", "1..*", "0..*" });
            comboBoxMultiB.Location = new Point(387, 245);
            comboBoxMultiB.Name = "comboBoxMultiB";
            comboBoxMultiB.Size = new Size(160, 23);
            comboBoxMultiB.TabIndex = 86;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label10.Location = new Point(21, 293);
            label10.Name = "label10";
            label10.Size = new Size(178, 30);
            label10.TabIndex = 87;
            label10.Text = "Current relations";
            // 
            // listBoxRel
            // 
            listBoxRel.FormattingEnabled = true;
            listBoxRel.Location = new Point(21, 332);
            listBoxRel.Name = "listBoxRel";
            listBoxRel.Size = new Size(526, 319);
            listBoxRel.TabIndex = 88;
            listBoxRel.SelectedIndexChanged += listBoxRel_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label3.Location = new Point(21, 9);
            label3.Name = "label3";
            label3.Size = new Size(81, 30);
            label3.TabIndex = 89;
            label3.Text = "Classes";
            // 
            // buttonCancel
            // 
            buttonCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonCancel.ForeColor = Color.FromArgb(192, 0, 0);
            buttonCancel.Location = new Point(482, 673);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(65, 30);
            buttonCancel.TabIndex = 90;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonOk
            // 
            buttonOk.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            buttonOk.ForeColor = Color.FromArgb(0, 192, 0);
            buttonOk.Location = new Point(411, 673);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(65, 30);
            buttonOk.TabIndex = 91;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // FormRelationEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 731);
            Controls.Add(buttonOk);
            Controls.Add(buttonCancel);
            Controls.Add(label3);
            Controls.Add(listBoxRel);
            Controls.Add(label10);
            Controls.Add(comboBoxMultiB);
            Controls.Add(comboBoxMultiA);
            Controls.Add(label9);
            Controls.Add(comboBoxRelDir);
            Controls.Add(comboBoxFirstClass);
            Controls.Add(comboBoxSecondClass);
            Controls.Add(buttonRelUpdate);
            Controls.Add(buttonRelRem);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(buttonAddRel);
            Controls.Add(label2);
            Controls.Add(textBoxRelName);
            Controls.Add(label1);
            Controls.Add(labelSecondClass);
            Controls.Add(labelFirstClass);
            Name = "FormRelationEditor";
            Text = "Relation editor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonRelUpdate;
        private Button buttonRelRem;
        private Label label6;
        private Label label7;
        private Button buttonAddRel;
        private Label label2;
        private TextBox textBoxRelName;
        private Label label1;
        private Label labelSecondClass;
        private Label labelFirstClass;
        private ComboBox comboBoxSecondClass;
        private ComboBox comboBoxFirstClass;
        private ComboBox comboBoxRelDir;
        private Label label9;
        private ComboBox comboBoxMultiA;
        private ComboBox comboBoxMultiB;
        private Label label10;
        private ListBox listBoxRel;
        private Label label3;
        private Button buttonCancel;
        private Button buttonOk;
    }
}