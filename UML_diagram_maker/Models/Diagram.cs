using System.Text.Json.Serialization;

namespace UML_diagram_maker.Models
{
    public class Diagram
    {
        public List<UmlClass> Classes { get; set; } = new List<UmlClass>();
        [JsonIgnore]

        public IEnumerable<IDiagramElement> Elements => this.Classes;
    }
}
