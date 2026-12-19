using System.ComponentModel;
using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;

namespace UML_diagram_maker
{
    public partial class FormClassEditor : Form
    {
        private readonly Class _class;
        private BindingList<DataTypes.Attribute> _attributes;
        private BindingList<Method> _methods;

        public FormClassEditor(Class umlClass)
        {
            this._class = umlClass;

            this._attributes = new BindingList<DataTypes.Attribute>();
            this._methods = new BindingList<Method>();

            InitializeComponent();

            this.dataGridViewAtt.DataSource = _attributes;
            dataGridViewMeth.DataSource = _methods;

            SetComponentValues();
        }
        private void SetComponentValues()
        {
            textBoxGeneralName.Text = this._class.Name;
            comboBoxGeneralType.SelectedIndex = this._class.Definition switch
            {
                Definitions.Abstract => 1,
                Definitions.Interface => 2,
                Definitions.Enum => 3,
                _ => 0
            };


            comboBoxGeneralVis.SelectedIndex = UmlNotation.VisibilityToIndex(this._class.Visibility);

            comboBoxAttAccess.SelectedIndex = 0;
            comboBoxMethAccess.SelectedIndex = 0;

            this._attributes.Clear();
            foreach (DataTypes.Attribute a in this._class.Attributes)
            {
                DataTypes.Attribute copy = new DataTypes.Attribute
                    (
                        a.Visibility,
                        a.Name,
                        a.DataType
                    );

                copy.IsStatic = a.IsStatic;
                copy.IsReadOnly = a.IsReadOnly;
                this._attributes.Add(copy);
            }

            this._methods.Clear();
            foreach (Method m in this._class.Methods)
            {
                Method copy = new Method
                    (
                        m.Visibility,
                        m.Name,
                        m.Type,
                        new List<string>(m.Parameters)
                    );

                copy.IsStatic = m.IsStatic;
                copy.IsAbstract = m.IsAbstract;

                this._methods.Add(copy);
            }
        }
        private void SetEntityValues()
        {
            this._class.Name = textBoxGeneralName.Text.Trim();
            this._class.Definition = comboBoxGeneralType.SelectedIndex
                switch
            {
                1 => Definitions.Abstract,
                2 => Definitions.Interface,
                3 => Definitions.Enum,
                _ => null
            };
            this._class.Visibility = UmlNotation.IndexToVisibility(comboBoxGeneralVis.SelectedIndex);

            this._class.Attributes.Clear();
            foreach (DataTypes.Attribute a in this._attributes)
                this._class.Attributes.Add(a);

            this._class.Methods.Clear();
            foreach (Method m in this._methods)
                this._class.Methods.Add(m);
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxGeneralName.Text))
            {
                MessageBox.Show("Zadejte název", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxGeneralName.Focus();
                return;
            }

            SetEntityValues();

            this.DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void buttonAddAtt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxAttName.Text))
            {
                MessageBox.Show("Zadejte název atributu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxAttName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxAttType.Text))
            {
                MessageBox.Show("Zadejte typ atributu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxAttType.Focus();
                return;
            }

            Visibilities visibility = UmlNotation.IndexToVisibility(comboBoxAttAccess.SelectedIndex);

            DataTypes.Attribute attribute = new DataTypes.Attribute
                (
                    visibility,
                    textBoxAttName.Text.Trim(),
                    textBoxAttType.Text.Trim()
                );

            attribute.IsStatic = checkBoxAttStatic.Checked;
            attribute.IsReadOnly = checkBoxAttReadonly.Checked;

            this._attributes.Add(attribute);
        }

        private void buttonAttRem_Click(object sender, EventArgs e)
        {
            if (dataGridViewAtt.CurrentRow == null)
                return;

            DataTypes.Attribute selected = (DataTypes.Attribute)dataGridViewAtt.CurrentRow.DataBoundItem;

            this._attributes.Remove(selected);
        }

        private void buttonAddMeth_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxMethName.Text))
            {
                MessageBox.Show("Zadejte název metody", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxMethName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxMethType.Text))
            {
                MessageBox.Show("Zadejte návratový typ metody", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxMethType.Focus();
                return;
            }

            Visibilities visibility = UmlNotation.IndexToVisibility(comboBoxMethAccess.SelectedIndex);

            string[] parts = textBoxMethPara.Text.Split(',',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            Method method = new Method
                (
                    visibility,
                    textBoxMethName.Text.Trim(),
                    textBoxMethType.Text.Trim(),
                    parts.ToList()
                );

            method.IsStatic = checkBoxMethStatic.Checked;
            method.IsAbstract = checkBoxMethAb.Checked;

            this._methods.Add(method);
        }

        private void buttonMethRem_Click(object sender, EventArgs e)
        {
            if (dataGridViewMeth.CurrentRow == null)
                return;

            Method selected = (Method)dataGridViewMeth.CurrentRow.DataBoundItem;

            this._methods.Remove(selected);
        }
        private void dataGridViewAtt_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewAtt.CurrentRow == null)
                return;

            DataTypes.Attribute a = (DataTypes.Attribute)dataGridViewAtt.CurrentRow.DataBoundItem;

            comboBoxAttAccess.SelectedIndex = UmlNotation.VisibilityToIndex(a.Visibility);
            textBoxAttName.Text = a.Name;
            textBoxAttType.Text = a.DataType;
            checkBoxAttStatic.Checked = a.IsStatic;
            checkBoxAttReadonly.Checked = a.IsReadOnly;
        }

        private void buttonAttUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewAtt.CurrentRow == null)
                return;

            if (string.IsNullOrWhiteSpace(textBoxAttName.Text) ||
                string.IsNullOrWhiteSpace(textBoxAttType.Text))
            {
                MessageBox.Show("Zadejte název i typ atributu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTypes.Attribute a = (DataTypes.Attribute)dataGridViewAtt.CurrentRow.DataBoundItem;

            a.Visibility = UmlNotation.IndexToVisibility(comboBoxAttAccess.SelectedIndex);
            a.Name = textBoxAttName.Text.Trim();
            a.DataType = textBoxAttType.Text.Trim();
            a.IsStatic = checkBoxAttStatic.Checked;
            a.IsReadOnly = checkBoxAttReadonly.Checked;

            _attributes.ResetItem(_attributes.IndexOf(a));
        }

        private void dataGridViewMeth_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewMeth.CurrentRow == null)
                return;

            Method m = (Method)dataGridViewMeth.CurrentRow.DataBoundItem;

            comboBoxMethAccess.SelectedIndex = UmlNotation.VisibilityToIndex(m.Visibility);
            textBoxMethName.Text = m.Name;
            textBoxMethType.Text = m.Type;
            textBoxMethPara.Text = string.Join(", ", m.Parameters);
            checkBoxMethStatic.Checked = m.IsStatic;
            checkBoxMethAb.Checked = m.IsAbstract;
        }
        private void buttonMethUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewMeth.CurrentRow == null)
                return;

            if (string.IsNullOrWhiteSpace(textBoxMethName.Text) || string.IsNullOrWhiteSpace(textBoxMethType.Text))
            {
                MessageBox.Show("Zadejte název i návratový typ metody", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Method m = (Method)dataGridViewMeth.CurrentRow.DataBoundItem;

            m.Visibility = UmlNotation.IndexToVisibility(comboBoxMethAccess.SelectedIndex);
            m.Name = textBoxMethName.Text.Trim();
            m.Type = textBoxMethType.Text.Trim();
            m.Parameters = textBoxMethPara.Text
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            m.IsStatic = checkBoxMethStatic.Checked;
            m.IsAbstract = checkBoxMethAb.Checked;

            _methods.ResetItem(_methods.IndexOf(m));
        }
    }
}
