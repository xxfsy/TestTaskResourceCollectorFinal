using System.Collections.Generic;

public class GameData
{
    public Dictionary<string, int> CollectedResources { get; private set; } = new Dictionary<string, int>();
    public Dictionary<string, int> ProducedResources { get; private set; } = new Dictionary<string, int>();
}
