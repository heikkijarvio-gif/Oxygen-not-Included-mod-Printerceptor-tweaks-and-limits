# Printerceptor Tweaks and Limits

All design and gameplay decisions made by humans. Coded with AI

## Behavior

- Seeds require discovery. A base critter egg becomes available when the colony discovers any egg or animal in its family. Beetas are always available.
- Undiscovered options remain visible, greyed out and labelled “not yet discovered”. They cannot be printed.
- The Printerceptor stores nine Printing Pod charges. Each print still costs three charges and the normal Data Banks. Unused charges remain stored.
- Automatic interception is enabled by default. Each interception displays a neutral notification with the current charge count. It stops at nine and requires an unlocked, operational Printerceptor.

## Options

Open the mod's Options in the game’s Mods screen. Disable **Require discovery** to restore unrestricted printing. Disable **Automatically intercept charges** for manual interception. Restart after changing options.

## Install

Copy the contents of `mod/` to `Documents/Klei/OxygenNotIncluded/mods/Local/PrinterceptorTweaksAndLimits/`. Enable the mod and restart when prompted. The package targets game build 766861 or later. In-game behavior and DLC combinations require play testing.

## Build

Run ` .\build_printerceptor_mod.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\OxygenNotIncluded' ` in PowerShell. The script downloads and verifies PLib and ILRepack, compiles against the installed game and merges PLib into the mod DLL. The preview can be regenerated with `.\draw_printerceptor_preview.ps1`.

## License

PLib is distributed under the MIT license. See [third-party license](mod/third_party_software_license.md).
