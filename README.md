# Admiral-fork

A fork of [Admiral](https://github.com/ThinkInvis/RoR2-Admiral) by **ThinkInvisible**.

All original code, design, and content belong to ThinkInvisible. This fork adds new beacon configs, a Hacking beacon, and other config options. See `changelog.md` for the changes.

Fork repository: https://github.com/Redcom1988/RoR2-Admiral-Fork

## Debug logs

The mod writes `[Debug]` entries through BepInEx for startup, module setup and installs, config values, and Vulcan Shotgun autofire state. Look in `BepInEx/LogOutput.log`. If you do not see them, set `LogLevels = All` (or add `Debug`) under `[Logging.Disk]` in `BepInEx/config/BepInEx.cfg`. You can also turn the mod's debug logs on or off with `[Debug] DebugLogging` in `BepInEx/config/com.Redcom1988.AdmiralFork.cfg` (default `true`).

## License

This project is licensed under GPLv3. See `LICENSE.txt`. The license text and original copyright notices are kept from the original project.

## Installation

Release builds are published to Thunderstore: https://thunderstore.io/package/ThinkInvis/Admiral/ (original mod).

Extract `Admiral-fork-[version].zip` into your BepInEx plugins folder such that the following path exists: `[RoR2 game folder]/BepInEx/Plugins/Admiral-fork-[version]/Admiral-fork.dll`.

A ready Thunderstore package is also made by each build: `Build/Admiral-fork-3.1.2.zip`.

The fork uses a different plugin GUID and config file from the original mod, so it does not use the original mod's `.cfg` file.