using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using UML_diagram_maker.Enums;
using UML_diagram_maker.Models;

namespace UML_diagram_maker.DataTypes
{
    public class Relation
    {
        public Guid SourceId { get; set; }
        public Guid TargetId { get; set; }

        [JsonIgnore]
        public UmlClass? Source { get; set; }
        [JsonIgnore]
        public UmlClass? Target { get; set; }

        public RelationType Type { get; set; }
        public string Name { get; set; } = "";
        public string SourceMulti { get; set; } = "1";
        public string TargetMulti { get; set; } = "1";
        public List<Point> Points { get; set; } = new List<Point>();

        public Relation() { }

        public Relation(UmlClass? source, UmlClass? target, RelationType type)
        {
            Source = source;
            Target = target;
            this.SourceId = source.Id;
            this.TargetId = target.Id;
            Type = type;
        }

        public override string? ToString()
        {
            string name = string.IsNullOrWhiteSpace(Name) ? "" : $" : {Name}";

            return $"{Source?.Name} ({SourceMulti}) -> {Target?.Name} ({TargetMulti})  [{Type}] {name}";
        }
    }
}
