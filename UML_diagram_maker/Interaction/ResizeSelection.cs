using UML_diagram_maker.Models;

namespace UML_diagram_maker.Interaction
{
    public class ResizeSelection : Selection
    {
        private UmlClass umlClass;
        private int rx;
        private int ry;

        public ResizeSelection(UmlClass umlClass, int rx, int ry)
            : base(umlClass, rx, ry)
        { }

        public override void Move(int x, int y)
        {
            int dx = this._umlClass.Width - this._relativeX;
            int dy = this._umlClass.Height - this._relativeY;

            this._umlClass.Resize(x - this._umlClass.PositionX + dx, y - this._umlClass.PositionY + dy);

            this._relativeX = this._umlClass.Width - dx;
            this._relativeY = this._umlClass.Height - dy;
        }
    }
}
