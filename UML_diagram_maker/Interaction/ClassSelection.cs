using System;
using System.Collections.Generic;
using System.Text;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Interaction
{
    public abstract class ClassSelection : Selection
    {
        protected UmlClass _umlClass;
        protected int _relativeX;
        protected int _relativeY;

        public ClassSelection(UmlClass umlClass, int rx, int ry)
        {
            this._umlClass = umlClass;
            this._relativeX = rx;
            this._relativeY = ry;
        }
    }
}
