using UML_diagram_maker.Models;
using UML_diagram_maker.Interaction;

namespace UML_diagram_maker
{
    public class Canvas
    {
        private readonly Diagram _diagram;
        private Selection? _selection;
        private UmlClass? _selectedClass;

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

            this._diagram.Classes[0].Name = "Person";
            this._diagram.Classes[0].Attributes.Add("+ Name: string");
            this._diagram.Classes[0].Attributes.Add("+ Age: int");
            this._diagram.Classes[0].Methods.Add("+ Greet(): void");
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
    }
}
