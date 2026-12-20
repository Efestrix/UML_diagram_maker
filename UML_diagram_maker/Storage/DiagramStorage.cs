using System.Text.Json;
using System.Text.Json.Serialization;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.Storage
{
    public static class DiagramStorage
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static void Save(Diagram diagram, string path)
        {
            string json = JsonSerializer.Serialize(diagram, options);
            File.WriteAllText(path, json);
        }

        public static Diagram? Load(string path)
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Diagram>(json, options);
        }
    }
}
