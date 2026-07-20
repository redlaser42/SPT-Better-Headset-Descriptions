using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Spt.Mod;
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
    public override SemanticVersioning.Version Version { get; init; } = new("3.0.0");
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
        public string additionalDetails { get; set; } = string.Empty;
    }

    [Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 3)]
    public class BetterHeadsetDescriptions(ModHelper modHelper, DatabaseService databaseService, LocaleService localeService,ISptLogger<BetterHeadsetDescriptions> logger,ServerLocalisationService serverLocalisationService)
        : IOnLoad 
    {
        public Task OnLoad()
        {
            HeadsetConfig[] headsetConfigs = JsonSerializer.Deserialize<HeadsetConfig[]>(File.ReadAllText(Path.Combine(modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "headset-config.json")))!;
            
            var locale = localeService.GetLocaleDb("en");

            if (databaseService.GetLocales().Global.TryGetValue("en", out var lazyloadedValue))

                lazyloadedValue.AddTransformer(lazyloadedLocaleData =>
                {
                    foreach (var config in headsetConfigs)
                    {
                        var key = config.itemId + " Description";

                        if (locale.TryGetValue(key, out var desc))
                        {
                            lazyloadedLocaleData[key] = desc + "\n\n" + config.additionalDetails;
                        }
                    }
                    return lazyloadedLocaleData;
                });
            return Task.CompletedTask;
        }
    }
}
