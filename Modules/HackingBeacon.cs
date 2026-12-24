using UnityEngine;
using RoR2.Skills;
using RoR2;
using R2API;
using EntityStates.CaptainSupplyDrop;
using HG;
using System.Collections.Generic;

namespace ThinkInvisible.Admiral {
    public class HackingBeacon : Module<HackingBeacon> {
        [AutoConfigRoOSlider("{0:N0} s", 0f, 120f)]
        [AutoConfig("Lifetime of the T.Beacon: Hacking deployable.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float skillLifetime {get; private set;} = 20f;

        [AutoConfigRoOSlider("{0:N0} s", 0f, 120f)]
        [AutoConfig("Cooldown of T.Beacon: Hacking.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float skillRecharge {get; private set;} = 40f;

        [AutoConfigRoOSlider("{0:N0} m", 0f, 100f)]
        [AutoConfig("Radius in which T.Beacon: Hacking searches for a hackable target.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float hackRadius {get; private set;} = 10f;

        [AutoConfigRoOSlider("{0:N1} s", 0.1f, 60f)]
        [AutoConfig("Time between scans of T.Beacon: Hacking for a hackable target.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float scanInterval {get; private set;} = 4f;

        [AutoConfigRoOSlider("{0:N1} s", 0f, 120f)]
        [AutoConfig("Time needed to hack a target that costs the reference gold amount.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float hackDuration {get; private set;} = 3f;

        [AutoConfigRoOIntSlider("{0:N0}", 0, 500)]
        [AutoConfig("Reference gold cost that gives the base hack duration.",
            AutoConfigFlags.None, 0, int.MaxValue)]
        public int hackReferenceCost {get; private set;} = 25;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Duration of the target unlock effect after hacking completes.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float unlockDuration {get; private set;} = 1f;

        public override string enabledConfigDescription => "Contains config for the T.Beacon: Hacking submodule of Modules.BeaconRebalance. Replaces Beacon: Hacking.";
        public override bool managedEnable => false;

        private SkillFamily skillFamily1;
        private SkillFamily skillFamily2;
        private SkillDef origSkillDef;
        internal SkillDef skillDef;
        internal GameObject beaconPrefab;

        public override void SetupAttributes() {
            base.SetupAttributes();

            var callDropEntState = ContentAddition.AddEntityState<EntStateCallSupplyDropHacking>(out _);
            var mainEntState = ContentAddition.AddEntityState<EntStateHackingMainState>(out _);

            skillFamily1 = LegacyResourcesAPI.Load<SkillFamily>("skilldefs/captainbody/CaptainSupplyDrop1SkillFamily");
            skillFamily2 = LegacyResourcesAPI.Load<SkillFamily>("skilldefs/captainbody/CaptainSupplyDrop2SkillFamily");

            origSkillDef = LegacyResourcesAPI.Load<SkillDef>("skilldefs/captainbody/CallSupplyDropHacking");
            skillDef = SkillUtil.CloneSkillDef(origSkillDef);

            skillDef.rechargeStock = 1;
            skillDef.baseRechargeInterval = skillRecharge;
            skillDef.skillName = "AdmiralSupplyDropHacking";
            skillDef.skillNameToken = "ADMIRAL_SUPPLY_HACKING_NAME";
            skillDef.skillDescriptionToken = "ADMIRAL_SUPPLY_HACKING_DESCRIPTION";
            skillDef.activationState = callDropEntState;
            skillDef.icon = origSkillDef.icon;

            LanguageAPI.Add(skillDef.skillNameToken, "T.Beacon: Hacking");
            LanguageAPI.Add(skillDef.skillDescriptionToken,
                "<style=cIsUtility>Temporary beacon</style>. <style=cIsUtility>Hacks</style> the nearest purchasable interactable within range, then unlocks it for free.");

            ContentAddition.AddSkillDef(skillDef);

            var beaconPrefabPrefab = LegacyResourcesAPI.Load<GameObject>("prefabs/networkedobjects/captainsupplydrops/CaptainSupplyDrop, Hacking").InstantiateClone("TempSetup, BeaconPrefabPrefab", false);
            beaconPrefabPrefab.GetComponent<GenericEnergyComponent>().enabled = true;
            var eqprestDecayer = beaconPrefabPrefab.AddComponent<CaptainBeaconDecayer>();
            eqprestDecayer.lifetime = skillLifetime;
            beaconPrefabPrefab.GetComponent<EntityStateMachine>().mainStateType = mainEntState;
            beaconPrefab = beaconPrefabPrefab.InstantiateClone("AdmiralSupplyDrop, Hacking", true);
            GameObject.Destroy(beaconPrefabPrefab);
        }

        public override void Install() {
            base.Install();

            if(BeaconRebalance.instance.removeOriginals) {
                skillFamily1.ReplaceVariant(origSkillDef, skillDef);
                skillFamily2.ReplaceVariant(origSkillDef, skillDef);
            } else {
                skillFamily1.AddVariant(skillDef);
                skillFamily2.AddVariant(skillDef);
            }
        }

        public override void Uninstall() {
            base.Uninstall();

            if(BeaconRebalance.instance.removeOriginals) {
                skillFamily1.ReplaceVariant(skillDef, origSkillDef);
                skillFamily2.ReplaceVariant(skillDef, origSkillDef);
            } else {
                skillFamily1.RemoveVariant(skillDef);
                skillFamily2.RemoveVariant(skillDef);
            }
        }

        public class EntStateCallSupplyDropHacking : EntityStates.Captain.Weapon.CallSupplyDropHacking {
            public override void OnEnter() {
                supplyDropPrefab = HackingBeacon.instance.beaconPrefab;
                muzzleflashEffect = BeaconRebalance.instance.muzzleFlashPrefab;
                base.OnEnter();
            }
        }

        public class EntStateHackingMainState : HackingMainState {
            private float myScanTimer;
            private SphereSearch mySphereSearch;

            public override bool shouldShowEnergy => true;

            public override void OnEnter() {
                HackingMainState.baseRadius = HackingBeacon.instance.hackRadius;
                HackingMainState.scanInterval = HackingBeacon.instance.scanInterval;
                HackingInProgressState.baseDuration = HackingBeacon.instance.hackDuration;
                HackingInProgressState.baseGoldForBaseDuration = HackingBeacon.instance.hackReferenceCost;
                UnlockTargetState.baseDuration = HackingBeacon.instance.unlockDuration;

                mySphereSearch = new SphereSearch {
                    origin = transform.position,
                    mask = LayerIndex.CommonMasks.interactable,
                    queryTriggerInteraction = QueryTriggerInteraction.Collide,
                    radius = HackingBeacon.instance.hackRadius
                };
                myScanTimer = 0f;
                base.OnEnter();
            }

            private PurchaseInteraction ScanForHackTarget() {
                var list = CollectionPool<Collider, List<Collider>>.RentCollection();
                mySphereSearch.ClearCandidates();
                mySphereSearch.RefreshCandidates();
                mySphereSearch.FilterCandidatesByColliderEntities();
                mySphereSearch.OrderCandidatesByDistance();
                mySphereSearch.FilterCandidatesByDistinctColliderEntities();
                mySphereSearch.GetColliders(list);
                PurchaseInteraction result = null;
                for(int i = 0; i < list.Count; i++) {
                    var entityLocator = list[i].GetComponent<EntityLocator>();
                    if(!entityLocator || !entityLocator.entity) continue;
                    var component = entityLocator.entity.GetComponent<PurchaseInteraction>();
                    if(PurchaseInteractionIsValidTarget(component)) {
                        result = component;
                        break;
                    }
                }
                CollectionPool<Collider, List<Collider>>.ReturnCollection(list);
                return result;
            }

            public override void FixedUpdate() {
                if(!isAuthority) return;
                myScanTimer -= GetDeltaTime();
                if(myScanTimer <= 0f) {
                    myScanTimer = HackingBeacon.instance.scanInterval;
                    var purchaseInteraction = ScanForHackTarget();
                    if(purchaseInteraction) {
                        outer.SetNextState(new EntStateHackingInProgressState {
                            target = purchaseInteraction
                        });
                    }
                }
            }

            public override Interactability GetInteractability(Interactor activator) => Interactability.Disabled;
        }

        public class EntStateHackingInProgressState : HackingInProgressState {
            private CaptainBeaconDecayer decayer;

            public override void OnEnter() {
                decayer = outer.gameObject.GetComponent<CaptainBeaconDecayer>();
                if(decayer) decayer.manageEnergy = false;
                base.OnEnter();
            }

            public override void OnExit() {
                base.OnExit();
                if(decayer) decayer.manageEnergy = true;
            }
        }
    }
}
