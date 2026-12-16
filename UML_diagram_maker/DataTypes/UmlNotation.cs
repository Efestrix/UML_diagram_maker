using UML_diagram_maker.Enums;

namespace UML_diagram_maker.DataTypes
{
    public static class UmlNotation
    {
        public static string NaZnamenko(this Definitions? definition)
        {
            return definition switch
            {
                Definitions.Interface => "<<interface>>",
                Definitions.Abstract => "<<abstract>>",
                Definitions.Enum => "<<enum>>",
                _ => ""
            };
        }


        public static string NaZnamenko(this Visibilities visibility)
        {
            return visibility switch
            {
                Visibilities.Public => "+",
                Visibilities.Private => "-",
                Visibilities.Protected => "#",
                Visibilities.Internal => "~",
                _ => "?"
            };
        }
    }
}
