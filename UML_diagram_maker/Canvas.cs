using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Interaction;
using UML_diagram_maker.Models;

namespace UML_diagram_maker
{
    public class Canvas
    {
        private readonly Diagram _diagram;
        private Selection? _selection;
        private UmlClass? _selectedClass;
        public UmlClass? SelectedClass => this._selectedClass;
        public Diagram Diagram => this._diagram;

        public Canvas()
        {
            this._diagram = new Diagram();
            this._selection = null;
            this._selectedClass = null;

            this.CreateSampleData();
        }
        private void CreateSampleData()
        {
            for (int i = 0; i < 3; i++)
            {
                UmlClass umlClass = new UmlClass(10 + i * 180, 10);
                this._diagram.Classes.Add(umlClass);
            }

            Data();
        }
        private void Data()
        {
            this._diagram.Classes[0].Name = "Person";
            this._diagram.Classes[0].Attributes.Add(new DataTypes.Attribute(Visibilities.Public, "Name", "string"));
            this._diagram.Classes[0].Attributes.Add(new DataTypes.Attribute(Visibilities.Protected, "Age", "int"));
            this._diagram.Classes[0].Attributes.Add(new DataTypes.Attribute(Visibilities.Internal, "Age", "int"));
            this._diagram.Classes[0].Methods.Add(new Method(Visibilities.Public, "Greet", "void", new List<string>()));
            this._diagram.Classes[0].Methods.Add(new Method(Visibilities.Private, "Hello", "string", new List<string>() { "gay", "world" }));
            this._diagram.Classes[0].Definition = Definitions.Abstract;

            this._diagram.Classes[1].Name = "Student";
            this._diagram.Classes[1].Attributes.Add(new DataTypes.Attribute(Visibilities.Public, "StudentId", "int"));
            this._diagram.Classes[1].Methods.Add(new Method(Visibilities.Public, "Enroll", "void", new List<string>()));

            this._diagram.Classes[2].Name = "Teacher";
            this._diagram.Classes[2].Attributes.Add(new DataTypes.Attribute(Visibilities.Public, "EmployeeId", "int"));
            this._diagram.Classes[2].Methods.Add(new Method(Visibilities.Public, "AssignGrade", "void", new List<string>()));
            this._diagram.Classes[2].Definition = Definitions.Interface;
        }

        public void Draw(Graphics g)
        {
            foreach (IDiagramElement element in this._diagram.Elements)
                element.Draw(g);
        }

        public void Select(int x, int y)
        {
            this.ClearSelection();

            for (int i = this._diagram.Classes.Count - 1; i >= 0; i--)
            {
                UmlClass umlClass = this._diagram.Classes[i];
                int rx = x - umlClass.PositionX;
                int ry = y - umlClass.PositionY;

                if (umlClass.IsOnResizeHandle(x, y))
                    this._selection = new ResizeSelection(umlClass, rx, ry);
                else if (umlClass.Contains(x, y))
                    this._selection = new MoveSelection(umlClass, rx, ry);
                else
                    continue;
                
                this._selectedClass = umlClass;
                umlClass.IsSelected = true;
                this.BringToFront(umlClass);
                return;
            }
        }

        public void Move(int x, int y)
        {
            if (this._selection == null)
                return;

            this._selection.Move(x, y);
        }

        private void ClearSelection()
        {
            if (this._selectedClass != null)
                this._selectedClass.IsSelected = false;

            this._selection = null;
            this._selectedClass = null;
        }

        public void EndDrag()
        {
            this._selection = null;
        }

        private void BringToFront(UmlClass umlClass)
        {
            this._diagram.Classes.Remove(umlClass);
            this._diagram.Classes.Add(umlClass);
        }
        public void Clear()
        {
            this._diagram.Classes.Clear();
            this.ClearSelection();
        }

        public void AddClass(UmlClass umlClass, int canvasWidth , int canvasHeight)
        {
            int x = Math.Max(0, (canvasWidth - umlClass.Width) / 2);
            int y = Math.Max(0, (canvasHeight - umlClass.Height) / 2);

            const int step = 20;
            while (this.IsPositionTaken(x, y))
            {
                x += step;
                y += step;
            }

            umlClass.Move(x, y);
            this._diagram.Classes.Add(umlClass);

            this.ClearSelection();
            umlClass.IsSelected = true;
            this._selectedClass = umlClass;
        }

        private bool IsPositionTaken(int x, int y)
        {
            foreach (UmlClass c in this._diagram.Classes)
            {
                if (c.PositionX == x && c.PositionY == y)
                    return true;
            }
            return false;
        }

        public void DeleteSelected()
        {
            if (this.SelectedClass == null)
                return;

            this._diagram.Classes.Remove(SelectedClass);
            this.ClearSelection();
        }

        public void LoadDiagram(Diagram loaded)
        {
            this.ClearSelection();
            this._diagram.Classes.Clear();
            this._diagram.Classes.AddRange(loaded.Classes);
        }
    }
}
