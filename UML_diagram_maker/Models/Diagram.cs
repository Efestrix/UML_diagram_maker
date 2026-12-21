using System.Text.Json.Serialization;
using UML_diagram_maker.DataTypes;

namespace UML_diagram_maker.Models
{
    public class Diagram
    {
        public List<UmlClass> Classes { get; set; } = new List<UmlClass>();
        [JsonIgnore]

        public IEnumerable<IDiagramElement> Elements => this.Classes;

        public List<Relation> Relations { get; set; } = new List<Relation>();
    }
}
