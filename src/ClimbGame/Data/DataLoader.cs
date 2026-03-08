using System.Text.Json;

namespace ClimbGame.Data;

public class DataLoader
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string _dataPath;

    // Master registries — everything loaded lives here
    public Dictionary<string, SchemeCardData> SchemeCards { get; } = new();

    public DataLoader(string dataPath)
    {
        _dataPath = dataPath;
    }

    public void LoadAll()
    {
        LoadSchemeCards();
        // Future: LoadCoaches(), LoadEvents(), LoadSchools() etc.
        Console.WriteLine($"[DataLoader] Loaded {SchemeCards.Count} scheme cards.");
    }

    private void LoadSchemeCards()
    {
        string schemesPath = Path.Combine(_dataPath, "schemes");
        if (!Directory.Exists(schemesPath))
        {
            Console.WriteLine($"[DataLoader] Warning: schemes folder not found at {schemesPath}");
            return;
        }

        foreach (var file in Directory.GetFiles(schemesPath, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(file);
                var collection = JsonSerializer.Deserialize<SchemeCardCollection>(json, _options);
                if (collection?.Cards == null) continue;

                foreach (var card in collection.Cards)
                {
                    SchemeCards[card.Id] = card;
                    Console.WriteLine($"[DataLoader] Loaded card: {card.Name} ({card.Library})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DataLoader] Error loading {file}: {ex.Message}");
            }
        }
    }
}