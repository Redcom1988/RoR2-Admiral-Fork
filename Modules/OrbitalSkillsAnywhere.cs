using RoR2;
using R2API.Utils;
using MonoMod.RuntimeDetour;
using RoR2.Skills;

namespace ThinkInvisible.Admiral {
    public class OrbitalSkillsAnywhere : Module<OrbitalSkillsAnywhere> {
        [AutoConfigRoOString()]
        [AutoConfig("Comma-separated list of scene names (baseSceneName) where orbital skills cannot be used. Leave empty to allow them everywhere.",
            AutoConfigFlags.None)]
        public string blockedScenes { get; private set; } = "bazaar";

        Hook CUOSHook;
        public override void SetupBehavior() {
            base.SetupBehavior();
            var origCUOSGet = typeof(CaptainOrbitalSkillDef).GetMethodCached("get_isAvailable");
            var newCUOSGet = typeof(OrbitalSkillsAnywhere).GetMethodCached(nameof(Hook_Get_IsAvailable));
            CUOSHook = new Hook(origCUOSGet, newCUOSGet, new HookConfig{ManualApply=true});
        }

        public override string enabledConfigDescription => "Allows orbital skills to be used anywhere except Bazaar.";

        public override void Install() {
            base.Install();
            CUOSHook.Apply();
        }

        public override void Uninstall() {
            base.Uninstall();
            CUOSHook.Undo();
        }
        
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Code Quality", "IDE0060:Remove unused parameters", Justification = "Used by MonoMod.RuntimeDetour")]
        private static bool Hook_Get_IsAvailable(CaptainOrbitalSkillDef self) {
            var blocked = OrbitalSkillsAnywhere.instance.blockedScenes;
            if(string.IsNullOrWhiteSpace(blocked)) return true;
            var currentScene = SceneCatalog.mostRecentSceneDef.baseSceneName;
            foreach(var sceneName in blocked.Split(',')) {
                if(sceneName.Trim() == currentScene) return false;
            }
            return true;
        }
    }
}
