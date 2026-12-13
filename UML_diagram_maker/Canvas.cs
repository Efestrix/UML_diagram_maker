using UML_diagram_maker.Entities;

namespace UML_diagram_maker
{
    public class Canvas
    {
        private List<UmlClass> _classes;
        private Selection? _selection;
        private UmlClass? _selectedClass;

        public Canvas()
        {
            this._classes = new List<UmlClass>();
            this._selection = null;

            for (int i = 0; i < 5; i++)
            {
                UmlClass umlClass = new UmlClass(10, (i * 100) + 10);
                this._classes.Add(umlClass);
            }

            _classes[0].Attributes.Add("+ jmeno : string");
            _classes[0].Methods.Add("+ Zvuk() : void");
        }

        public void Draw(Graphics g)
        {
            foreach (UmlClass umlClass in this._classes)
                umlClass.Draw(g);
        }

        public void Select(int x, int y)
        {
            for (int i = 0; i < this._classes.Count; i++)
            {
                UmlClass umlClass = this._classes[i];
                if (umlClass.IsInCollisionWithCorner(x, y))
                {
                    this._selection = new ResizeSelection(umlClass, x - umlClass.PositionX, y - umlClass.PositionY);
                    this._selection.Select();
                    return;
                }
                else if (umlClass.IsInCollision(x, y))
                {
                    this._selection = new MoveSelection(umlClass, x - umlClass.PositionX, y - umlClass.PositionY);
                    this._selection.Select();
                    return;
                }
            }
        }
        public void Unselect()
        {
            if (this._selection == null)
                return;

            this._selection.Unselect();
            this._selection = null;
        }

        public void Move(int x, int y)
        {
            if (this._selection == null)
                return;

            this._selection.Move(x, y);
        }
    }
}
