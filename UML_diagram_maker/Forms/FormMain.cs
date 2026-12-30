using UML_diagram_maker.Models;
using System.Drawing.Imaging;
using UML_diagram_maker.Storage;
using System.Text.Json;
using UML_diagram_maker.Forms;
using UML_diagram_maker.Generation;

namespace UML_diagram_maker
{
    public partial class FormMain : Form
    {
        private Canvas _canvas;
        private string? _currentFilePath = null;

        public FormMain()
        {
            _canvas = new Canvas();


            InitializeComponent();
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            _canvas.EndDrag();
            pictureBox.Refresh();
        }

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                _canvas.RemovePoint(e.X, e.Y);
                pictureBox.Refresh();
                return;
            }

            _canvas.Select(e.X, e.Y);
            pictureBox.Refresh();
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            _canvas.Move(e.X, e.Y);
            pictureBox.Refresh();
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            _canvas.Draw(e.Graphics);
        }



        private void menuFileNew_Click(object sender, EventArgs e)
        {
            _canvas.Clear();
            _currentFilePath = null;
            pictureBox.Refresh();
        }
        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                Diagram? loaded = DiagramStorage.Load(openFileDialog1.FileName);
                if (loaded == null)
                {
                    MessageBox.Show("Soubor neobsahuje diagram.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _canvas.LoadDiagram(loaded);
                _currentFilePath = openFileDialog1.FileName;
                pictureBox.Refresh();
            }
            catch (JsonException)
            {
                MessageBox.Show("Soubor není platný diagram.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Soubor nejde otevřít: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void menuFileSave_Click(object sender, EventArgs e)
        {
            if (_currentFilePath == null)
            {
                menuFileSaveAs_Click(sender, e);
                return;
            }

            DiagramStorage.Save(_canvas.Diagram, _currentFilePath);
        }

        private void menuFilePNG_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            using Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height);
            using Graphics g = Graphics.FromImage(bitmap);

            _canvas.ClearSelection();
            g.Clear(Color.White);
            _canvas.Draw(g, false);

            bitmap.Save(saveFileDialog1.FileName, ImageFormat.Png);
        }

        private void menuFileKod_Click(object sender, EventArgs e)
        {
            if (saveFileDialog3.ShowDialog() != DialogResult.OK)
                return;

            string code = CodeGenerator.GenerateDiagram(_canvas.Diagram);
            File.WriteAllText(saveFileDialog3.FileName, code);
        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void menuEditAddClass_Click(object sender, EventArgs e)
        {
            UmlClass umlClass = new UmlClass(0, 0);
            using FormClassEditor formEdit = new FormClassEditor(umlClass);

            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                _canvas.AddClass(umlClass, pictureBox.Width, pictureBox.Height);
                pictureBox.Refresh();
            }
        }

        private void menuEditAddRelation_Click(object sender, EventArgs e)
        {
            if (_canvas.Diagram.Classes.Count < 2)
            {
                MessageBox.Show("Nejdřív vytvoř aspoň dvě třídy.");
                return;
            }

            using FormRelationEditor formRel = new FormRelationEditor(_canvas.Diagram);
            if (formRel.ShowDialog() == DialogResult.OK)
                pictureBox.Refresh();
        }

        private void menuEditSelected_Click(object sender, EventArgs e)
        {
            if (_canvas.SelectedClass == null)
            {
                MessageBox.Show("Nejdřív vyberte třídu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FormClassEditor formEdit = new FormClassEditor(_canvas.SelectedClass);
            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Refresh();
            }


        }

        private void menuEditDeleteSelected_Click(object sender, EventArgs e)
        {
            UmlClass? selected = _canvas.SelectedClass;

            if (selected == null)
                return;

            DialogResult result = MessageBox.Show
                (
                    $"Opravdu chcete smazat třídu {selected.Name}?",
                    "Smazat třídu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                _canvas.DeleteSelected();
                pictureBox.Refresh();
            }
        }

        private void menuFileSaveAs_Click(object sender, EventArgs e)
        {
            if (saveFileDialog2.ShowDialog() != DialogResult.OK)
                return;

            DiagramStorage.Save(_canvas.Diagram, saveFileDialog2.FileName);
            _currentFilePath = saveFileDialog2.FileName;
        }

        private void pictureBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _canvas.AddPoint(e.X, e.Y);
            pictureBox.Refresh();
        }
    }
}
