# The Finder

A bilingual 2D puzzle platformer made for Game Development, assignments 3 & 4. Guide Pip through a forest, the ruins of an aqueduct and a crystal cave. Recover the three seeds that can bring the forest back to life.

![The Finder in play](Docs/Gameplay.png)

## Run in Unity

Open this repository in Unity Hub with **6000.6.6f1**. Allow the Package Manager to resolve the 2D URP template packages. Open **Assets/Finder/01 Woods.unity**, then press Play. The original SampleScene is not part of the game. All three playable scenes are included in Build Profiles. The Windows player targets x86-64.

| Scene under Assets/Finder | Tilemap width | Puzzles |
| --- | ---: | --- |
| 01 Woods | 180 | Light steps, crate, timed gate, shadows |
| 02 Ruins | 210 | High key, mirrors, ferry, paired switches |
| 03 Depths | 240 | Descending steps, mirror circuit, final light crossing |

All 630 columns are measured horizontally across the three levels, including jump gaps. The terrain is stored in the scenes as editable Grid / Tilemap cells, with TilemapCollider2D and CompositeCollider2D. Expand the numbered puzzle groups in the Hierarchy to inspect prefab instances. Local coordinates, IDs and group numbers link the interactive objects. Keep these values consistent when editing.

## Controls

| Key | Action |
| --- | --- |
| A / D or arrows | Move |
| Space | Jump, hold to jump higher |
| F | Hold to illuminate hidden platforms and repel shadows. Release to recharge. |
| E | Turn mirrors, activate timed gates and enter a portal |
| R | Return to the last checkpoint |
| Esc | Pause, view the illustrated controls or go back |

Three hearts per attempt. Collect golden leaves for the chapter score. Pick up the large seed before entering the exit. The current chapter, checkpoint and leaves are stored locally. Restarting or selecting a chapter replaces the current checkpoint. Change Turkish / English in the main menu.

## Implementation

- PipMotion.cs controls a dynamic Rigidbody2D, variable-height jumps, a short jump buffer and animated sprite frames.
- Relic.cs stores object type, puzzle group and initial position for prefab instances.
- FinderGame.cs manages puzzle conditions, damage, checkpoint recovery and scene changes.
- FinderEffects.cs controls the lantern Light2D, parallax, particles, audio and camera.
- FinderMenus.cs draws the bilingual menus and pause controls. FinderCues.cs displays prompts at interactive objects and shows damage, gate timers and lantern charge.
- Editor/FinderBuild.cs contains the level authoring and Windows build routines. Regenerating levels overwrites the authored Finder scenes. Normal play and builds use the saved scenes directly.

## Credits and disclosure

Project by Oğuz (OguzzTok). OpenAI Codex generated code, level designs, procedural illustrations and documentation from the student's brief. The visual concept used Imagegen. Music and effects were made with OpenAI Sound. See [ASSET_PROVENANCE.md](ASSET_PROVENANCE.md) and [the Turkish technical notes](Docs/Teknik-Notlar.md).
