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

        public static void Draw(Graphics g, Relation relation, bool showPoints)
        {
            if (relation.Source == null || relation.Target == null)
                return;

            List<PointF> path = GetPath(relation);

            PointF sourcePoint = path[0];
            PointF targetPoint = path[path.Count - 1];

            foreach (Point p  in relation.Points)
            {
                if (showPoints)
                {
                    g.FillEllipse(Brushes.Black, p.X - 4, p.Y - 4, 8, 8);
                }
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
            List<PointF> path = GetPath(relation);

            if (relation.Type != RelationType.Generalization)
            {
                DrawEndLabel(g, relation.SourceMulti, path[0], path[1]);
                DrawEndLabel(g, relation.TargetMulti, path[path.Count - 1], path[path.Count - 2]);
            }

            DrawName(g, path, relation.Name);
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

        private static void DrawEndLabel(Graphics g, string text, PointF end, PointF next)
        {
            float dx = next.X - end.X;
            float dy = next.Y - end.Y;
            float length = MathF.Sqrt(dx * dx + dy * dy);

            if (length == 0)
                return;

            float ux = dx / length;
            float uy = dy / length;

            g.DrawString(text, DefaultFont, Brushes.Black,
                end.X + ux * 20 - uy * 20,
                end.Y + uy * 20 + ux * 20,
                CenterFormat);
        }

        private static void DrawName(Graphics g, List<PointF> path, string name)
        {
            float total = 0;

            for (int i = 0; i < path.Count - 1; i++)
                total += Distance(path[i], path[i + 1]);

            float remaining = total / 2;

            for (int i = 0; i < path.Count - 1; i++)
            {
                PointF a = path[i];
                PointF b = path[i + 1];
                float length = Distance(a, b);

                if (length > 0 && remaining <= length)
                {
                    float t = remaining / length;
                    float ux = (b.X - a.X) / length;
                    float uy = (b.Y - a.Y) / length;

                    g.DrawString(name, DefaultFont, Brushes.Black,
                        a.X + (b.X - a.X) * t - uy * 20,
                        a.Y + (b.Y - a.Y) * t + ux * 20,
                        CenterFormat);
                    return;
                }

                remaining -= length;
            }
        }

        private static float Distance(PointF a, PointF b)
        {
            return MathF.Sqrt((float)(Math.Pow((b.X - a.X), 2) + Math.Pow((b.Y - a.Y), 2)));
        } 
    }
}
