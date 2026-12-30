using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Rendering
{
    public static class RelationRenderer
    {
        private static readonly Font DefaultFont = new Font("Arial", 10);
        private static readonly StringFormat CenterFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public static void Draw(Graphics g, Relation relation)
        {
            if (relation.Source == null || relation.Target == null)
                return;

            List<PointF> path = GetPath(relation);

            PointF sourcePoint = path[0];
            PointF targetPoint = path[path.Count - 1];

            foreach (Point p  in relation.Points)
            {
                g.FillEllipse(Brushes.Black, p.X - 4, p.Y - 4, 8, 8);
            }
            

            g.DrawLines(Pens.Black, path.ToArray());
            DrawMarker(g, path[path.Count - 2], targetPoint, relation.Type);
            DrawLabels(g, sourcePoint, targetPoint, relation);
        }

        private static PointF GetEdgePoint(UmlClass from, PointF to)
        {
            float centerX = from.PositionX + from.Width / 2F;
            float centerY = from.PositionY + from.Height / 2F;
            float dx = to.X -centerX;
            float dy = to.Y - centerY;

            if (dx == 0 && dy == 0)
                return new PointF(centerX, centerY);

            float scale = Math.Min(from.Width / 2F / Math.Abs(dx),
                                   from.Height / 2F / Math.Abs(dy));

            return new PointF(centerX + dx * scale, centerY + dy * scale);
        }

        private static void DrawMarker(Graphics g, PointF source, PointF tip, RelationType type)
        {
            const float L = 14;
            const float W = 7;

            float dx = source.X - tip.X;
            float dy = source.Y - tip.Y;
            
            float length = MathF.Sqrt(dx * dx + dy * dy);

            if (length == 0)
                return;

            // po čáře, od špičky k Source
            float ux = dx / length;
            float uy = dy / length;

            // do strany
            float px = -uy;
            float py = ux;

            PointF X = new PointF(tip.X, tip.Y);
            PointF B = new PointF(tip.X + ux * L, tip.Y + uy * L);
            PointF A = new PointF(B.X + px * W, B.Y + py * W);
            PointF C = new PointF(B.X - px * W, B.Y - py * W);
            PointF D = new PointF(tip.X + ux * 2 * L, tip.Y + uy * 2 * L);

            PointF[] triangle = { tip, A, C };
            PointF[] diamond = { tip, A, D, C };

            switch (type)
            {
                case RelationType.DirectedAssociation:
                    g.DrawLine(Pens.Black, A, X);
                    g.DrawLine(Pens.Black, C, X);
                    break;

                case RelationType.Generalization:
                    g.FillPolygon(Brushes.White, triangle);
                    g.DrawPolygon(Pens.Black, triangle);
                    break;

                case RelationType.Aggregation:
                    g.FillPolygon(Brushes.White, diamond);
                    g.DrawPolygon(Pens.Black, diamond);
                    break;

                case RelationType.Composition:
                    g.FillPolygon(Brushes.Black, diamond);
                    break;
                    
            }
        }
        private static void DrawLabels(Graphics g, PointF source, PointF target, Relation relation)
        {
            float dx = source.X - target.X; 
            float dy = source.Y - target.Y;
            float length = MathF.Sqrt(dx * dx + dy * dy);

            if (length == 0)
                return;

            float ux = dx / length;
            float uy = dy / length;
            float px = -uy;
            float py = ux;

            if (relation.Type != RelationType.Generalization)
            {
                g.DrawString(relation.SourceMulti, DefaultFont, Brushes.Black,
                source.X - ux * 20 + px * 20,
                source.Y - uy * 20 + py * 20,
                CenterFormat);

                g.DrawString(relation.TargetMulti, DefaultFont, Brushes.Black,
                    target.X + ux * 20 + px * 20,
                    target.Y + uy * 20 + py * 20,
                    CenterFormat);
            }

            g.DrawString(relation.Name, DefaultFont, Brushes.Black,
                (source.X + target.X) / 2 + px * 20,
                (source.Y + target.Y) / 2 + py * 20,
                CenterFormat);
        }

        private static PointF GetCenter(UmlClass c)
        {
            return new PointF(c.PositionX + c.Width / 2F, c.PositionY + c.Height / 2F);
        }

        public static List<PointF> GetPath(Relation r)
        {
            if (r.Source == null || r.Target == null)
                throw new ArgumentNullException(nameof(r));

            List<Point> points = r.Points;

            PointF sourceAim = points.Count > 0 ? points[0] : GetCenter(r.Target);
            PointF targetAim = points.Count > 0 ? points[points.Count - 1] : GetCenter(r.Source);

            PointF sourcePoint = GetEdgePoint(r.Source, sourceAim);
            PointF targetPoint = GetEdgePoint(r.Target, targetAim);

            List<PointF> path = new List<PointF>();

            // přidávání pointů

            path.Add(sourcePoint);

            foreach (Point p in points)
            {
                path.Add(p);
            }

            path.Add(targetPoint);

            return path;
        }
    }
}
