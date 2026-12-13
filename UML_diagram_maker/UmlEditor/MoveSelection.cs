namespace DragAndDrop
{
    public class MoveSelection : Selection
    {
        public MoveSelection(Box box, int rx, int ry)
            : base(box, rx, ry)
        { }

        public override void Move(int x, int y)
        {
            _selectedBox.Move(x - _relativeX, y - _relativeY);
        }
    }
}
