# SaS2SkipIntro

Skips the startup logo sequence in Salt and Sacrifice and opens the Press Start menu as soon as
loading finishes.

The game normally plays the publisher, engine and logo animations while it loads, then waits for
the sequence to reach its minimum length before showing the Press Start prompt. This mod jumps
the animation to the final logo immediately and marks the sequence complete as soon as loading
finishes. The final logo stays visible while assets load, because the menu cannot open before the
menu map and assets are available.

## Settings

- Skip Intro (default on): open the Press Start menu as soon as loading finishes instead of
  waiting for the logo sequence. Takes effect on the next launch.
- Skip Main Menu Intro (default on): show the finished logo at once when returning to the main menu
  from in game.

Settings live in Mod Options under the SkipIntro tab, or in
`BepInEx/config/amione.SaS2SkipIntro.cfg`.

## Install

1. Install SaltedBepInEx and check that the game starts.
2. Copy `amione.SaS2SkipIntro.dll` into `BepInEx/plugins`.
3. Start the game.

## Build

    mkdir -p lib
    GAME="/path/to/Project Mage"
    cp "$GAME/ProjectMage.exe" "$GAME/MonoGame.Framework.dll" "$GAME/CommonMonoGame.dll" lib/
    cp "$GAME/BepInEx/core/"*.dll lib/
    cp ../SaS2ModOptions/SaS2ModOptions/plugins/amione.SaS2ModOptions.dll lib/
    dotnet build -c Release

The release is written to `SaS2SkipIntro.zip` in the project root.
