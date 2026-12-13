namespace DragAndDrop
{
    public abstract class Selection
    {
        protected Box _selectedBox;
        protected int _relativeX;
        protected int _relativeY;

        public Selection(Box box, int rx, int ry)
        {
            _selectedBox = box;
            _relativeX = rx;
            _relativeY = ry;
        }

        public void Select()
        {
            _selectedBox.Select();
        }

        public void Unselect()
        {
            _selectedBox.Unselect();
        }

        public abstract void Move(int x, int y);
    }
}
