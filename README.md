# HideThePanels

Hides unwanted panels and buttons in Beat Saber's main menu.

> **This is a fork.** The original plugin is [TheBlackParrot/HideThePanels](https://github.com/TheBlackParrot/HideThePanels) by **TheBlackParrot**. This fork is maintained by [BeatSaber-Latest-Modpack](https://github.com/BeatSaber-Latest-Modpack) and updated for the latest Beat Saber version (currently **1.46.0**).

## Settings

Found under **Mod Settings → HideThePanels** in the game. Each toggle shows (on) or hides (off) one element of the main menu:

| Setting | Default |
| --- | --- |
| Music Pack Promo Banner | Hidden |
| Online Button | Shown |
| Campaign Button | Shown |
| Party Button | Shown |
| Help Button | Shown |
| Beatmap Editor Button | Shown |

Changes apply the next time the main menu opens.

## Requirements

- BSIPA
- BeatSaberMarkupLanguage
- SiraUtil

## Building

Use the `Release-1.46.0` configuration. Set `BeatSaberDir` in `HideThePanels/HideThePanels.csproj.user` to your game install; the build copies the plugin into its `Plugins` folder.

## Credits

All credit for the original mod goes to TheBlackParrot. Licensed under the terms in [LICENSE](LICENSE).
