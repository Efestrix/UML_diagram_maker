using UML_diagram_maker.Models;

namespace UML_diagram_maker.Interaction
{
    public class MoveSelection : ClassSelection
    {
        public MoveSelection(UmlClass umlClass, int rx, int ry)
            : base(umlClass, rx, ry)
        { }

        public override void Move(int x, int y)
        {
            this._umlClass.Move(x - this._relativeX, y - this._relativeY);
        }
    }
}
