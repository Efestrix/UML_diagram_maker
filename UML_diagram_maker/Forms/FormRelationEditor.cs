using System.ComponentModel;
using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Forms
{
    public partial class FormRelationEditor : Form
    {
        private readonly Diagram _diagram;
        private readonly BindingList<Relation> _relations = new BindingList<Relation>();


        public FormRelationEditor(Diagram diagram)
        {
            InitializeComponent();

            this._diagram = diagram;
            SetComponentValues();
        }

        private void SetComponentValues()
        {
            this.comboBoxFirstClass.DataSource = new List<UmlClass>(this._diagram.Classes);
            this.comboBoxFirstClass.DisplayMember = "Name";
            this.comboBoxSecondClass.DataSource = new List<UmlClass>(this._diagram.Classes);
            this.comboBoxSecondClass.DisplayMember = "Name";

            this.comboBoxRelDir.DataSource = Enum.GetValues<RelationType>();
            this.comboBoxMultiA.SelectedIndex = 0;
            this.comboBoxMultiB.SelectedIndex = 0;

            foreach (Relation r in this._diagram.Relations)
            {
                Relation copy = new Relation(r.Source, r.Target, r.Type);
                copy.Name = r.Name;
                copy.SourceMulti = r.SourceMulti;
                copy.TargetMulti = r.TargetMulti;
                this._relations.Add(copy);
                copy.Points = new List<Point>(r.Points);
            }

            this.listBoxRel.DataSource = this._relations;
        }
        private void SetEntityValues()
        {
            this._diagram.Relations.Clear();
            this._diagram.Relations.AddRange(this._relations);
        }

        private void buttonAddRel_Click(object sender, EventArgs e)
        {
            if (this.comboBoxFirstClass.SelectedItem is not UmlClass source ||
                this.comboBoxSecondClass.SelectedItem is not UmlClass target ||
                this.comboBoxRelDir.SelectedItem is not RelationType type)
                return;

            if (source == target)
            {
                MessageBox.Show("Vyber dvě různé třídy.");
                return;
            }

            Relation relation = new Relation(source, target, type);
            relation.Name = this.textBoxRelName.Text.Trim();
            relation.SourceMulti = this.comboBoxMultiA.Text;
            relation.TargetMulti = this.comboBoxMultiB.Text;
            this._relations.Add(relation);
        }

        private void buttonRelUpdate_Click(object sender, EventArgs e)
        {
            if (this.listBoxRel.SelectedItem == null)
                return;

            if (this.comboBoxFirstClass.SelectedItem is not UmlClass source ||
                this.comboBoxSecondClass.SelectedItem is not UmlClass target ||
                this.comboBoxRelDir.SelectedItem is not RelationType type)
                return;

            if (source == target)
            {
                MessageBox.Show("Vyber dvě různé třídy.");
                return;
            }

            Relation r = (Relation)this.listBoxRel.SelectedItem;

            r.Name = this.textBoxRelName.Text.Trim();
            r.Source = source;
            r.SourceId = source.Id;
            r.Target = target;
            r.TargetId = target.Id;
            r.Type = type;
            r.SourceMulti = this.comboBoxMultiA.Text;
            r.TargetMulti = this.comboBoxMultiB.Text;

            _relations.ResetItem(_relations.IndexOf(r));
        }

        private void buttonRelRem_Click(object sender, EventArgs e)
        {
            if (this.listBoxRel.SelectedItem == null)
                return;

            Relation selected = (Relation)this.listBoxRel.SelectedItem;

            this._relations.Remove(selected);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            SetEntityValues();
            this.DialogResult = DialogResult.OK;
        }

        private void listBoxRel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.listBoxRel.SelectedItem == null)
                return;

            Relation r = (Relation)this.listBoxRel.SelectedItem;

            this.comboBoxFirstClass.SelectedItem = r.Source;
            this.comboBoxSecondClass.SelectedItem = r.Target;
            this.comboBoxMultiA.SelectedItem = r.SourceMulti;
            this.comboBoxMultiB.SelectedItem = r.TargetMulti;
            this.textBoxRelName.Text = r.Name;
            this.comboBoxRelDir.Text = r.Type.ToString();
        }
    }
}
