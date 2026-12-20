using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Rendering
{
    public static class UmlClassRenderer
    {
        private const int Padding = 4;

        private static readonly Font DefaultFont = new Font("Arial", 10);
        private static readonly Font ItalicFont = new Font("Arial", 10, FontStyle.Italic);
        private static readonly Font BoldFont = new Font("Arial", 10, FontStyle.Bold);
        private static readonly Font UnderlineFont = new Font("Arial", 10, FontStyle.Underline);
        private static readonly Font UnderlineItalicFont = new Font("Arial", 10, FontStyle.Underline | FontStyle.Italic);
        private static readonly StringFormat CenterFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        private static readonly StringFormat LineFormat = new StringFormat
        {
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        public static void Draw(Graphics g, UmlClass umlClass)
        {
            g.TranslateTransform(umlClass.PositionX, umlClass.PositionY);
            
            g.SetClip(new Rectangle(0, 0, umlClass.Width, umlClass.Height));

            DrawBackground(g, umlClass);
            int y = DrawHeader(g, umlClass);
            y = DrawSection(g, umlClass.Attributes, y, umlClass.Width);
            DrawSection(g, umlClass.Methods, y, umlClass.Width);

            g.ResetClip();

            DrawBorder(g, umlClass);
            DrawResizeHandle(g, umlClass);

            g.ResetTransform();
        }

        private static void DrawBackground(Graphics g, UmlClass umlClass)
        {
            using Brush brush = new SolidBrush(umlClass.Color);
            g.FillRectangle(brush, 0, 0, umlClass.Width, umlClass.Height);
        }

        private static int DrawHeader(Graphics g, UmlClass umlClass)
        {
            int y = Padding;

            string stereotype = umlClass.Definition.NaZnamenko();

            if (stereotype != "")
            {
                if (umlClass.Definition == Definitions.Abstract)
                {
                    RectangleF area = new RectangleF(0, y, umlClass.Width, ItalicFont.Height);
                    g.DrawString(stereotype, ItalicFont, Brushes.Black, area, CenterFormat);
                    y += ItalicFont.Height + Padding;
                }
                else
                {
                    RectangleF area = new RectangleF(0, y, umlClass.Width, BoldFont.Height);
                    g.DrawString(stereotype, BoldFont, Brushes.Black, area, CenterFormat);
                    y += BoldFont.Height + Padding;
                }
            }

            RectangleF nameArea = new RectangleF(0, y, umlClass.Width, DefaultFont.Height);
            g.DrawString(umlClass.Name, DefaultFont, Brushes.Black, nameArea, CenterFormat);  

            return y + DefaultFont.Height + Padding;
        }

        private static int DrawSection(Graphics g, IEnumerable<object> lines, int y, int width)
        {
            g.DrawLine(Pens.Black, 0, y, width, y);
            y += Padding;

            foreach (object line in lines)
            {
                Font font = GetLineFont(line);
                RectangleF area = new RectangleF(Padding, y, width - 2 * Padding, font.Height);
                g.DrawString(line.ToString(), font, Brushes.Black, area, LineFormat);
                y += font.Height + Padding;
            }

            return y + Padding;
        }

        private static void DrawBorder(Graphics g, UmlClass umlClass)
        {
            if (umlClass.IsSelected)
            {
                using Pen pen = new Pen(Color.DodgerBlue, 3);
                g.DrawRectangle(pen, 0, 0, umlClass.Width, umlClass.Height);
            }
            else
            {
                g.DrawRectangle(Pens.Black, 0, 0, umlClass.Width, umlClass.Height);
            }
        }

        private static void DrawResizeHandle(Graphics g, UmlClass umlClass)
        {
            int size = UmlClass.ResizeHandleSize;
            g.FillRectangle(Brushes.Black, umlClass.Width - size, umlClass.Height - size, size, size);

        }

        private static Font GetLineFont(object line)
        {
            return line switch
            {
                DataTypes.Attribute a when a.IsStatic => UnderlineFont,
                Method m when m.IsAbstract && m.IsStatic => UnderlineItalicFont,
                Method m when m.IsStatic => UnderlineFont,
                Method m when m.IsAbstract => ItalicFont,
                _ => DefaultFont
            };
        }
    }
}
