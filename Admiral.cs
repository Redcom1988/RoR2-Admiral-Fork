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
        public const string ModVer = "3.1.1";
        public const string ModName = "Admiral-fork";
        public const string ModGuid = "com.Redcom1988.AdmiralFork";
        
        internal static BepInEx.Logging.ManualLogSource _logger;
        internal static AssetBundle resources;

        internal static ConfigFile cfgFile;

        FilingDictionary<Module> allModules;

        public void Awake() {
            _logger = Logger;
            _logger.LogDebug($"Admiral-fork {ModVer} ({ModGuid}) Awake");
            cfgFile = new ConfigFile(Path.Combine(Paths.ConfigPath, ModGuid + ".cfg"), true);
            _logger.LogDebug($"Config file: {cfgFile.ConfigFilePath}");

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
            _logger.LogDebug($"Initialized {allModules.Count} modules");

            Module.SetupAll_PluginAwake(allModules);
            _logger.LogDebug("SetupAll_PluginAwake complete");
        }

        public void Start() {
            _logger.LogDebug($"Admiral-fork Start (loadFinished={RoR2.RoR2Application.loadFinished})");
            Module.SetupAll_PluginStart(allModules);
            _logger.LogDebug("Admiral-fork Start complete");
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "Used by Unity Engine.")]
        private void Update() {
            if(!RoR2.RoR2Application.loadFinished) return;
            AutoConfigModule.Update();
        }
    }
}