using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace BetterHeadsetDescriptions
{
    public record ModMetadata : AbstractModMetadata
    {
    public override string ModGuid { get; init; } = "redlaser42.BetterHeadsetDescriptions";
    public override string Name { get; init; } = "Better Headset Descriptions";
    public override string Author { get; init; } = "redlaser42";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("2.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; }
    public override string License { get; init; } = "MIT";
    }

    public class HeadsetConfig
    {
        public string itemId { get; set; } = string.Empty;
        public int hearing { get; set; }
        public int ambient { get; set; }
    }

    [Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
    public class BetterHeadsetDescriptions(ModHelper modHelper, DatabaseService databaseService, LocaleService localeService)
        : IOnLoad 
    {
        string hearingColor = "#598559";
        string ambientColor = "#f59542";  

        HeadsetConfig[] headsetConfigs = JsonSerializer.Deserialize<HeadsetConfig[]>(File.ReadAllText(Path.Combine(modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "headset-config.json")))!;

        public Task OnLoad()
        {
            var englishLocale = databaseService.GetLocales().Global["en"];

            englishLocale.AddTransformer(localeDB =>
            {
                foreach (var config in headsetConfigs)
                {
                    string key = $"{config.itemId} Description";

                    if (!localeDB!.TryGetValue(key, out var desc))
                        continue;

                    localeDB[key] =
                        desc +
                        $"\n\n <color={hearingColor}>Rated Hearing Distance: {config.hearing} meters</color>\n" +
                        $" <color={ambientColor}>Ambient Noise Canceling: -{config.ambient}db</color>";
                }

                return localeDB;
            });

            return Task.CompletedTask;
        }
    }
}
