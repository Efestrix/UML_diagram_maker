using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;

namespace UML_diagram_maker
{
    public partial class FormClassEditor : Form
    {
        private readonly Class _class;

        public FormClassEditor(Class umlClass)
        {
            InitializeComponent();

            this._class = umlClass;

            textBoxGeneralName.Text = umlClass.Name;
            comboBoxGeneralType.SelectedIndex = 0;
            comboBoxGeneralVis.SelectedIndex = 0;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxGeneralName.Text))
            {
                MessageBox.Show("Zadejte název", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxGeneralName.Focus();
                return;
            }

            this._class.Name = textBoxGeneralName.Text.Trim();

            this._class.Definition = comboBoxGeneralType.SelectedIndex
                switch
                { 
                    1 => Definitions.Abstract,
                    2 => Definitions.Interface,
                    3 => Definitions.Enum,
                    _ => null
                };

            this.DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
