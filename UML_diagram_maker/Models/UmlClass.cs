using UML_diagram_maker.Rendering;

namespace UML_diagram_maker.Models
{
    public class UmlClass : IDiagramElement
    {
        public const int ResizeHandleSize = 10;

        public string Name { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Methods { get; set; }
        public Color Color { get; set; }
        public bool IsSelected { get; set; }

        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public int MinWidth { get; set; } = 80;
        public int MinHeight { get; set; } = 60;
        public int MaxWidth { get; set; } = 400;
        public int MaxHeight { get; set; } = 400;

        public Rectangle Bounds => new Rectangle(PositionX, PositionY, Width, Height);
        

        public UmlClass(int x, int y)
        {
            this.Name = "Class";
            this.Attributes = new List<string>();
            this.Methods = new List<string>();
            this.Color = Color.LightGray;

            this.PositionX = x;
            this.PositionY = y;
            this.Width = 160;
            this.Height = 120;
        }

        public void Move(int x, int y)
        {
            this.PositionX = x;
            this.PositionY = y;
        }

        public void Resize(int w, int h)
        {
            this.Width = Math.Clamp(w, this.MinWidth, this.MaxWidth);
            this.Height = Math.Clamp(h, this.MinHeight, this.MaxHeight);
        }

        public bool Contains(int x, int y)
        {
            return x > this.PositionX && x <= this.PositionX + this.Width
                && y > this.PositionY && y <= this.PositionY + this.Height;
        }

        public bool IsOnResizeHandle(int x, int y)
        {
            return x > (this.PositionX + this.Width - ResizeHandleSize) 
                && x <= this.PositionX + this.Width
                && y > (this.PositionY + this.Height - ResizeHandleSize) 
                && y <= this.PositionY + this.Height;
        }

        public void Draw(Graphics g) 
        {
            UmlClassRenderer.Draw(g, this);
        }
    }
}
