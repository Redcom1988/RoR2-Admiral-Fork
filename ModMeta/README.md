# Admiral-fork

This is a fork of [Admiral](https://github.com/ThinkInvis/RoR2-Admiral) by **ThinkInvisible**. All original code, design, and content belong to ThinkInvisible. This fork adds more config options and a T.Beacon: Hacking module. See the fork repository for details: https://github.com/Redcom1988/RoR2-Admiral-Fork

A sweeping overhaul for Captain. This mod is split into several mostly-independent modules, including:

### Vulcan Shotgun Rebalance

Removes damage falloff from Vulcan Shotgun, making the charged fire mode more useful; but also reduces its pellet count from 8 to 6, improving balance when compared with Admiral's buffs to the rest of Captain's kit.

Configurable:
- Pellet count. Defaults to 6.
- Damage multiplier. Defaults to 100% (vanilla 120% per pellet).
- Spread multiplier. Defaults to 100%.
- Whether to remove damage falloff. Defaults to enabled.

### Vulcan Shotgun Autofire

Causes Vulcan Shotgun to autofire under client authority (doesn't need multiplayer sync).

Configurable:
- Dynamic time between full charge and autofire, scaled with attack speed. Defaults to 20%.
- Fixed minimum time between full charge and autofire. Defaults to 0 seconds.

### Orbital Skills Everywhere

Makes Orbital Probe and Beacons (whether new or original) usable in every Hidden Realm, except for Bazaar.

Configurable:
- Comma-separated list of blocked scene names. Defaults to `bazaar`. Leave empty to allow everywhere.

### Shock Status Tweaks

Greatly increases the damage threshold for breaking the Shocked status, to the point where it's effectively removed. Also causes Shocked to deal ~20% of the victim's maximum health per second as damage to its allies within 15 meters, targeting and firing randomly.

Configurable:
- Fire chance per frame, damage, proc coefficient, and range of Shocked AoE. Defaults to 3.3% chance, 2% max health, 0.1 proc coefficient, 15 m range.
- Whether to apply the stunbreak threshold tweak. Defaults to enabled.
- Health fraction threshold used by the stunbreak tweak. Defaults to 100x.

### Valiant Blaster

A new Primary skill variant (same slot as Vulcan Shotgun). Rapidly fires a combo of up to 3 slow-moving explosive orbs for 1x500%, 1x500%, and 1x800% damage. Fully-charged shots move faster, have much larger blast radius, and deal 1x1800% damage. Firing a 3rd or charged shot will push you backwards, then force a stand-still reload. Waiting for the combo to timeout performs a faster, mobile reload.

Unlock by getting 600 TOTAL hits with Vulcan Shotgun.

Configurable:
- Reload speed scaling with attack speed. Defaults to enabled.
- Minimum time required to fully charge (allows firing uncharged shots with high attack speed). Defaults to 0.5 sec.
- Stock recovery time, full reload time, maximum stock. Default to 0.5 sec, 1.25 sec, 3.
- Uncharged and charged projectile speed, lifetime, collision radius, blast radius, and blast damage coefficient.
- Uncharged, third-orb, and charged damage multipliers. Default to 5x, 8x, 18x.
- Firing delays, recoil forces, charged bloom threshold, and reload debuff stats.
- Total Vulcan Shotgun hits needed to unlock. Defaults to 600.

### Catalyzer Dart

A new Secondary skill variant (same slot as Power Tazer). Fires a dart which removes all debuffs from an enemy and deals 300% of the remaining DoT damage, plus 1x500% base damage for each non-DoT debuff.

Unlock by getting 6 Shocked kills originating from the same enemy. *Cannot be unlocked while Shock Status Tweaks is disabled*.

Configurable:
- Cooldown of the Catalyzer Dart skill. Defaults to 8 sec.
- Fraction of remaining DoT damage dealt. Defaults to 300%.
- Fraction of base damage dealt per non-DoT debuff. Defaults to 1x500%.
- Projectile blast radius. Defaults to 1 m.
- Enemies that must be killed by the same Shocked victim to unlock. Defaults to 6.

### Orbital Jump Pad

A new Utility skill variant (same slot as Orbital Probe). Summons a jump pad and its target within a limited range, displaying a preview of the jump's trajectory. Anyone, friend or foe, can trigger the jump pad within its lifetime. Stepping onto an Orbital Jump Pad provides fall damage protection until landing or hitting something. Provides 2 stock at a time to allow for a return path or extra mobility as needed -- choose wisely.

Unlock by near-directly hitting a fast-moving target with an Orbital Probe.

Configurable:
- Cooldown of the Orbital Jump Pad skill. Defaults to 50 sec.
- Lifetime of jump pads. Defaults to 20 sec.
- Maximum range of the Orbital Jump Pad skill. Defaults to 80 m.
- Whether to have 2 base stock and recharge, versus 1. Defaults to enabled.
- Whether to show trajectory previews (clientside). Defaults to enabled.
- Arc preview peak height and point count. Default to 5 m and 32.
- Impact damage, radius, and lifetime for both jump pad terminals.
- Victim speed and distance thresholds for unlocking. Default to 20 m/s and 4 m.

### Beacon Rebalance

Makes beacons no longer limited to one use per stage. Instead, they have individual cooldowns and lifetimes (latter indicated using the energy meter). Also adds a 50% resistance to cooldown reduction (incl. Bandolier, Brainstalks...), and complete resistance to max stock increases.

Configurable:
- Strength of cooldown reduction resistance. Defaults to 50%.
- Strength of restock resistance. Defaults to 50%.
- Whether to keep vanilla beacons available. Defaults to disabled.
- Extra lifetime added for drop animation. Defaults to 4 sec.
- Expiry explosion scale. Defaults to 5.

#### Beacon: Healing

Configurable:
- Cannot be individually disabled.
- Cooldown and lifetime. Defaults to 40 sec, 20 sec.
- Heal radius. Defaults to 10 m.
- Heal fraction per tick. Defaults to 2%.
- Tick interval. Defaults to 0.2 sec.

#### Beacon: Shocking

Now fires once every 0.95 seconds (up from Lots Slower) to compensate for the lower uptime. Will also benefit from Shock Status Tweaks if enabled.

Configurable:
- Cannot be individually disabled.
- Cooldown and lifetime. Defaults to 24 sec, 8 sec.
- Time between pulses. Defaults to 0.95 sec.
- Shock radius. Defaults to 10 m.

#### Beacon: Resupply

REPLACED with Beacon: Rejuvenator. Beacon: Rejuvenator can be interacted with to gain the new non-renewable Stimmed buff, which provides +50% skill recharge rate. Will also recharge beacons, so Rejuvenator's own cooldown is higher to compensate.

Configurable:
- Cannot be individually disabled.
- Cooldown and lifetime. Defaults to 50 sec, 20 sec.
- Additional skill recharge rate provided by Stimmed. Defaults to 50%.
- Option to revert to old behavior of being a buff ward instead of an interactable dispenser.
- Option to limit number of shared charges to 3 (infinite by default).
- Buff zone radius, interval, and buff duration. Default to 10 m, 1 sec, 1 sec.
- Energy consumed per interaction when limited. Defaults to 33.

#### Beacon: Stasis

New skill which does not replace a vanilla Beacon. Beacon: Stasis time-freezes all nearby enemies, preventing them from moving, falling, dealing damage, or taking damage. Does not work on enemies with freeze resistance.

Configurable:
- Cannot be individually disabled.
- Cooldown and lifetime. Defaults to 40 sec, 15 sec.
- Radius of the stasis zone. Defaults to 15 m.
- Freeze duration and zone refresh interval. Defaults to 2 sec.

#### Beacon: Hacking

Uses the vanilla Hacking beacon to hack the nearest purchasable interactable for free after a delay. Replaces Beacon: Hacking.

Configurable:
- Cannot be individually disabled.
- Cooldown and lifetime. Defaults to 40 sec, 20 sec.
- Scan radius. Defaults to 10 m.
- Scan interval. Defaults to 4 sec.
- Hack duration for the reference gold cost. Defaults to 3 sec.
- Reference gold cost. Defaults to 25.
- Unlock effect duration. Defaults to 1 sec.

## Issues/TODO

- Causes a stray explosion sound during game startup.
- Loadout selection of new skills is not remembered between launches of the game.
- Valiant Blaster needs unique firing animations.
- Catalyzer Dart could do with some visual changes.
- Trying to find a way to allow canceling beacon/probe by recasting the skill.
- T.Beacon: Stasis uses placeholder icons, and is a little loud + too close to freeze VFX.
- See the GitHub repo for more!

## Changelog

The 5 latest updates are listed below. For a full changelog, see: https://github.com/Redcom1988/RoR2-Admiral-Fork/blob/master/changelog.md

**3.1.2**

- Fixed Valiant Blaster setup crash on current RoR2 (projectile ghost prefab loading). This crash blocked all module setup, including Vulcan Shotgun autofire.
- Added `[Debug] DebugLogging` config entry to toggle debug logs.
- Cleared remaining legacy API compile warnings and pinned GameLibs to 1.5.0-r.1.

**3.1.1**

- Fixed startup crash on current RoR2 by updating MMHOOK hooks.
- Fixed Thunderstore manifest package name to `Admiral_Fork`.
- Removed the UTF-8 BOM from `CHANGELOG.md`.
- Added BepInEx debug logging for startup, module setup, config values, and Vulcan Shotgun autofire.

**3.1.0**

- Fork release. Adds T.Beacon: Hacking and makes many previously hardcoded values configurable. See full changelog.

**3.0.0**

- Patched for recent game and R2API updates.
- Removed content (BREAKING):
	- Temporary Beacon: Special Order.
- 🦀 TILER2 is gone 🦀 (BREAKING)
	- Module system and utility code were migrated to this project.
	- Net config sync is no longer available.
	- Config file polling is no longer available.

**2.5.2**

- Recompiled, remapped signatures, and updated dependencies for recent vanilla updates.
- All achievements now have Lunar Coin rewards.

**2.5.1**

- Prefab setup is now more mod-compatible in many instances (prefabs will no longer awaken during plugin load).
- Updated R2API dependency to 4.3.21.
- Updated TILER2 dependency to 7.1.0.

**2.5.0**

- Balance pass.
	- Beacon: Special Order:
		- Now provides 6 items + 3 per stage by default (was 5 items + 1 per stage).
		- Now evenly distributes its item selection by category (damage/healing/utility). Can be disabled in config.
	- Beacon: Rejuvenator:
		- Is now an interactable with unlimited non-renewable-per-player charges. Can be configured back to old behavior, or to have a limited number of shared charges.
	- Valiant Blaster:
		- Nerfed charge shot damage (2400% --> 1800%).
- Fixed causing an extraneous language reload during game load.
- Added Risk Of Options integration to all config entries.
- Fixed achievements/unlockables (now uses new vanilla system instead of R2API.UnlockableAPI).
- Updated for latest RoR2 version.
- Updated R2API dependency to 4.3.5 (still outdated, but less so).
- Updated TILER2 dependency to 7.0.1.

**2.4.0**

- Temporary beacons now have a default-disabled config to prevent them from replacing vanilla skills, with which they can now coexist.
- All temporary beacon skills are now named T.Beacon instead of Beacon to differentiate them from vanilla skills.
- Added T.Beacon: Stasis, which time-freezes enemies temporarily (no movement incl. falling, no damage in or out).
- Experimental balance change: Orbital Jump Pad now has 2 base stock, double restock, 30 --> 50 sec cooldown, 100 --> 80 m range.
	- Added a config option to revert the 2 stock/double restock portion of this change.
- Updated TILER2 dependency to 5.0.3.