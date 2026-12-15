using System;
using System.Collections.Generic;
using System.Text;
using UML_diagram_maker.Enums;

namespace UML_diagram_maker.DataTypes
{
    public class Attribute
    {
        public Visibilities Visibility { get; set; }
        public string Name { get; set; }
        public string DataType { get; set; }
    }
}
