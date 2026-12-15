namespace UML_diagram_maker.Models
{
    public interface IDiagramElement
    {
        bool IsSelected { get; set; }
        bool Contains(int x, int y);
        void Draw(Graphics g);
    }
}
