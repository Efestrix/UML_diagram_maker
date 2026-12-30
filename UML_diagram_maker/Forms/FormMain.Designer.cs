namespace UML_diagram_maker
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox = new PictureBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            menuFileNew = new ToolStripMenuItem();
            menuFileOpen = new ToolStripMenuItem();
            menuFileSave = new ToolStripMenuItem();
            menuFileSaveAs = new ToolStripMenuItem();
            xdToolStripMenuItem = new ToolStripSeparator();
            menuFileExport = new ToolStripMenuItem();
            menuFilePNG = new ToolStripMenuItem();
            menuFileKod = new ToolStripMenuItem();
            hiToolStripMenuItem = new ToolStripSeparator();
            menuFileExit = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            menuEditAddClass = new ToolStripMenuItem();
            menuEditAddRelation = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            menuEditSelected = new ToolStripMenuItem();
            menuEditDeleteSelected = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            saveFileDialog2 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog3 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox
            // 
            pictureBox.BackColor = Color.White;
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(0, 24);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(784, 437);
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            pictureBox.Paint += pictureBox_Paint;
            pictureBox.MouseDoubleClick += pictureBox_MouseDoubleClick;
            pictureBox.MouseDown += pictureBox_MouseDown;
            pictureBox.MouseMove += pictureBox_MouseMove;
            pictureBox.MouseUp += pictureBox_MouseUp;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(784, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuFileNew, menuFileOpen, menuFileSave, menuFileSaveAs, xdToolStripMenuItem, menuFileExport, hiToolStripMenuItem, menuFileExit });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // menuFileNew
            // 
            menuFileNew.Name = "menuFileNew";
            menuFileNew.ShortcutKeys = Keys.Control | Keys.N;
            menuFileNew.Size = new Size(155, 22);
            menuFileNew.Text = "New";
            menuFileNew.Click += menuFileNew_Click;
            // 
            // menuFileOpen
            // 
            menuFileOpen.Name = "menuFileOpen";
            menuFileOpen.ShortcutKeys = Keys.Control | Keys.O;
            menuFileOpen.Size = new Size(155, 22);
            menuFileOpen.Text = "Open...";
            menuFileOpen.Click += menuFileOpen_Click;
            // 
            // menuFileSave
            // 
            menuFileSave.Name = "menuFileSave";
            menuFileSave.ShortcutKeys = Keys.Control | Keys.S;
            menuFileSave.Size = new Size(155, 22);
            menuFileSave.Text = "Save";
            menuFileSave.Click += menuFileSave_Click;
            // 
            // menuFileSaveAs
            // 
            menuFileSaveAs.Name = "menuFileSaveAs";
            menuFileSaveAs.Size = new Size(155, 22);
            menuFileSaveAs.Text = "Save As...";
            menuFileSaveAs.Click += menuFileSaveAs_Click;
            // 
            // xdToolStripMenuItem
            // 
            xdToolStripMenuItem.Name = "xdToolStripMenuItem";
            xdToolStripMenuItem.Size = new Size(152, 6);
            // 
            // menuFileExport
            // 
            menuFileExport.DropDownItems.AddRange(new ToolStripItem[] { menuFilePNG, menuFileKod });
            menuFileExport.Name = "menuFileExport";
            menuFileExport.Size = new Size(155, 22);
            menuFileExport.Text = "Export";
            // 
            // menuFilePNG
            // 
            menuFilePNG.Name = "menuFilePNG";
            menuFilePNG.Size = new Size(121, 22);
            menuFilePNG.Text = "PNG...";
            menuFilePNG.Click += menuFilePNG_Click;
            // 
            // menuFileKod
            // 
            menuFileKod.Name = "menuFileKod";
            menuFileKod.Size = new Size(121, 22);
            menuFileKod.Text = "C# kód...";
            menuFileKod.Click += menuFileKod_Click;
            // 
            // hiToolStripMenuItem
            // 
            hiToolStripMenuItem.Name = "hiToolStripMenuItem";
            hiToolStripMenuItem.Size = new Size(152, 6);
            // 
            // menuFileExit
            // 
            menuFileExit.Name = "menuFileExit";
            menuFileExit.Size = new Size(155, 22);
            menuFileExit.Text = "Exit";
            menuFileExit.Click += menuFileExit_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuEditAddClass, menuEditAddRelation, toolStripMenuItem1, menuEditSelected, menuEditDeleteSelected });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // menuEditAddClass
            // 
            menuEditAddClass.Name = "menuEditAddClass";
            menuEditAddClass.ShortcutKeys = Keys.Control | Keys.A;
            menuEditAddClass.Size = new Size(189, 22);
            menuEditAddClass.Text = "Add class...";
            menuEditAddClass.Click += menuEditAddClass_Click;
            // 
            // menuEditAddRelation
            // 
            menuEditAddRelation.Name = "menuEditAddRelation";
            menuEditAddRelation.ShortcutKeys = Keys.Control | Keys.R;
            menuEditAddRelation.Size = new Size(189, 22);
            menuEditAddRelation.Text = "Add relation...";
            menuEditAddRelation.Click += menuEditAddRelation_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(186, 6);
            // 
            // menuEditSelected
            // 
            menuEditSelected.Name = "menuEditSelected";
            menuEditSelected.Size = new Size(189, 22);
            menuEditSelected.Text = "Edit selected...";
            menuEditSelected.Click += menuEditSelected_Click;
            // 
            // menuEditDeleteSelected
            // 
            menuEditDeleteSelected.Name = "menuEditDeleteSelected";
            menuEditDeleteSelected.ShortcutKeys = Keys.Delete;
            menuEditDeleteSelected.Size = new Size(189, 22);
            menuEditDeleteSelected.Text = "Delete selected";
            menuEditDeleteSelected.Click += menuEditDeleteSelected_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.FileName = "diagram.png";
            saveFileDialog1.Filter = "PNG obrázek (*.png)|*.png";
            // 
            // saveFileDialog2
            // 
            saveFileDialog2.FileName = "diagram.json";
            saveFileDialog2.Filter = "UML diagram (*.json)|*.json";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "UML diagram (*.json)|*.json";
            // 
            // saveFileDialog3
            // 
            saveFileDialog3.FileName = "diagram.cs";
            saveFileDialog3.Filter = "C# soubor (*.cs)|*.cs";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(pictureBox);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "UML Editor";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem menuFileNew;
        private ToolStripMenuItem menuFileOpen;
        private ToolStripMenuItem menuFileSave;
        private ToolStripMenuItem menuFileSaveAs;
        private ToolStripMenuItem menuFileExport;
        private ToolStripMenuItem menuFilePNG;
        private ToolStripMenuItem menuFileKod;
        private ToolStripMenuItem menuFileExit;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem menuEditAddClass;
        private ToolStripMenuItem menuEditAddRelation;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem menuEditSelected;
        private ToolStripMenuItem menuEditDeleteSelected;
        private ToolStripSeparator xdToolStripMenuItem;
        private ToolStripSeparator hiToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
        private SaveFileDialog saveFileDialog2;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog3;
    }
}
