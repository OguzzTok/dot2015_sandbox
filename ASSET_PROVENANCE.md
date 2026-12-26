# The Finder • Content record

This game was developed with generative AI assistance. The student set the brief, selected the gameplay and visual direction, named the project and approved development. Codex implemented the game, built levels and prepared the assets and tests.

| Files | Origin |
| --- | --- |
| Assets/Finder/Art/*.png | Original paths, shapes, gradients and seeded layouts rendered by the project's drawing script. Pip uses 14 frames. No external sprite sheets, textures or font files were imported. |
| Assets/Finder/Art/Title.png | Custom lettering drawn as geometric strokes and leaves. |
| Assets/Finder/Resources/Ink | Custom keycaps, prompt shapes, canopy and HUD symbols drawn with Tools/interface.cjs. |
| Assets/Finder/Audio/Track0–2.wav | Generated for the forest, ruins and depths with OpenAI Sound. Each piece is 48 seconds long. |
| Assets/Finder/Resources/Fx0–6.wav | Trimmed, level-adjusted cuts from an original OpenAI Sound effects session for this game. Some sounds reuse different regions of the same take. |
| Assets/Finder/Tiles, Prefabs and scenes | Built in Unity with the project's C# editor code. |
| Docs/Gameplay.png | Screenshot of the running Windows game. |

The concept illustration was generated with Imagegen and used as a design guide. No part of that bitmap is used as a sprite. The artwork generator in Tools uses the Canvas API via @napi-rs/canvas. This development dependency is not shipped in the player. Unity, its built-in UI font, runtime libraries, package shaders and original template files are technical dependencies under their respective terms. The game does not import third-party game asset packs, recordings or game templates. The repository's existing license is retained.

## Audio direction

Original instrumental loop briefs used a quiet, 80 bpm pulse. The forest pairs plucked strings with flute, the aqueduct uses marimba and low strings, and the depths use glassy bells and soft piano. The effects prompt requested separate jump, pickup, lantern, impact, stone, reward and footstep cues.
