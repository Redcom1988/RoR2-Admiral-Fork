using BepInEx;
using R2API.Utils;
using UnityEngine;
using BepInEx.Configuration;
using R2API;
using System.Reflection;
using Path = System.IO.Path;

namespace ThinkInvisible.Admiral {
    
    [BepInDependency(R2API.R2API.PluginGUID, R2API.R2API.PluginVersion)]
    [BepInDependency("com.rune580.riskofoptions", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin(ModGuid, ModName, ModVer)]
    public class AdmiralPlugin:BaseUnityPlugin {
        public const string ModVer = "3.1.2";
        public const string ModName = "Admiral-fork";
        public const string ModGuid = "com.Redcom1988.AdmiralFork";
        
        internal static BepInEx.Logging.ManualLogSource _logger;
        internal static AssetBundle resources;
        internal static ConfigEntry<bool> debugLogging;

        internal static ConfigFile cfgFile;
        /// <summary>Writes a BepInEx debug log entry if the mod's DebugLogging config entry is enabled.</summary>
        public static void LogDebug(string message) {
            if(debugLogging == null || debugLogging.Value)
                _logger.LogDebug(message);
        }

        FilingDictionary<Module> allModules;

        public void Awake() {
            _logger = Logger;
            cfgFile = new ConfigFile(Path.Combine(Paths.ConfigPath, ModGuid + ".cfg"), true);
            debugLogging = cfgFile.Bind("Debug", "DebugLogging", true, "If true, write [Debug] log entries through BepInEx. BepInEx Logging.Disk LogLevels must allow Debug to see them in LogOutput.log.");
            LogDebug($"Admiral-fork {ModVer} ({ModGuid}) Awake");
            LogDebug($"Config file: {cfgFile.ConfigFilePath}");

            using(var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Admiral.admiral_assets")) {
                resources = AssetBundle.LoadFromStream(stream);
            }

            Module.SetupModuleClass();
            
            allModules = Module.InitModules(new Module.ModInfo {
                displayName = "Admiral-fork",
                longIdentifier = "AdmiralFork",
                shortIdentifier = "ADMF",
                mainConfigFile = cfgFile
            });
            LogDebug($"Initialized {allModules.Count} modules");

            Module.SetupAll_PluginAwake(allModules);
            LogDebug("SetupAll_PluginAwake complete");
        }

        public void Start() {
            LogDebug($"Admiral-fork Start (loadFinished={RoR2.RoR2Application.loadFinished})");
            Module.SetupAll_PluginStart(allModules);
            LogDebug("Admiral-fork Start complete");
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "Used by Unity Engine.")]
        private void Update() {
            if(!RoR2.RoR2Application.loadFinished) return;
            AutoConfigModule.Update();
        }
    }
}