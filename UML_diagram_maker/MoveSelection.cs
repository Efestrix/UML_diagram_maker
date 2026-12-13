using UML_diagram_maker.Entities;

namespace UML_diagram_maker
{
    public class MoveSelection : Selection
    {
        public MoveSelection(UmlClass umlClass, int rx, int ry)
            : base(umlClass, rx, ry)
        { }

        public override void Move(int x, int y)
        {
            _selectedBox.Move(x - _relativeX, y - _relativeY);
        }
    }
}
