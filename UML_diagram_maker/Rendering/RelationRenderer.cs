using System;
using System.Collections.Generic;
using System.Text;
using UML_diagram_maker.DataTypes;

namespace UML_diagram_maker.Rendering
{
    public static class RelationRenderer
    {
        public static void Draw(Graphics g, Relation relation)
        {
            if (relation.Source == null || relation.Target == null)
                return;

            int sourceX = relation.Source.PositionX + relation.Source.Width / 2;
            int sourceY = relation.Source.PositionY + relation.Source.Height / 2;
            int targetX = relation.Target.PositionX + relation.Target.Width / 2;
            int targetY = relation.Target.PositionY + relation.Target.Height / 2;

            Point sourcePoint = new Point(sourceX, sourceY);
            Point targetPoint = new Point(targetX, targetY);

            g.DrawLine(Pens.Black, sourcePoint, targetPoint);
        }
    }
}
