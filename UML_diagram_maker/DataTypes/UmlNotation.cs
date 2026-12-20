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

        public static Visibilities IndexToVisibility(int index)
        {
            return index switch
            {
                0 => Visibilities.Public,
                1 => Visibilities.Internal,
                2 => Visibilities.Private,
                3 => Visibilities.Protected,
                _ => Visibilities.Public
            };
        }

        public static int VisibilityToIndex(Visibilities visibility)
        {
            return visibility switch
            {
                Visibilities.Public => 0,
                Visibilities.Internal => 1,
                Visibilities.Private => 2,
                Visibilities.Protected => 3,
                _ => 0
            };
        }
    }
}
