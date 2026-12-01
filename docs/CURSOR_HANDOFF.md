# Project Clover — Cursor handoff

Prepared November 30, 2026. Read this document and visually inspect all six linked images before implementing.

## November 30, 2026 implementation update

The first village corner is now implemented on `feat/first-village-art`. Blender 5.3 generates the editable rabbit source and FBX. The scene includes keyboard, gamepad, and touch movement, camera follow, Idle/Walk switching, and a complete five-clover errand from Saffron the cat shopkeeper with a Daisy Pin reward. Quest, collectible, reward, and player-position progress persist through `CloverSaveSystem`; a pause menu provides volume, resume, and confirmed New Game controls. Start with [the current art pipeline and limitations](design/ART_PIPELINE.md); the original plan below remains useful design context but its statements that implementation has not started are historical.

## Objective and current authorization

Build a 3D cozy adventure and life simulation game in Unity, targeting iPhone first. Project Clover is a development codename, not a final commercial name. The user approved the asset plan below and asked to implement the first visual milestone. That milestone now exists; continue from the implementation update above.

**Next deliverable: one polished village corner containing the reference rabbit, a cottage, shopfront, stone path, pond, bridge, and reusable vegetation/props.** Match the supplied art rather than inventing a different style or stopping at generic primitive placeholders. Establish reusable production assets and a visually verified scene before expanding into a full world.

The immediate scope is the visual milestone. Character locomotion, touch controls, dialogue, collection, inventory, and saving are future gameplay work unless the user extends this scope. Do not introduce monetization, multiplayer, authentication, or a backend now. Do not turn this Unity project into a website.

## Repository and working directory

- Remote: https://github.com/cwsnodgras21-lang/Project-clover
- Branch: `main`; verified baseline commit: `f610386` (initial Unity project and tests).
- This handoff and six concept images are a subsequent documentation commit.
- On the current Windows machine, open this exact folder as the Cursor workspace and Unity project:

```text
C:\Users\cwsno\Documents\Codex\2026-11-30\we-are-starting-project-clover-a\Project-clover
```

**Do not work inside the nested `Project Clover/` directory.** The user accidentally created a second Unity project there using 6000.6.11f1. It is untracked, excluded from the handoff commit, and was removed from Unity Hub's list without deleting its files. Preserve it; do not stage it. The correct Hub entry is `Project-clover`, using 6000.3.29f1. Avoid broad `git add .` while the accidental project exists; stage intended paths explicitly.

Check status before editing, preserve user changes, and create a feature branch such as `feat/first-village-art`. Record verification and screenshots with each milestone. Do not assume permission to purchase assets, use paid generation services, provision cloud accounts, or publish unrelated changes.

## Verified environment and baseline

- Windows 11 Pro, 64-bit; Unity Personal license successfully used for batch import and tests.
- Pinned Unity editor: **6000.3.29f1**.
- Executable: `C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Unity.exe`.
- Other installed editors: 6000.3.27f2 and 6000.6.11f1. Do not silently upgrade.
- 6000.3.29f1 includes iOS and Android support and Windows standalone Mono support. Android SDK/NDK/OpenJDK are present.
- Universal 3D template; URP 17.3.0; Input System 1.20.1; Test Framework 1.6.0. Manifest and lockfile are tracked.
- Git, PowerShell, Python 3.12, Visual Studio Community and .NET SDK are installed. Blender was **not found on PATH**; its installation elsewhere was not investigated. Do not assume Blender or a Unity MCP integration is available.
- iPhone-only target, IL2CPP, version 0.1.0. Provisional application ID: `com.cwsnodgras21.projectclover`.
- Initial scene: `Assets/Scenes/SampleScene.unity`, still the template scene. No custom rabbit, village assets, animations, or gameplay have been built.
- Mobile render assets already exist in `Assets/Settings`; iPhone uses the template's mobile quality profile.
- Existing generated caches and local verification artifacts are ignored by Git.

The user has **no Mac**. Continue development and local validation on Windows. Final native iPhone compilation/signing will need a cloud Mac/build service and Apple signing setup later. Neither is provisioned. Do not claim Windows Editor results establish iPhone performance.

## Visual source of truth — inspect all six

These PNGs are concept references, not ready-to-import 3D models or orthographically exact production drawings. Keep originals under `docs/design/concept-art/`; do not import the full sheets into runtime Assets just to decorate the game.

| Reference | Role |
| --- | --- |
| [01-character-turnaround.png](design/concept-art/01-character-turnaround.png) | Cream floppy-eared rabbit, oversized head, short limbs, straw hat with daisy, pink jacket, green skirt, brown backpack; front/side/rear views and six expressions. |
| [02-village-concept.png](design/concept-art/02-village-concept.png) | Village composition: rounded cottages, shop, central tree, benches, pond, arched bridge, stone paths, terraces, distant windmill and waterfalls. |
| [03-items-and-props.png](design/concept-art/03-items-and-props.png) | Berries, flowers, resources, tools, crates/barrels/baskets, signage, lamps, seating, tables and umbrella. |
| [04-gameplay-concept.png](design/concept-art/04-gameplay-concept.png) | Gameplay-height camera, player-to-building scale, clear path, NPC composition, foreground framing and highlighted clover/acorn collectibles. |
| [05-nature-assets.png](design/concept-art/05-nature-assets.png) | Six tree families, clustered bushes and flowers, grasses/clover, mossy rocks, mushrooms, logs/stumps, reeds/lilies, pond, waterfall and bridge. |
| [06-buildings-and-modular-parts.png](design/concept-art/06-buildings-and-modular-parts.png) | Cottage/shop/workshop/café/greenhouse families and reusable walls, gables, roofs, doors, windows, awnings, trim, planters and chimneys. |

### Approved starting interpretation

- Rounded storybook/toy-like forms, warm cream plaster and honey-colored timber, lush foliage, pastel pink/blue/lavender accents, green foundations.
- Characters: roughly 2–2.5 heads tall excluding hat as a starting modeling guide, not a measured specification. Large cheeks/head, floppy ears, short body, mitten hands, small feet. Match silhouette before adding detail.
- Use **image 01 as the initial rabbit authority**. Image 04 conflicts with it through blue clothing and a rear hat bow; treat those as potential later variants, not accidental changes to the initial outfit.
- Curved rooflines, thick rounded frames, arched doors, substantial eaves and timber. No thin sharp realistic construction.
- Build foliage from rounded masses and deliberate silhouette leaves/petals. Preserve lush composition without modeling every leaf from the render.
- Matte plaster/fabric, warm leather/wood, gentle fruit gloss. Suggest plushness with shading; avoid actual fur shells and cloth simulation in the first milestone.
- Pale lavender-gray stone, rounded banks/cliffs, irregular stepping stones, legible terrain transitions.
- Warm daylight and soft ambient fill. Keep foreground paths/player readable. Concept depth of field is not a requirement for gameplay.
- Reserve strong gold/sparkles for interactions. Many props reuse the daisy motif.

## First milestone implementation order

1. Establish a scene scale, camera reference, palette and shared material samples. Start with a 0.5 m architectural grid and finer trim increments; choose and document character scale/door clearance.
2. Produce representative assets: rabbit, cottage, tree, flower clump, rock, basket. Check them together at actual gameplay distance.
3. Finish the rabbit silhouette, clothing, hat/backpack, facial expressions, rig and basic idle/walk animation previews. Use clean attachment sockets. Do not add a full gameplay controller just to preview animations.
4. Create compatible cottage/shop wall and roof families. Curved roofs need deliberate matching sections/endcaps rather than arbitrary stretching.
5. Create the ground/path/bank kit and place the pond and bridge with simple reliable collision.
6. Assemble the village corner with reusable prefabs and mobile-conscious lighting/materials. Save actual scene/prefab/mesh/material assets, not only a screenshot or a runtime script that spawns primitives.
7. Visually review screenshots from the gameplay camera and asset closeups against references 01, 02, 04 and 06. Iterate on composition, silhouette, color and scale.
8. Run compilation/tests, report measured scene complexity and remaining issues, commit the intended changes.

If a procedural modeling approach is useful, retain readable generation source and save stable editable mesh/prefab outputs. Procedural primitives can be blockout tools, but a collection of unrefined spheres/cubes is not the accepted visual finish. If available tooling cannot produce the required quality, state the limitation and identify the specific missing asset work rather than claiming completion.

## Asset development backlog

Counts are initial scopes, not an inventory of every item in the pictures.

| Priority | Package | Initial scope and acceptance |
| --- | --- | --- |
| P0 | Art standards | Scale reference, door clearance, pivots, grid, palette, 6–8 shared material families. Character/door/bench/tree must look consistent together. |
| P0 | Rabbit | Body/outfit, detachable hat/backpack, rig, six expressions. Idle/walk/run/interact/collect/wave animation backlog; prioritize idle/walk for visual milestone. Avoid accessory clipping. |
| P0 | Architecture | Approximately 18–24 modules: walls/corners/gables, curved roof sections/endcaps, trim, doors/windows, chimney/awning/sign. Assemble cottage and shop without visible seams. |
| P0 | Terrain | Grass/dirt surfaces, 4 stepping stones, 4 cliff/bank pieces, 3 rocks, stairs. Continuous walkable path. |
| P0 | Nature | 2 tree silhouettes, 2 bushes, 3 flower clumps, grass/clover, reeds, lily pad/flower. Controlled variations, not unique materials per instance. |
| P0 | Props | Fence/post/gate, bench, planter, crate/barrel/basket, lantern/signboard, bridge. Shared materials and consistent placement pivots. |
| P0 | Collectible art | Clover, acorn, berry cluster and restrained sparkle. Art only initially; collectible logic is later gameplay scope. |
| P0 | Water/lighting | Pond surface, bank treatment, simple ripples, daylight setup. No costly real-time reflection dependency. |
| P1 | Buildings | Workshop, café, greenhouse, mailbox/furniture variants using the established kit. |
| P1 | Nature expansion | Remaining trees/flowers, mushrooms, stump/log, waterfall. Reuse source pieces and LOD patterns. |
| P1 | Tools/resources | Watering can, shovel, net, fishing rod; wood/stone/crystal/cloth/honey. Pair final rig grips/animations with later gameplay. |
| P1 | NPCs | Cat and one contrasting species; shared animation conventions where anatomy permits. |
| P2 | Expansion | Windmill, interiors, seasonal sets, additional outfits and NPCs. |

## Asset creation and import workflow

Preferred workflow is Blender source models -> explicit FBX exports -> Unity materials/prefabs. Check installed tools first. Keep source models in a clearly documented art-source directory outside runtime Assets, exports inside Assets, and preserve reproducibility. Small reference PNGs are ordinary Git files; consider Git LFS deliberately for large future binary source files, not an automatic dependency for this milestone.

Use selective sculpt-to-texture baking for straw weave, leather stitching, timber grain and small roof detail. Preserve larger silhouette details as geometry. Combine roof tiles per section and leaves/petals per foliage cluster for runtime; don't give every petal a GameObject. Keep doors, moving parts and swappable accessories separate.

Use shared atlases/trim sheets by family, sensible UVs, consistent texel density, applied transforms, documented axis/scale conversion, clean pivots and simple colliders. Include LODs with each large asset and confirm normals/shadow behavior in Unity. Repeated meshes/materials should be reusable; avoid indiscriminate unique material creation. Keep lightmap UV requirements in mind where baking is used.

An asset is complete when its source/export, Unity import, material, prefab, LOD/collider (where appropriate), and visual check all work together. Do not use the concept image sheets as substitutes for 3D geometry.

## Provisional iPhone budgets

These are initial authoring targets, not measured device limits. Minimum iPhone model is undecided. Target stable 30 fps initially; 60 fps may be an optional higher-device tier.

| Asset | Near-camera triangle target |
| --- | ---: |
| Rabbit including outfit/accessories | 8,000–15,000 |
| NPC | 5,000–10,000 |
| Assembled cottage/shop exterior, excluding surrounding vegetation | 8,000–20,000 |
| Tree | 2,000–5,000 |
| Bush/flower clump | 150–800 |
| Ordinary prop | 100–1,500 |
| Bridge/hero prop | 2,000–5,000 |

- Evaluate whole-scene visible geometry, draw calls/materials, shadow passes, texture memory and overdraw; per-asset counts alone are insufficient.
- Start with URP Forward, a restrained daylight setup, limited real-time shadow distance and baked static lighting/probes where appropriate.
- Prefer opaque foliage clusters when practical; avoid dense stacks of transparent leaf cards.
- Use 512–1024 textures for small assets and 1024–2048 for hero/shared sets initially. Use iOS ASTC overrides and inspect pastel gradients/face quality.
- Lanterns can be emissive without each casting real-time light/shadows.
- Simple water color/normal animation/foam first; defer reflection/refraction and elaborate particles.
- Greenhouse transparency is a separate performance risk. Avoid many stacked glass/foliage surfaces.
- Reduce foliage/decoration by distance and provide LODs. Only necessary objects need collision.
- No iPhone performance claims until an actual signed device build is profiled, including sustained thermal behavior.

## Existing automation and verification

Read `README.md`, `scripts/Verify-Unity.ps1`, and `Assets/ProjectClover/Editor/ProjectAutomation.cs`.

Run from the repository root, with this project closed in Unity (other projects may remain open):

```powershell
pwsh -NoProfile -File ./scripts/Verify-Unity.ps1
```

Individual tasks: `Compile`, `EditMode`, `PlayMode`, `Configure`, `ExportIOS`.

```powershell
pwsh -NoProfile -File ./scripts/Verify-Unity.ps1 -Task Compile
pwsh -NoProfile -File ./scripts/Verify-Unity.ps1 -Task EditMode
pwsh -NoProfile -File ./scripts/Verify-Unity.ps1 -Task PlayMode
```

Use `-UnityPath` or `UNITY_EDITOR_PATH` for nonstandard editor installs. Default timeout is 20 minutes per process. Logs/XML live in ignored `Artifacts/`. Tests omit `-quit` so asynchronous runs finish; PlayMode retains graphics. The script fails on timeout/nonzero exit/missing completion marker/missing results/empty or failing tests.

Last successful baseline run on November 30: compilation passed; **3 EditMode tests passed; 1 PlayMode test passed**. This verifies project configuration and the template scene/camera, not future village assets or gameplay. iOS export exists but has not been tested. No remote CI runner is provisioned.

Important coupling: `ProjectAutomation.StartupScene`, `Configure()`, `EditorBuildSettings`, and `StartupSceneTests` currently use `Assets/Scenes/SampleScene.unity`. If making a new village scene the entry point, update all relevant references coherently. Do not blindly run `Configure` after custom scene changes: it resets enabled build scenes to its startup-scene constant.

Do not terminate an editor containing unsaved user work to run batch commands. Inspect active process paths/project locks; coordinate or use an isolated checkout when needed. Commit Unity-generated `.meta` files with their assets. Preserve existing tests, extending them with meaningful scene/prefab/interaction checks as those features are added.

## Definition of done for this milestone

- The correct Unity project opens in 6000.3.29f1 and shows the saved village-corner scene.
- Rabbit, cottage, shopfront, path, pond, bridge, foliage and props visibly derive from the six concepts, with reusable prefab/material assets.
- Rabbit reference inconsistencies are resolved as documented, with no silent redesign.
- Scene can enter Play Mode without missing references or project script errors.
- Compilation and applicable EditMode/PlayMode suites pass; results and screenshots are reported.
- Triangle/material/texture/LOD decisions are recorded; unmeasured iPhone performance is explicitly labeled.
- Source files and intended assets are committed; caches, accidental nested project, signing material and credentials are excluded.
- Remaining production polish, animations, device validation and gameplay work are listed honestly.

## Suggested first Cursor prompt

> Read docs/CURSOR_HANDOFF.md and README.md, then visually inspect all six PNGs in docs/design/concept-art/. Continue the approved first visual milestone in the existing Unity 6000.3.29f1 project. Inspect tools and Git state, create a feature branch, preserve unrelated files, and work through the implementation and verification steps. Match the concept art using reusable 3D assets and mobile-conscious materials; do not stop at generic primitives or a plan. Do not use the accidental nested Project Clover directory. Show progress screenshots, run the Unity checks, and report what is complete versus still unverified. Ask only for a concrete missing dependency or decision that blocks useful work.
