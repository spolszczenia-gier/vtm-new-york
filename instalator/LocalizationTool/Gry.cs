// Gry obslugiwane przez instalator trylogii Vampire: The Masquerade - New York.
//
// Kazda gra dostaje WLASNY plik exe: przy kompilacji podaje sie -p:Gra=coteries|shadows|reckoning
// (stala GRA_COTERIES itd.) i instalator zna tylko te jedna gre. Bez parametru (praca autora)
// obsluguje wszystkie trzy.
using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;

static class Gry
{
    public static readonly GameDef Coteries = new(
        "coteries",
        "Vampire: The Masquerade - Coteries of New York",
        "VtM Coteries of New York_Data",
        "VtM Coteries of New York.exe",
        "1096410",
        new[] { "Vampire The Masquerade - Coteries of New York", "Vampire The Masquerade Coteries of New York", "VtM Coteries of New York", "Coteries of New York" },
        new[] { "Coteries of New York" },
        "coteries",
        new[]
        {
            @"VtM Coteries of New York_Data\Managed\Assembly-CSharp.dll",
            @"VtM Coteries of New York_Data\Managed\Assembly-CSharp-firstpass.dll",
            @"VtM Coteries of New York_Data\sharedassets0.assets",
            @"VtM Coteries of New York_Data\sharedassets1.assets",
            @"VtM Coteries of New York_Data\sharedassets2.assets",
            @"VtM Coteries of New York_Data\sharedassets3.assets",
            @"VtM Coteries of New York_Data\sharedassets6.assets",
            @"VtM Coteries of New York_Data\level6",
        },
        Array.Empty<string>())
    {
        EngineCommand = "setup-coteries-native-pl",
        Verify = root => VerifyPolishOption("VtM Coteries of New York_Data", root),
    };

    public static readonly GameDef Shadows = new(
        "shadows",
        "Vampire: The Masquerade - Shadows of New York",
        "VtM Shadows of New York_Data",
        "VtM Shadows of New York.exe",
        "1279630",
        new[] { "Vampire The Masquerade - Shadows of New York", "Vampire The Masquerade Shadows of New York", "VtM Shadows of New York", "Shadows of New York" },
        new[] { "Shadows of New York" },
        "shadows",
        new[]
        {
            @"VtM Shadows of New York_Data\Managed\Assembly-CSharp.dll",
            @"VtM Shadows of New York_Data\Managed\Assembly-CSharp-firstpass.dll",
            @"VtM Shadows of New York_Data\sharedassets0.assets",
            @"VtM Shadows of New York_Data\sharedassets1.assets",
            @"VtM Shadows of New York_Data\sharedassets3.assets",
            @"VtM Shadows of New York_Data\sharedassets6.assets",
            @"VtM Shadows of New York_Data\level3",
        },
        Array.Empty<string>())
    {
        EngineCommand = "setup-shadows-native-pl",
        Verify = root => VerifyPolishOption("VtM Shadows of New York_Data", root),
    };

    public static readonly GameDef Reckoning = new(
        "reckoning",
        "Vampire: The Masquerade - Reckoning of New York",
        "VtM Reckoning of New York_Data",
        "VtM Reckoning of New York.exe",
        "2658720",
        new[] { "Vampire The Masquerade - Reckoning of New York", "Vampire The Masquerade Reckoning of New York", "VtM Reckoning of New York", "Reckoning of New York" },
        new[] { "Reckoning of New York" },
        "reckoning_of_new_york",
        new[] { @"VtM Reckoning of New York_Data\StreamingAssets\aa\catalog.json" },
        new[]
        {
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\lifetimesystems_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\ui_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\mainmenusystems_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\gameplaysystems_assets_all_*.bundle",
        })
    {
        EngineCommand = "setup-reckoning-native-pl",
        Verify = ReckoningRuntime.Verify,
        Runtime = new ReckoningRuntime(),
        AfterInstallNotes = new[]
        {
            "Pierwsze uruchomienie po instalacji trwa dluzej (do ok. minuty",
            "na czarnym ekranie) - to jednorazowe, kolejne starty sa normalne.",
        },
    };

#if GRA_COTERIES
    public static readonly GameDef[] Wszystkie = { Coteries };
#elif GRA_SHADOWS
    public static readonly GameDef[] Wszystkie = { Shadows };
#elif GRA_RECKONING
    public static readonly GameDef[] Wszystkie = { Reckoning };
#else
    public static readonly GameDef[] Wszystkie = { Coteries, Shadows, Reckoning };
#endif

    // Coteries/Shadows: opcja "Polski" jest wstrzykiwana do kodu gry jako napis.
    static string? VerifyPolishOption(string dataDir, string root)
    {
        var asm = Path.Combine(root, dataDir, "Managed", "Assembly-CSharp.dll");
        if (!File.Exists(asm)) return "brak Assembly-CSharp.dll";
        if (File.ReadAllBytes(asm).AsSpan().IndexOf(Encoding.Unicode.GetBytes("Polski")) < 0)
            return "w kodzie gry nie ma opcji jezyka \"Polski\"";
        return null;
    }
}

// Reckoning: BepInEx + plugin + slownik obok plikow gry.
sealed class ReckoningRuntime : IGameRuntime
{
    static readonly string[] PluginFiles = { @"BepInEx\plugins\ReckoningPlPlugin.dll", @"BepInEx\plugins\reckoning_pl.txt" };

    public static string? Verify(string root)
    {
        var dll = Path.Combine(root, PluginFiles[0]);
        var dict = Path.Combine(root, PluginFiles[1]);
        if (!File.Exists(dll)) return "brak pluginu BepInEx\\plugins\\ReckoningPlPlugin.dll";
        if (!File.Exists(dict) || new FileInfo(dict).Length < 100_000) return "slownik reckoning_pl.txt nie powstal albo jest pusty";
        if (!File.Exists(Path.Combine(root, "winhttp.dll"))) return "brak winhttp.dll (BepInEx nie zostal rozpakowany)";
        return null;
    }

    // Bez slotu PL w bundlu plugin zawiesilby gre na ekranie ladowania. Na czas instalacji
    // plugin znika; silnik wgra go z powrotem po przygotowaniu bundla.
    public void BeforeRestore(string root)
    {
        foreach (var rel in PluginFiles)
            PlayerInstaller.DeleteQuietly(Path.Combine(root, rel));
    }

    public bool IsPresent(string root) => PluginFiles.Any(r => File.Exists(Path.Combine(root, r)));

    public JsonObject CaptureState(string root, JsonObject? previous) => new()
    {
        ["bepinexOdNas"] = !Directory.Exists(Path.Combine(root, "BepInEx", "core")) || (previous?["bepinexOdNas"]?.GetValue<bool>() ?? false),
        ["steamAppIdOdNas"] = !File.Exists(Path.Combine(root, "steam_appid.txt")) || (previous?["steamAppIdOdNas"]?.GetValue<bool>() ?? false),
    };

    public void Remove(string root, JsonObject? manifest, bool uninstall)
    {
        foreach (var rel in PluginFiles)
            PlayerInstaller.DeleteQuietly(Path.Combine(root, rel));

        // Bez dziennika (instalacja starszym instalatorem) zakladamy, ze BepInEx jest nasz.
        var removeBepInEx = manifest?["bepinexOdNas"]?.GetValue<bool>() ?? true;
        var removeAppId = uninstall && (manifest?["steamAppIdOdNas"]?.GetValue<bool>() ?? true);

        var pluginsDir = Path.Combine(root, "BepInEx", "plugins");
        var otherPlugins = Directory.Exists(pluginsDir) && Directory.EnumerateFiles(pluginsDir, "*.dll", SearchOption.AllDirectories).Any();
        if (removeBepInEx && !otherPlugins)
        {
            // Usuwamy dokladnie to, co przywiozla paczka BepInEx - nic wiecej z katalogu gry.
            foreach (var name in BepInExTopLevelEntries())
            {
                var p = Path.Combine(root, name);
                if (Directory.Exists(p))
                {
                    try { Directory.Delete(p, true); }
                    catch (Exception ex) { PlayerInstaller.Err($"  Nie udalo sie usunac {name}: {ex.Message}"); }
                }
                else PlayerInstaller.DeleteQuietly(p);
            }
            PlayerInstaller.Say("  Usunieto BepInEx.");
        }
        else if (otherPlugins)
        {
            PlayerInstaller.Say("  BepInEx zostaje - sa w nim inne mody.");
        }

        if (removeAppId)
        {
            var appId = Path.Combine(root, "steam_appid.txt");
            if (File.Exists(appId) && File.ReadAllText(appId).Trim() == Gry.Reckoning.SteamAppId)
                PlayerInstaller.DeleteQuietly(appId);
        }
    }

    static IEnumerable<string> BepInExTopLevelEntries()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "BepInEx", "winhttp.dll", "doorstop_config.ini", ".doorstop_version", "dotnet" };
        var zip = PlayerInstaller.FindResource("plugin", "BepInEx_IL2CPP.zip");
        if (zip != null)
        {
            try
            {
                using var z = ZipFile.OpenRead(zip);
                names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "BepInEx" };
                foreach (var e in z.Entries)
                {
                    var first = e.FullName.Replace('\\', '/').Split('/')[0];
                    if (first.Length > 0) names.Add(first);
                }
            }
            catch { }
        }
        // changelog.txt nalezy do samej gry (Reckoning ma swoj) - nigdy go nie ruszamy.
        names.Remove("changelog.txt");
        return names;
    }
}
