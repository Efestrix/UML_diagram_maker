using UML_diagram_maker.Models;

namespace UML_diagram_maker
{
    public partial class FormMain : Form
    {
        private Canvas _canvas;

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
            pictureBox.Refresh();
        }
        private void menuFileOpen_Click(object sender, EventArgs e)
        {

        }
        private void menuFileSave_Click(object sender, EventArgs e)
        {

        }

        private void menuFilePNG_Click(object sender, EventArgs e)
        {

        }

        private void menuFileKod_Click(object sender, EventArgs e)
        {

        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuEditAddClass_Click(object sender, EventArgs e)
        {
            UmlClass umlClass = new UmlClass(50, 50);
            using FormClassEditor formEdit = new FormClassEditor(umlClass);
            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                _canvas.AddClass(umlClass);
                pictureBox.Refresh();
            }
        }

        private void menuEditAddRelation_Click(object sender, EventArgs e)
        {

        }

        private void menuEditSelected_Click(object sender, EventArgs e)
        {

        }

        private void menuEditDeleteSelected_Click(object sender, EventArgs e)
        {

        }

        private void menuFileSaveAs_Click(object sender, EventArgs e)
        {

        }
    }
}
