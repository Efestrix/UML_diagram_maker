using System;
using System.Collections.Generic;
using System.Text;
using UML_diagram_maker.Enums;

namespace UML_diagram_maker.DataTypes
{
    public class Method
    {
        public Visibilities Visibility { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public ICollection<string> Parameters { get; set; } = new List<string>();
        public bool IsStatic { get; set; } = false;
        public bool IsAbstract { get; set; } = false;

        public Method(Visibilities visibility, string name, string type, ICollection<string> parameters)
        {
            this.Visibility = visibility;
            this.Name = name;
            this.Type = type;
            this.Parameters = parameters;
        }

        public override string? ToString()
        {
            return $"{this.Visibility.NaZnamenko()} {Name}({string.Join(", ", Parameters)}): {Type}";
        }
    }
}
