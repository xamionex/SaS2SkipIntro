using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Timers;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.NET.Common;
using HarmonyLib;

namespace SaS2SkipIntro;

[BepInPlugin(PluginInfo.PluginGuid, PluginInfo.PluginName, PluginInfo.PluginVersion)]
[BepInDependency("amione.SaS2ModOptions", BepInDependency.DependencyFlags.SoftDependency)]
public class SaS2SkipIntro : BasePlugin
{
    internal static SaS2SkipIntro Instance;

    internal static ConfigEntry<bool> Enabled;
    internal static ConfigEntry<bool> SkipMainMenuIntro;

    private FileSystemWatcher _configWatcher;
    private Timer _debounceTimer;

    public override void Load()
    {
        Instance = this;

        Enabled = Config.Bind("General", "Enabled", true,
            "Skip the logo sequence and open the Press Start menu as soon as loading finishes. Takes effect on the next launch.");

        SkipMainMenuIntro = Config.Bind("General", "Skip Main Menu Intro", true,
            "Skip the logo animation when returning to the main menu from in game.");

        StartConfigWatcher();

        var modOptionsType = Type.GetType("SaS2ModOptions.SaS2ModOptions, amione.SaS2ModOptions");
        if (modOptionsType != null)
        {
            TryRegisterModOptions();
            Log.LogInfo("Registered configs with SaS2ModOptions.");
        }
        else
        {
            Log.LogInfo("SaS2ModOptions not present, config file only.");
        }

        HarmonyInstance.PatchAll();
        Log.LogInfo(PluginInfo.PluginName + " v" + PluginInfo.PluginVersion + " loaded.");
    }

    private void StartConfigWatcher()
    {
        var configDirectory = Path.GetDirectoryName(Config.ConfigFilePath);
        var configFileName = Path.GetFileName(Config.ConfigFilePath);
        if (string.IsNullOrEmpty(configDirectory) || string.IsNullOrEmpty(configFileName))
            return;

        _configWatcher = new FileSystemWatcher(configDirectory, configFileName)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
            EnableRaisingEvents = true
        };
        _configWatcher.Changed += OnConfigFileChanged;

        _debounceTimer = new Timer(1000.0) { AutoReset = false };
        _debounceTimer.Elapsed += OnConfigReload;
    }

    private void OnConfigFileChanged(object sender, FileSystemEventArgs e)
    {
        if (_debounceTimer == null)
            return;

        _debounceTimer.Stop();
        _debounceTimer.Start();
    }

    private void OnConfigReload(object sender, ElapsedEventArgs e)
    {
        try
        {
            Config.Reload();
            Log.LogInfo("Configuration reloaded.");
        }
        catch (Exception ex)
        {
            Log.LogError("Configuration reload failed: " + ex);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void TryRegisterModOptions()
    {
        SaS2ModOptions.SaS2ModOptions.RegisterConfig(Enabled, "SkipIntro", "General", "Skip Intro", 1);
        SaS2ModOptions.SaS2ModOptions.RegisterConfig(SkipMainMenuIntro, "SkipIntro", "General", "Skip Main Menu Intro", 2);
    }

    public override bool Unload()
    {
        if (_configWatcher != null)
        {
            _configWatcher.Dispose();
            _configWatcher = null;
        }

        if (_debounceTimer != null)
        {
            _debounceTimer.Dispose();
            _debounceTimer = null;
        }

        HarmonyInstance.UnpatchSelf();
        return true;
    }
}
