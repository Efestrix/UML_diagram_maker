using System;
using System.Collections.Generic;
using System.Text;
using UML_diagram_maker.DataTypes;

namespace UML_diagram_maker.Interaction
{
    public class PointSelection : Selection
    {
        private Relation _relation;
        private int _index;

        public PointSelection(Relation relation, int index)
        {
            _relation = relation;
            _index = index;
        }

        public override void Move(int x, int y)
        {
            this._relation.Points[this._index] = new Point(x, y);
        }
    }
}
