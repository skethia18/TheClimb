namespace ClimbGame.Data;

public class SchemeCardData
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Library { get; set; } = "";
    public string Type { get; set; } = "";
    public int InstallDifficulty { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<string> Beats { get; set; } = new();
    public List<string> StrugglesAgainst { get; set; } = new();
    public List<string> Synergies { get; set; } = new();
    public MasteryThresholds MasteryThresholds { get; set; } = new();
}

public class MasteryThresholds
{
    public int Basic { get; set; }
    public int Consistent { get; set; }
    public int Elite { get; set; }
}

public class SchemeCardCollection
{
    public List<SchemeCardData> Cards { get; set; } = new();
}