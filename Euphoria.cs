using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using SPTarkov.Server.Core.Models.Common;
using WTTServerCommonLib.Models;
using Path = System.IO.Path;

namespace DragonDen_Euphoria;
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "net.drexira.euphoria";
    public string Name { get; init; } = "DragonDen-Euphoria";
    public string Author { get; init; } = "Drexira";
    public List<string>? Contributors { get; init; } = [];
    public SemanticVersioning.Version Version { get; init; } = new("2.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1");
    
    public List<string>? Incompatibilities { get; init; } = [];
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new SemanticVersioning.Range("^3.0.8") }
    };
    public string? Url { get; init; } = "https://forge.sp-tarkov.com/mod/2330/dragon-den-euphoria";
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class Euphoria(WTTServerCommonLib.WTTServerCommonLib wtt, TraderConfig traderConfig, RagfairConfig ragfairConfig,
    ModHelper helper, AddCustomTraderHelper addCustomTraderHelper, ImageRouter imageRouter, TimeUtil timeUtil) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var pathToMod = helper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var traderImagePath = Path.Combine(pathToMod, "db/res/Euphoria.png");
        var traderBase = helper.GetJsonDataFromFile<TraderBase>(pathToMod, "db/base.json")
            ?? throw new InvalidOperationException("DragonDen-Euphoria: could not load db/base.json");
        
        string itemConfigsDirectory = Path.Combine("db", "Items");
        string hideoutRecipesDirectory = Path.Combine("db", "HideoutRecipes");
        string questsDirectory = Path.Combine("db", "Quests");
        string questZonesDirectory = Path.Combine("db", "QuestZones");
        //string lootSpawnDirectory = Path.Combine("db", "LootSpawns");
        string lootSpawnQuestsDirectory = Path.Combine("db", "LootSpawnsQuests");
        
        imageRouter.AddRoute(traderBase.Avatar!.Replace(".png", ""), traderImagePath);
        addCustomTraderHelper.SetTraderUpdateTime(traderConfig, traderBase, timeUtil.GetHoursAsSeconds(1), timeUtil.GetHoursAsSeconds(2));
        ragfairConfig.Traders.TryAdd(traderBase.Id, true);
        addCustomTraderHelper.AddTraderWithEmptyAssortToDb(traderBase);
        addCustomTraderHelper.AddTraderToLocales(traderBase, "Euphoria", "Has a tidy shack called the Dragon Den. Reliable equipment, fair barters, and a little cute on the side.");
        var assort = helper.GetJsonDataFromFile<TraderAssort>(pathToMod, "db/assort.json");
        addCustomTraderHelper.OverwriteTraderAssort(traderBase.Id, assort);
        
        // Registering the actual custom stuff
        TraderIds.Add("euphoria", "68b96623ca01bc95211d3de9");
        await wtt.CustomItemServiceExtended.CreateCustomItems(assembly, itemConfigsDirectory);
        await wtt.CustomHideoutRecipeService.CreateHideoutRecipes(assembly, hideoutRecipesDirectory);
        await wtt.CustomQuestService.CreateCustomQuests(assembly, questsDirectory);
        await wtt.CustomQuestZoneService.CreateCustomQuestZones(assembly, questZonesDirectory);
        //await wtt.CustomLootspawnService.CreateCustomLootSpawns(assembly, lootSpawnDirectory);
        await wtt.CustomLootspawnService.CreateCustomLootSpawns(assembly, lootSpawnQuestsDirectory);
        
        await Task.CompletedTask;
    }
}