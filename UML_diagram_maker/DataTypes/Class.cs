using UML_diagram_maker.Enums;

namespace UML_diagram_maker.DataTypes
{
    public class Class
    {
        // <<typ třídy>>
        // Název
        // atributy => modifikator pristupu Nazev: typ {static}/{readOnly}
        // metody => modifikator pristupu Nazev(parametry): typ {static}

        public Guid Id { get; set; } = Guid.NewGuid();
        public Definitions? Definition { get; set; }
        public string Name { get; set; }
        public ICollection<Attribute> Attributes { get; set; } = new List<Attribute>();
        public ICollection<Method> Methods { get; set; } = new List<Method>();
        public Visibilities Visibility { get; set; } = Visibilities.Public;

        public Class(Definitions? definition, string name, ICollection<Attribute> attributes, ICollection<Method> methods)
        {
            Definition = definition;
            Name = name;
            Attributes = attributes;
            Methods = methods;
        }

        public override string? ToString()
        {
            return $"{this.Definition.NaZnamenko()} {this.Name}";
        }
    }
}
