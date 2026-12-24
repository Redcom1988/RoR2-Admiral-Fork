using R2API;
using RoR2;

namespace ThinkInvisible.Admiral {
    public class ShotgunRebalance : Module<ShotgunRebalance> {
        [AutoConfigRoOIntSlider("{0:N0}", 1, 30)]
        [AutoConfig("Pellet count for Vulcan Shotgun.",
            AutoConfigFlags.None, 1, int.MaxValue)]
        [AutoConfigUpdateActions(AutoConfigUpdateActionTypes.InvalidateLanguage)]
        public int pelletCount {get; private set;} = 6;

        [AutoConfigRoOSlider("{0:P0}", 0f, 10f)]
        [AutoConfig("Damage multiplier for Vulcan Shotgun pellets (1 = vanilla 120% per pellet).",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        [AutoConfigUpdateActions(AutoConfigUpdateActionTypes.InvalidateLanguage)]
        public float damageMultiplier {get; private set;} = 1f;

        [AutoConfigRoOSlider("{0:P0}", 0f, 10f)]
        [AutoConfig("Spread multiplier for Vulcan Shotgun pellets (1 = vanilla spread).",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float spreadMultiplier {get; private set;} = 1f;

        [AutoConfigRoOCheckbox()]
        [AutoConfig("If true, Vulcan Shotgun pellets have no damage falloff.",
            AutoConfigFlags.None)]
        [AutoConfigUpdateActions(AutoConfigUpdateActionTypes.InvalidateLanguage)]
        public bool removeFalloff {get; private set;} = true;

        public override bool managedEnable => true;
        public override string enabledConfigDescription => "Changes Vulcan Shotgun pellet count, damage, spread, and falloff.";
        public override AutoConfigUpdateActionTypes enabledConfigUpdateActionTypes => AutoConfigUpdateActionTypes.InvalidateLanguage;

        public override void InstallLanguage() {
            var falloffText = removeFalloff ? " with no falloff" : "";
            genericLanguageTokens["CAPTAIN_PRIMARY_DESCRIPTION"] = $"Fire a blast of pellets that deal <style=cIsDamage>{pelletCount}x{120f * damageMultiplier:N0}% damage</style>{falloffText}. Charging the attack narrows the <style=cIsUtility>spread</style>.";
            base.InstallLanguage();
        }

        public override void Install() {
            base.Install();
            On.EntityStates.Captain.Weapon.FireCaptainShotgun.ModifyBullet += On_FCSModifyBullet;
            On.EntityStates.Captain.Weapon.FireCaptainShotgun.ctor += On_FireCaptainShotgunCtor;
        }

        public override void Uninstall() {
            base.Uninstall();
            On.EntityStates.Captain.Weapon.FireCaptainShotgun.ModifyBullet -= On_FCSModifyBullet;
            On.EntityStates.Captain.Weapon.FireCaptainShotgun.ctor -= On_FireCaptainShotgunCtor;
        }

        private void On_FCSModifyBullet(On.EntityStates.Captain.Weapon.FireCaptainShotgun.orig_ModifyBullet orig, EntityStates.Captain.Weapon.FireCaptainShotgun self, BulletAttack bulletAttack) {
            orig(self, bulletAttack);
            if(removeFalloff)
                bulletAttack.falloffModel = BulletAttack.FalloffModel.None;
            bulletAttack.damage *= damageMultiplier;
            bulletAttack.minSpread *= spreadMultiplier;
            bulletAttack.maxSpread *= spreadMultiplier;
            bulletAttack.spreadPitchScale *= spreadMultiplier;
            bulletAttack.spreadYawScale *= spreadMultiplier;
        }

        private void On_FireCaptainShotgunCtor(On.EntityStates.Captain.Weapon.FireCaptainShotgun.orig_ctor orig, EntityStates.Captain.Weapon.FireCaptainShotgun self) {
            orig(self);
            self.bulletCount = pelletCount;
        }
    }
}
