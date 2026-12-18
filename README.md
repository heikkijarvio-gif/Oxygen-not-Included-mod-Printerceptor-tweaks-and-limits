# Printerceptor Tweaks and Limits

All design and gameplay decisions made by humans. Coded with AI

## Behavior

- Seeds require discovery. A base critter egg becomes available when the colony discovers any egg or animal in its family. Beetas are always available.
- Undiscovered options remain visible, greyed out and labelled “not yet discovered”. They cannot be printed.
- The Printerceptor stores nine Printing Pod charges. Each print still costs three charges and the normal Data Banks. Unused charges remain stored.
- Automatic interception is enabled by default per Printerceptor. Each interception displays a grey notification with the current charge count. It stops at nine and requires an unlocked, operational Printerceptor.

## Options

Open the mod's Options in the game’s Mods screen to disable **Require discovery**. Restart after changing that option. Select a Printerceptor in-game and use its **Auto intercept: ON/OFF** action to toggle automatic interception for that building. The setting is saved with the colony.

## Install

Copy the contents of `mod/` to `Documents/Klei/OxygenNotIncluded/mods/Local/PrinterceptorTweaksAndLimits/`. Enable the mod and restart when prompted. The package targets game build 766861 or later. In-game behavior and DLC combinations require play testing.

## Build

Run ` .\build_printerceptor_mod.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\OxygenNotIncluded' ` in PowerShell. The script downloads and verifies PLib and ILRepack, compiles against the installed game and merges PLib into the mod DLL. The preview can be regenerated with `.\draw_printerceptor_preview.ps1`.

## License

PLib is distributed under the MIT license. See [third-party license](mod/third_party_software_license.md).

## Preview artwork

The Printerceptor building image is Klei artwork from the [ONI Biligame wiki](https://wiki.biligame.com/oni/%E6%89%93%E5%8D%B0%E6%88%AA%E8%83%BD%E4%BB%AA). The original is in `assets/printerceptor_wiki_building.png`.
