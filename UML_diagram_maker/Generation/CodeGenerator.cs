using System.Text;
using UML_diagram_maker.DataTypes;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Generation
{
    public static class CodeGenerator
    {
        public static string GenerateAttribute(DataTypes.Attribute a)
        {
            string visibility = a.Visibility.ToKeyword();
            string staticText = a.IsStatic ? "static " : "";


            if (a.Visibility == Visibilities.Private)
            {
                string readonlyText = a.IsReadOnly ? "readonly " : "";
                string fieldName = a.Name.StartsWith('_') ? a.Name : "_" + a.Name;

                return $"{visibility} {staticText}{readonlyText}{a.DataType} {fieldName};";
            }

            string accessors = a.IsReadOnly ? "{ get; }" : "{ get; set; }";

            return $"{visibility} {staticText}{a.DataType} {a.Name} {accessors}";
        }

        public static string GenerateMethod(Method m, bool isInterface)
        {
            string visibility = m.Visibility.ToKeyword();
            string staticText = m.IsStatic ? "static " : "";
            string abstractText = m.IsAbstract && !isInterface ? "abstract " : "";
            string header = $"{visibility} {staticText}{abstractText}{m.Type} {m.Name}({m.ParametersText})";

            if (isInterface || m.IsAbstract)
                return header + ";";
            

            if (m.Type == "void")
                return header + "{ }";

            return header + "{ throw new NotImplementedException(); }";
        }

        public static string GenerateClass(Class c)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"{c.Visibility.ToKeyword()} {c.Definition.ToKeyword()} {c.Name}");
            sb.AppendLine("{");

            if (c.Definition == Definitions.Enum)
            {
                foreach (DataTypes.Attribute a in c.Attributes)
                    sb.AppendLine($"    {a.Name},");
            }
            else
            {
                bool isInterface = c.Definition == Definitions.Interface;

                foreach (DataTypes.Attribute a in c.Attributes)
                {
                    sb.AppendLine("    " + GenerateAttribute(a));
                }

                if (c.Attributes.Count > 0 && c.Methods.Count > 0)
                    sb.AppendLine();

                foreach (Method m in c.Methods)
                {
                    sb.AppendLine("    " + GenerateMethod(m, isInterface));
                }
            }

            sb.AppendLine("}");

            return sb.ToString();
        }

        public static string GenerateDiagram(Diagram diagram)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("using System;");
            sb.AppendLine("using System.Collections.Generic;");

            sb.AppendLine();

            foreach (UmlClass c in diagram.Classes)
                sb.AppendLine(GenerateClass(c));

            return sb.ToString();
        }
    }
}
