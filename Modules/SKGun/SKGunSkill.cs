using EntityStates;
using EntityStates.Captain.Weapon;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using R2API;
using RoR2;
using RoR2.Projectile;
using RoR2.Skills;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ThinkInvisible.Admiral {
    public class SKGunSkill : Module<SKGunSkill> {
        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Stock recharge time of Valiant Blaster.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float recoveryTime {get; private set;} = 0.5f;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Time needed to reload after the third orb or a charged shot.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float fullReloadTime {get; private set;} = 1.25f;

        [AutoConfigRoOIntSlider("{0:N0}", 1, 30)]
        [AutoConfig("Maximum stock of Valiant Blaster.",
            AutoConfigFlags.DeferForever, 1, int.MaxValue)]
        public int maxStock {get; private set;} = 3;

        [AutoConfigRoOCheckbox()]
        [AutoConfig("If false, Valiant Blaster reload rate will not increase with attack speed.",
            AutoConfigFlags.None)]
        public bool attackSpeedAffectsReload {get; private set;} = true;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 5f)]
        [AutoConfig("Minimum time required to fully charge Valiant Blaster (does not affect base charge time, only attack speed scaling).",
            AutoConfigFlags.None)]
        public float minChargeTime {get; private set;} = 0.5f;

        [AutoConfigRoOSlider("{0:N0} m/s", 0f, 300f)]
        [AutoConfig("Speed of uncharged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float orbProjectileSpeed {get; private set;} = 35f;

        [AutoConfigRoOSlider("{0:N1} s", 0f, 30f)]
        [AutoConfig("Lifetime of uncharged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float orbProjectileLifetime {get; private set;} = 3f;

        [AutoConfigRoOSlider("{0:N2} m", 0f, 5f)]
        [AutoConfig("Collision radius of uncharged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float orbProjectileRadius {get; private set;} = 0.25f;

        [AutoConfigRoOSlider("{0:N0} m", 0f, 50f)]
        [AutoConfig("Explosion radius of uncharged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float orbBlastRadius {get; private set;} = 5f;

        [AutoConfigRoOSlider("{0:N2}", 0f, 10f)]
        [AutoConfig("Explosion damage multiplier for uncharged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float orbBlastDamageCoefficient {get; private set;} = 1f;

        [AutoConfigRoOSlider("{0:N0} m/s", 0f, 300f)]
        [AutoConfig("Speed of charged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float chargedProjectileSpeed {get; private set;} = 150f;

        [AutoConfigRoOSlider("{0:N1} s", 0f, 30f)]
        [AutoConfig("Lifetime of charged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float chargedProjectileLifetime {get; private set;} = 3f;

        [AutoConfigRoOSlider("{0:N2} m", 0f, 5f)]
        [AutoConfig("Collision radius of charged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float chargedProjectileRadius {get; private set;} = 0.5f;

        [AutoConfigRoOSlider("{0:N0} m", 0f, 50f)]
        [AutoConfig("Explosion radius of charged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float chargedBlastRadius {get; private set;} = 12f;

        [AutoConfigRoOSlider("{0:N2}", 0f, 10f)]
        [AutoConfig("Explosion damage multiplier for charged Valiant Blaster orbs.",
            AutoConfigFlags.DeferForever, 0f, float.MaxValue)]
        public float chargedBlastDamageCoefficient {get; private set;} = 1f;

        [AutoConfigRoOSlider("{0:N0}x", 0f, 100f)]
        [AutoConfig("Damage multiplier of uncharged Valiant Blaster orbs.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float orbDamage {get; private set;} = 5f;

        [AutoConfigRoOSlider("{0:N0}x", 0f, 100f)]
        [AutoConfig("Damage multiplier of the third Valiant Blaster orb.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float finalOrbDamage {get; private set;} = 8f;

        [AutoConfigRoOSlider("{0:N0}x", 0f, 100f)]
        [AutoConfig("Damage multiplier of a charged Valiant Blaster shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float chargedDamage {get; private set;} = 18f;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Delay before firing an uncharged Valiant Blaster orb.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float orbFiringDelay {get; private set;} = 0.2f;

        [AutoConfigRoOSlider("{0:N2} s", 0f, 10f)]
        [AutoConfig("Delay before firing a charged Valiant Blaster shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float chargedFiringDelay {get; private set;} = 0.35f;

        [AutoConfigRoOSlider("{0:N0}", 0f, 500f)]
        [AutoConfig("Recoil force of a charged Valiant Blaster shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float chargedRecoil {get; private set;} = 35f;

        [AutoConfigRoOSlider("{0:N0}", 0f, 500f)]
        [AutoConfig("Recoil force of the third Valiant Blaster orb.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float finalOrbRecoil {get; private set;} = 20f;

        [AutoConfigRoOSlider("{0:N1}", 0f, 45f)]
        [AutoConfig("Spread bloom angle at or below which Valiant Blaster counts as charged.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float chargedBloomThreshold {get; private set;} = 2f;

        [AutoConfigRoOSlider("{0:N1}", 0f, 20f)]
        [AutoConfig("Move speed set while reloading after a third orb or charged shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float slowMoveSpeed {get; private set;} = 0f;

        [AutoConfigRoOSlider("{0:N0}", 0f, 500f)]
        [AutoConfig("Acceleration set while reloading after a third orb or charged shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float slowAcceleration {get; private set;} = 80f;

        [AutoConfigRoOSlider("{0:N2}", 0f, 50f)]
        [AutoConfig("Jump power set while reloading after a third orb or charged shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float slowJumpPower {get; private set;} = 0f;

        [AutoConfigRoOSlider("{0:N2}", 0f, 50f)]
        [AutoConfig("Max jump height set while reloading after a third orb or charged shot.",
            AutoConfigFlags.None, 0f, float.MaxValue)]
        public float slowMaxJumpHeight {get; private set;} = 0f;

        [AutoConfigRoOIntSlider("{0:N0}", 1, 5000)]
        [AutoConfig("Total Vulcan Shotgun hits needed to unlock Valiant Blaster.",
            AutoConfigFlags.DeferForever, 1, int.MaxValue)]
        public int unlockHits {get; private set;} = 600;

        public override string enabledConfigDescription => "Adds the Valiant Blaster primary skill variant.";
        public override AutoConfigFlags enabledConfigFlags => AutoConfigFlags.DeferForever;

        internal BuffDef slowSkillDebuff;

        internal UnlockableDef unlockable;

        internal SkillDef skillDef;
        internal RoR2.Stats.StatDef shotgunKillsStatDef;

        internal GameObject projectilePrefab;
        internal GameObject chargedProjectilePrefab;

        public override void SetupAttributes() {
            base.SetupAttributes();
            
            var chargeEntState = ContentAddition.AddEntityState<EntStateChargeSKGun>(out _);
            var fireEntState = ContentAddition.AddEntityState<EntStateFireSKGun>(out _);

            var nametoken = "ADMIRAL_SKGUN_SKILL_NAME";
            var desctoken = "ADMIRAL_SKGUN_SKILL_DESC";
            var namestr = "Valiant Blaster";
            LanguageAPI.Add(nametoken, namestr);
            LanguageAPI.Add(desctoken, $"Fire a rapid combo of up to {maxStock} slow-moving explosive orbs for <style=cIsDamage>1x{orbDamage * 100f:N0}%, 1x{orbDamage * 100f:N0}%, and 1x{finalOrbDamage * 100f:N0}% damage</style>. <style=cIsUtility>Fully charge</style> to fire a faster, heavier round for <style=cIsDamage>1x{chargedDamage * 100f:N0}% damage</style>. Must <style=cDeath>stand still to reload</style> after firing a 3rd or charged shot -- cancel the combo to stay mobile.");

            chargedProjectilePrefab = CommonCode.ModifyVanillaPrefab(
                "RoR2/Base/Vagrant/VagrantCannon.prefab",
                "CaptainSkGunChargedProjectile", true,
                (projPfbPfb) => {
                    var pSimple = projPfbPfb.GetComponent<ProjectileSimple>();
                    pSimple.desiredForwardSpeed = chargedProjectileSpeed;
                    pSimple.lifetime = chargedProjectileLifetime;
                    pSimple.enableVelocityOverLifetime = false;
                    projPfbPfb.GetComponent<SphereCollider>().radius = chargedProjectileRadius;
                    var pExplosion = projPfbPfb.GetComponent<ProjectileImpactExplosion>();
                    pExplosion.blastRadius = chargedBlastRadius;
                    pExplosion.blastDamageCoefficient = chargedBlastDamageCoefficient;
                    pExplosion.lifetime = chargedProjectileLifetime;
                    pExplosion.bonusBlastForce = Vector3.zero;
                    var eff = PrefabAPI.InstantiateClone(pExplosion.impactEffect, "CaptainSkGunChargedImpactEffect", false);
                    foreach(Transform c in eff.transform) {
                        c.localScale *= chargedBlastRadius / 8f;
                    }
                    ContentAddition.AddEffect(eff);
                    pExplosion.impactEffect = eff;
                    return projPfbPfb;
                });

            ContentAddition.AddProjectile(chargedProjectilePrefab);

            projectilePrefab = CommonCode.ModifyVanillaPrefab(
                "RoR2/Base/Vagrant/VagrantCannon.prefab",
                "CaptainSkGunProjectile", true,
                (projPfbPfb) => {
                    var pSimple = projPfbPfb.GetComponent<ProjectileSimple>();
                    pSimple.desiredForwardSpeed = orbProjectileSpeed;
                    pSimple.lifetime = orbProjectileLifetime;
                    pSimple.enableVelocityOverLifetime = false;
                    projPfbPfb.GetComponent<SphereCollider>().radius = orbProjectileRadius;
                    var pExplosion = projPfbPfb.GetComponent<ProjectileImpactExplosion>();
                    pExplosion.blastRadius = orbBlastRadius;
                    pExplosion.blastDamageCoefficient = orbBlastDamageCoefficient;
                    pExplosion.lifetime = orbProjectileLifetime;
                    pExplosion.bonusBlastForce = Vector3.zero;
                    var eff = PrefabAPI.InstantiateClone(pExplosion.impactEffect, "CaptainSkGunImpactEffect", false);
                    foreach(Transform c in eff.transform) {
                        c.localScale *= orbBlastRadius / 8f;
                    }
                    ContentAddition.AddEffect(eff);
                    pExplosion.impactEffect = eff;
                    var pc = projPfbPfb.GetComponent<ProjectileController>();
                    //Read the legacy direct field as a fallback; current RoR2 stores the ghost in an Addressables reference.
#pragma warning disable CS0618
                    var sourceGhost = pc.ghostPrefab;
#pragma warning restore CS0618
                    if(!sourceGhost && pc.ghostPrefabAddress != null && pc.ghostPrefabAddress.RuntimeKeyIsValid())
                        sourceGhost = pc.ghostPrefabAddress.LoadAssetAsync().WaitForCompletion();
                    if(sourceGhost) {
                        var ghost = PrefabAPI.InstantiateClone(sourceGhost, "CaptainSkGunProjectileGhost", false);
                        var mesh = ghost.transform.Find("Mesh");
                        if(mesh) {
                            var osc = mesh.GetComponent<ObjectScaleCurve>();
                            if(osc) GameObject.Destroy(osc);
                            mesh.localScale = Vector3.one * 2f;
                        }
                        var spit = ghost.transform.Find("Spit, World");
                        if(spit) spit.localScale = Vector3.one * 0.5f;
                        //The runtime clone has no Addressables key; assign it as the direct ghost and clear the old address.
#pragma warning disable CS0618
                        pc.ghostPrefab = ghost;
#pragma warning restore CS0618
                        pc.ghostPrefabAddress = null;
                    } else {
                        AdmiralPlugin._logger.LogWarning("SKGunSkill: vanilla projectile ghost prefab not found; using default ghost");
                    }
                    return projPfbPfb;
                });

            ContentAddition.AddProjectile(projectilePrefab);

            skillDef = ScriptableObject.CreateInstance<SkillDef>();

            skillDef.activationStateMachineName = "Weapon";
            skillDef.activationState = chargeEntState;
            skillDef.interruptPriority = InterruptPriority.Skill;
            skillDef.baseRechargeInterval = recoveryTime;
            skillDef.baseMaxStock = maxStock;
            skillDef.rechargeStock = maxStock;
            skillDef.beginSkillCooldownOnSkillEnd = true;
            skillDef.requiredStock = 1;
            skillDef.stockToConsume = 1;
            skillDef.isCombatSkill = true;
            skillDef.cancelSprintingOnActivation = true;
            skillDef.canceledFromSprinting = false;
            skillDef.mustKeyPress = true;
            skillDef.fullRestockOnAssign = true;
            skillDef.dontAllowPastMaxStocks = true;

            skillDef.skillName = namestr;
            skillDef.skillNameToken = nametoken;
            skillDef.skillDescriptionToken = desctoken;
            skillDef.icon = AdmiralPlugin.resources.LoadAsset<Sprite>("Assets/Admiral/Textures/Icons/icon_AdmiralSKGunSkill.png");

            ContentAddition.AddSkillDef(skillDef);

            var achiNameToken = $"ACHIEVEMENT_ADMIRAL_{name.ToUpper(System.Globalization.CultureInfo.InvariantCulture)}_NAME";
            var achiDescToken = $"ACHIEVEMENT_ADMIRAL_{name.ToUpper(System.Globalization.CultureInfo.InvariantCulture)}_DESCRIPTION";
            unlockable = ScriptableObject.CreateInstance<UnlockableDef>();
            unlockable.cachedName = $"Admiral_{name}Unlockable";
            unlockable.sortScore = 200;
            //Embedded AssetBundle sprites have no Addressables key, so the legacy direct icon field is still required.
#pragma warning disable CS0618
            unlockable.achievementIcon = AdmiralPlugin.resources.LoadAsset<Sprite>("Assets/Admiral/Textures/Icons/icon_AdmiralSKGunSkill.png");
#pragma warning restore CS0618
            ContentAddition.AddUnlockableDef(unlockable);
            LanguageAPI.Add(achiNameToken, "Captain: Well-Seasoned");
            LanguageAPI.Add(achiDescToken, $"As Captain, hit with Vulcan Shotgun {unlockHits} TOTAL times.");

            shotgunKillsStatDef = RoR2.Stats.StatDef.Register("admiralSKGunAchievementProgress", RoR2.Stats.StatRecordType.Sum, RoR2.Stats.StatDataType.ULong, 0);

            slowSkillDebuff = ScriptableObject.CreateInstance<BuffDef>();
            slowSkillDebuff.buffColor = Color.yellow;
            slowSkillDebuff.canStack = false;
            slowSkillDebuff.iconSprite = AdmiralPlugin.resources.LoadAsset<Sprite>("Assets/Admiral/Textures/Icons/icon_AdmiralHeavyWeaponDebuff.png");
            slowSkillDebuff.isDebuff = true;
            slowSkillDebuff.name = "AdmiralHeavyWeaponDebuff";
            ContentAddition.AddBuffDef(slowSkillDebuff);
        }

        public override void Install() {
            base.Install();

            LegacyResourcesAPI.Load<SkillFamily>("skilldefs/captainbody/CaptainPrimarySkillFamily").AddVariant(skillDef, unlockable);

            On.RoR2.CharacterBody.RecalculateStats += CharacterBody_RecalculateStats;
        }

        public override void Uninstall() {
            base.Uninstall();

            LegacyResourcesAPI.Load<SkillFamily>("skilldefs/captainbody/CaptainPrimarySkillFamily").RemoveVariant(skillDef);

            On.RoR2.CharacterBody.RecalculateStats -= CharacterBody_RecalculateStats;
        }
        
        private void CharacterBody_RecalculateStats(On.RoR2.CharacterBody.orig_RecalculateStats orig, CharacterBody self) {
            orig(self);
            if(self.HasBuff(slowSkillDebuff)) {
                self.moveSpeed = slowMoveSpeed;
                self.acceleration = slowAcceleration;
                self.jumpPower = slowJumpPower;
                self.maxJumpHeight = slowMaxJumpHeight;
            }
        }
    }

    [RegisterAchievement("Admiral_SKGunSkill", "Admiral_SKGunSkillUnlockable", "CompleteMainEnding", 1u)]
    public class AdmiralSKGunAchievement : RoR2.Achievements.BaseAchievement {
        public override bool wantsBodyCallbacks => true;

        public override BodyIndex LookUpRequiredBodyIndex() {
            return BodyCatalog.FindBodyIndex("CaptainBody");
        }

        public override float ProgressForAchievement() {
            return userProfile.statSheet.GetStatValueULong(SKGunSkill.instance.shotgunKillsStatDef) / (float)Math.Max(1, SKGunSkill.instance.unlockHits);
        }

        public override void OnInstall() {
            base.OnInstall();
            On.RoR2.BulletAttack.ProcessHitList += BulletAttack_ProcessHitList;
        }

        public override void OnUninstall() {
            base.OnUninstall();
            On.RoR2.BulletAttack.ProcessHitList -= BulletAttack_ProcessHitList;
        }

        private GameObject BulletAttack_ProcessHitList(On.RoR2.BulletAttack.orig_ProcessHitList orig, BulletAttack self, List<BulletAttack.BulletHit> hits, ref Vector3 endPosition, List<GameObject> ignoreList) {
            var retv = orig(self, hits, ref endPosition, ignoreList);
            if(retv == null) return retv;
            var ownerBody = self.owner ? self.owner.GetComponent<CharacterBody>() : null;
            if(!ownerBody || ownerBody.bodyIndex != LookUpRequiredBodyIndex()) return retv;
            var hc = retv.GetComponent<HealthComponent>();
            if(!hc) return retv;
            var tc = retv.GetComponent<TeamComponent>();
            if(!tc || !ownerBody.teamComponent || tc.teamIndex == ownerBody.teamComponent.teamIndex) return retv;
            Debug.Log($"hit! {userProfile.statSheet.GetStatValueULong(SKGunSkill.instance.shotgunKillsStatDef)}");
            userProfile.statSheet.PushStatValue(SKGunSkill.instance.shotgunKillsStatDef, 1UL);
            if(ProgressForAchievement() >= 1.0f)
                Grant();
            return retv;
        }
    }
}
