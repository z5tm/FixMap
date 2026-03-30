using System;
using HarmonyLib;
using LabApi.Features;
using LabApi.Features.Console;

namespace FixMap
{
    public sealed class Plugin : LabApi.Loader.Features.Plugins.Plugin
    {
        public override void Enable()
        {
            Harmony = new Harmony("com.mapfix.main");
            Harmony.DEBUG = true;
            Harmony.PatchAll();
            Logger.Debug("Enabled FixMap");
        }

        public override void Disable()
        {
            Harmony?.UnpatchAll();
            Logger.Debug("Disabled FixMap");
        }

        public override string Name => "FixMap";
        public override string Description => "Temporary map fix";
        public override string Author => "z5tm";
        public override Version Version { get; } = Version.Parse("1.0.0");
        public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);
        
        public static Harmony? Harmony;
    }
}