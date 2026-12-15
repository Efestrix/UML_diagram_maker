namespace UML_diagram_maker.Models
{
    public class Diagram
    {
        public List<UmlClass> Classes { get; set; } = new List<UmlClass>();

        public IEnumerable<IDiagramElement> Elements => this.Classes;
    }
}
