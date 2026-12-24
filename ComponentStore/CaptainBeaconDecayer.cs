using RoR2;
using UnityEngine;

namespace ThinkInvisible.Admiral {
    public class CaptainBeaconDecayer : MonoBehaviour {
        public static float lifetimeDropAdjust => BeaconRebalance.instance?.dropTime ?? 4f;

        public float lifetime = 15f;
        public bool silent = false;
        ///<summary>If false, this decayer will not drive the beacon's energy component (used while a beacon tracks its own progress).</summary>
        public bool manageEnergy = true;
        private float stopwatch = 0f;

        private GenericEnergyComponent energyCpt;

        private void Awake() {
            energyCpt = gameObject.GetComponent<GenericEnergyComponent>();
        }

        private void FixedUpdate() {
            stopwatch += Time.fixedDeltaTime;
            if(energyCpt && manageEnergy) {
                energyCpt.capacity = lifetime;
                energyCpt.energy = lifetime - stopwatch + lifetimeDropAdjust;
            }
            if(stopwatch >= lifetime + lifetimeDropAdjust) {
                if(!silent) {
                    EffectManager.SpawnEffect(LegacyResourcesAPI.Load<GameObject>("prefabs/effects/omnieffect/OmniExplosionVFXEngiTurretDeath"),
                        new EffectData {
                            origin = transform.position,
                            scale = BeaconRebalance.instance.expiryExplosionScale
                        }, true);
                }

                Destroy(gameObject);
            }
        }
    }
}