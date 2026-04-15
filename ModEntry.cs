using System.Text.Json;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace StardewValleyMetadataExtractor;

public sealed class ModEntry : Mod
{
    private bool hasExported;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (this.hasExported)
            return;

        this.hasExported = true;

        List<ItemMeta> items = new();

        foreach ((int id, string rawData) in Game1.objectInformation)
        {
            string[] fields = rawData.Split('/');
            string name = fields.Length > 0 ? fields[0] : string.Empty;
            int price = fields.Length > 1 && int.TryParse(fields[1], out int parsedPrice) ? parsedPrice : 0;
            int category = ExtractCategory(fields);

            items.Add(new ItemMeta
            {
                Id = id,
                Name = name,
                Category = category,
                Price = price
            });
        }

        string outputPath = Path.Combine(this.Helper.DirectoryPath, "items.json");

        JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(items, options);
        File.WriteAllText(outputPath, json);

        this.Monitor.Log($"Exported {items.Count} items to '{outputPath}'.", LogLevel.Info);
    }

    private static int ExtractCategory(string[] fields)
    {
        if (fields.Length <= 3)
            return 0;

        string typeField = fields[3];

        if (int.TryParse(typeField, out int directCategory))
            return directCategory;

        string[] typeParts = typeField.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (typeParts.Length >= 2 && int.TryParse(typeParts[1], out int parsedCategory))
            return parsedCategory;

        return 0;
    }
}

public sealed class ItemMeta
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Category { get; set; }
    public int Price { get; set; }
}
