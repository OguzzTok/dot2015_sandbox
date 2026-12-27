# The Finder

**Game Development · Assignments 3 & 4**

Oğuz (OguzzTok) · Unity 6000.6.6f1 · Windows x64 · English / Türkçe

Guide Pip across three regions to recover the seeds of a dark forest. Hold the lantern up to reveal temporary bridges, redirect light and repel shadows.

## Assignment 4 · Windows build

**[Download The Finder v1.0.3 for Windows x64 (ZIP, 61.7 MB)](https://github.com/OguzzTok/dot2015_sandbox/releases/download/v1.0.3/The-Finder-Windows-x64.zip)** · [Release notes](https://github.com/OguzzTok/dot2015_sandbox/releases/tag/v1.0.3)

Extract the entire ZIP and run **The Finder.exe**. Keep the data folder and DLLs beside the executable. Unity is not required to play.

**Türkçe** · ZIP dosyasının tamamını bir klasöre çıkar ve **The Finder.exe** dosyasını çalıştır. Oyunu oynamak için Unity gerekmez.

To rebuild from source, open File → Build Profiles, choose Windows x86-64 and build the three enabled scenes.

## Inspect the Unity project

Open the repository root in Unity Hub and let Unity resolve the packages. Choose **The Finder → Open The Finder** in the Unity menu or open [01 Woods.unity](Assets/Finder/01%20Woods.unity) directly. Press **Play**. The original SampleScene is a template and is excluded from the [build scene list](ProjectSettings/EditorBuildSettings.asset).

| Assignment requirement | Where to check |
| --- | --- |
| Editable Tilemaps | Expand **Grid → Terrain** in each scene. Terrain uses TilemapCollider2D and CompositeCollider2D. |
| Rigidbody | [Pip.prefab](Assets/Finder/Prefabs/Pip.prefab) has a dynamic Rigidbody2D and BoxCollider2D. |
| Player sprite | Pip uses a SpriteRenderer with [14 animation frames](Assets/Finder/Art) controlled by [PipMotion.cs](Assets/Finder/PipMotion.cs). |
| Reusable prefabs | [14 prefabs](Assets/Finder/Prefabs) include Pip, crates, gates, pickups, mirrors and platforms. |
| C# scripts | [Player movement](Assets/Finder/PipMotion.cs), [puzzle logic and saving](Assets/Finder/FinderGame.cs), [interaction cues](Assets/Finder/FinderCues.cs), [lighting and effects](Assets/Finder/FinderEffects.cs). |

### Assignment 3 · Level design

| Scene | Width in tiles | Painted cells | Puzzles |
| --- | ---: | ---: | --- |
| [The Whispering Woods](Assets/Finder/01%20Woods.unity) | 180 | 1,040 | Light steps, crate, timed gate, shadows |
| [The Forgotten Ruins](Assets/Finder/02%20Ruins.unity) | 210 | 1,232 | High key, mirrors, ferry, paired switches |
| [The Crystal Depths](Assets/Finder/03%20Depths.unity) | 240 | 1,333 | Descending steps, mirror circuit, final light crossing |

Width runs from the first to the last terrain column, including jump gaps. Painted cells count all placed tiles across all rows. Each level can be inspected separately in the editor.

![Pip crossing a light bridge in The Whispering Woods](Docs/Gameplay.png)

## Controls

| Key | Action |
| --- | --- |
| A / D or arrows | Move |
| Space | Jump, hold to jump higher |
| F | Hold to illuminate hidden platforms and repel shadows. Release to recharge. |
| E | Turn mirrors, activate timed gates and enter a portal |
| R | Return to the last checkpoint |
| Esc | Pause, view the illustrated controls or go back |

Three hearts per attempt. Collect golden leaves for the chapter score. Pick up the large seed before entering the exit. The current chapter, checkpoint and leaves are stored locally. If you have a save, starting over or choosing a chapter asks for confirmation before replacing your checkpoint. Switching to another window pauses gameplay. Choose **Resume** to keep playing. Change Turkish / English in the main menu.

### Reset save data / Kayıt verilerini sıfırla

From the main menu or pause screen, choose **Settings → Reset Save Data**. **Cancel** is selected by default. Choose **Yes, Reset** to permanently clear your checkpoint, unlocked chapters and leaf records. Your language, audio and display settings are preserved.

Ana menüde veya duraklatma ekranında **Ayarlar → Kayıt Verilerini Sıfırla** seçeneğini aç. **Vazgeç** veya **Esc** ile iptal edebilirsin. **Evet, Sıfırla** kontrol noktanı, açtığın bölümleri ve yaprak rekorlarını kalıcı olarak siler. Dil, ses ve ekran ayarların korunur.

## Implementation

- PipMotion.cs controls a dynamic Rigidbody2D, variable-height jumps, a short jump buffer and animated sprite frames.
- Relic.cs stores object type, puzzle group and initial position for prefab instances.
- FinderGame.cs manages puzzle conditions, damage, checkpoint recovery and scene changes.
- FinderEffects.cs controls the lantern Light2D, parallax, particles, audio and camera.
- FinderMenus.cs draws the bilingual menus and pause controls. FinderCues.cs displays prompts at interactive objects and shows damage, gate timers and lantern charge.
- Editor/FinderBuild.cs contains the level authoring and Windows build routines. Regenerating levels overwrites the authored Finder scenes. Normal play and builds use the saved scenes directly.

## Credits and disclosure

Project by Oğuz (OguzzTok). OpenAI Codex generated code, level designs, procedural illustrations and documentation from the student's brief. The visual concept used Imagegen. Music and effects were made with OpenAI Sound. See [ASSET_PROVENANCE.md](ASSET_PROVENANCE.md) and [the Turkish technical notes](Docs/Teknik-Notlar.md).
