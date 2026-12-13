using System;
using System.Collections.Generic;
using System.Text;

namespace UML_diagram_maker.Entities
{
    public class UmlClass
    {
        public string Name { get; set; }
        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public Brush Color { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Methods { get; set; }
        public Rectangle Bounds => new Rectangle(PositionX, PositionY, Width, Height);
    }
}
