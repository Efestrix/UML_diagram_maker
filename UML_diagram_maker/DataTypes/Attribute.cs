using UML_diagram_maker.Enums;

namespace UML_diagram_maker.DataTypes
{
    public class Attribute
    {
        public Visibilities Visibility { get; set; }
        public string Name { get; set; }
        public string DataType { get; set; }

        public Attribute(Visibilities visibility, string name, string dataType)
        {
            this.Visibility = visibility;
            this.Name = name;
            this.DataType = dataType;
        }

        public override string? ToString()
        {
            return $"{this.Visibility.NaZnamenko()} {Name}: {DataType}";
        }
    }
}
