using UML_diagram_maker.Entities;

namespace UML_diagram_maker
{
    public abstract class Selection
    {
        protected UmlClass _selectedBox;
        protected int _relativeX;
        protected int _relativeY;

        public Selection(UmlClass umlClass, int rx, int ry)
        {
            this._selectedBox = umlClass;
            this._relativeX = rx;
            this._relativeY = ry;
        }

        public void Select()
        {
            this._selectedBox.Select();
        }

        public void Unselect()
        {
            this._selectedBox.Unselect();
        }

        public abstract void Move(int x, int y);
    }
}
