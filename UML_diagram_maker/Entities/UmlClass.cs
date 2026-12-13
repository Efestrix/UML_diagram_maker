namespace UML_diagram_maker.Entities
{
    public class UmlClass
    {
        public string Name { get; set; }
        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public Color Color { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Methods { get; set; }
        public Rectangle Bounds => new Rectangle(PositionX, PositionY, Width, Height);
        public int MinWidth { get; set; }
        public int MinHeight { get; set; }
        public int MaxWidth { get; set; }
        public int MaxHeight { get; set; }
        public static readonly Font DefaultFont = new Font("Arial", 10);
        public static readonly Font BoldFont = new Font("Arial", 10, FontStyle.Bold);
        public bool IsSelected { get; set; }

        public UmlClass(int x, int y)
        {
            this.PositionX = x;
            this.PositionY = y;

            this.Width = 80;
            this.Height = 80;
            this.Color = Color.Red;
            this.Name = "Class";

            this.MinWidth = 80;
            this.MinHeight = 40;
            this.MaxWidth = 320;
            this.MaxHeight = 320;

            this.Attributes = new List<string>();
            this.Methods = new List<string>();
        }

        public void Select()
        {
            this.IsSelected = true;
        }

        public void Unselect()
        {
            this.IsSelected = false;
        }

        public void Move(int x, int y)
        {
            this.PositionX = x;
            this.PositionY = y;
        }

        public void Resize(int w, int h)
        {
            if (w < this.MinWidth)
                w = this.MinWidth;

            if (h < this.MinHeight)
                h = this.MinHeight;

            if (w > this.MaxWidth)
                w = this.MaxWidth;

            if (h > this.MaxHeight)
                h = this.MaxHeight;

            this.Width = w;
            this.Height = h;
        }

        public void Draw(Graphics g)
        {
            using Brush brush = new SolidBrush(this.Color);

            g.TranslateTransform(this.PositionX, this.PositionY);
            g.FillRectangle(brush, 0, 0, this.Width, this.Height);
            g.FillRectangle(Brushes.Black, this.Width - 10, this.Height - 10, 10, 10);

            if (this.IsSelected)
            {
                using Pen pen = new Pen(Color.DodgerBlue, 3);
                g.DrawRectangle(pen, 0, 0, this.Width, this.Height);
            }
            else
            {
                g.DrawRectangle(Pens.Black, 0, 0, this.Width, this.Height);
            }
            int lineHeight = DefaultFont.Height;
            int y = 4;
            StringFormat center = new StringFormat()
            {
                Alignment = StringAlignment.Center
            };
            g.DrawString(this.Name, BoldFont, Brushes.Black, new RectangleF(0, y, this.Width, lineHeight), center);
            y += lineHeight + 4;
            g.DrawLine(Pens.Black, 0, y, this.Width, y);

            foreach (string attribute in this.Attributes)
            {
                y += 4;
                g.DrawString(attribute, DefaultFont, Brushes.Black, new RectangleF(0, y, this.Width, lineHeight));
                y += lineHeight;
            }
            g.DrawLine(Pens.Black, 0, y, this.Width, y);
            foreach (string method in this.Methods)
            {
                y += 4;
                g.DrawString(method, DefaultFont, Brushes.Black, new RectangleF(0, y, this.Width, lineHeight));
                y += lineHeight;
            }
            g.ResetTransform();
        }

        public bool IsInCollision(int x, int y)
        {
            return x > this.PositionX && x <= this.PositionX + this.Width
                && y > this.PositionY && y <= this.PositionY + this.Height;
        }

        public bool IsInCollisionWithCorner(int x, int y)
        {
            return x > (this.PositionX + this.Width - 10) && x <= this.PositionX + this.Width
                && y > (this.PositionY + this.Height - 10) && y <= this.PositionY + this.Height;
        }
    }
}
