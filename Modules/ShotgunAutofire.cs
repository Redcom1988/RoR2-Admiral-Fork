using RoR2;

namespace ThinkInvisible.Admiral {
    public class ShotgunAutofire : Module<ShotgunAutofire> {
        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Time, in fraction of total charge time, to wait before autofiring Vulcan Shotgun after reaching full charge.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float fireDelayDynamic {get; private set;} = 0.2f;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Absolute minimum time, in seconds, to wait before autofiring Vulcan Shotgun after reaching full charge.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float fireDelayFixed {get; private set;} = 0f;

        public override bool managedEnable => true;
        public override string enabledConfigDescription => "Causes Vulcan Shotgun to autofire. Client-side.";
        public override AutoConfigFlags enabledConfigFlags => AutoConfigFlags.None;

        private float lastDebugLogTime = -1f;

        public override void Install() {
            base.Install();
            AdmiralPlugin._logger.LogDebug($"ShotgunAutofire: installing hook (enabled={enabled}, fireDelayDynamic={fireDelayDynamic}, fireDelayFixed={fireDelayFixed})");
            On.EntityStates.Captain.Weapon.ChargeCaptainShotgun.FixedUpdate += On_CapChargeShotgunFixedUpdate;
            AdmiralPlugin._logger.LogDebug("ShotgunAutofire: hook installed");
        }

        public override void Uninstall() {
            base.Uninstall();
            On.EntityStates.Captain.Weapon.ChargeCaptainShotgun.FixedUpdate -= On_CapChargeShotgunFixedUpdate;
            AdmiralPlugin._logger.LogDebug("ShotgunAutofire: hook uninstalled");
        }

        private void On_CapChargeShotgunFixedUpdate(On.EntityStates.Captain.Weapon.ChargeCaptainShotgun.orig_FixedUpdate orig, EntityStates.Captain.Weapon.ChargeCaptainShotgun self) {
            if(Util.HasEffectiveAuthority(self.outer.networkIdentity)) {
                var ratio = self.chargeDuration > 0f ? self.fixedAge / self.chargeDuration : float.PositiveInfinity;
                var dynamicReady = ratio > fireDelayDynamic + 1f;
                var fixedReady = self.fixedAge - self.chargeDuration > fireDelayFixed;
                if(!self.released && UnityEngine.Time.unscaledTime - lastDebugLogTime >= 0.5f) {
                    lastDebugLogTime = UnityEngine.Time.unscaledTime;
                    AdmiralPlugin._logger.LogDebug($"ShotgunAutofire: waiting: fixedAge={self.fixedAge:F3}, chargeDuration={self.chargeDuration:F3}, ratio={ratio:F3}, needRatio>{fireDelayDynamic + 1f:F3}, dynamicReady={dynamicReady}, fixedReady={fixedReady}, released={self.released}, inputDown={(self.inputBank ? self.inputBank.skill1.down : false)}");
                }
                if(dynamicReady && fixedReady) {
                    if(!self.released)
                        AdmiralPlugin._logger.LogDebug($"ShotgunAutofire: releasing charged shot: fixedAge={self.fixedAge:F3}, chargeDuration={self.chargeDuration:F3}");
                    self.released = true;
                }
            }
            orig(self);
        }
    }
}
