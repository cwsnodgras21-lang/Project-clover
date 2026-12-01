# Project Clover art pipeline

The first visual milestone is implemented in `Assets/Scenes/CloverVillage.unity`. It contains a rabbit character, cottage, shop, stone paths, pond and bridge, trees, flowers, shrubs, fencing, benches, lamps, produce props, and a custom URP storybook shader. The scene is also playable: keyboard, gamepad, and touch input move the rabbit; the camera follows; locomotion animates; and Saffron the cat shopkeeper offers a five-clover errand with a visible Daisy Pin reward. Quest progress, each collectible, the reward, and player position persist in a versioned JSON save. The assets follow the six images in `docs/design/concept-art/` and are built from original project geometry.

## Rebuild the milestone

Install Unity 6000.3.29f1 and Blender 5.3, close this project in Unity, then run from the repository root:

```powershell
pwsh -File ./scripts/Build-Village.ps1
```

The script regenerates the Unity meshes and scene, exports the rabbit source description, builds `ArtSource/Rabbit/CloverRabbit.blend`, exports its FBX, integrates the rig and controller, captures previews, and runs compilation plus Edit Mode and Play Mode tests. Generated logs and local previews go to `Artifacts/`.

The scene and generated assets are intentionally deterministic. Do not hand-edit a generated mesh, generated scene, or `CloverRabbit.blend` without first moving that work into the authoring code, because the next rebuild will replace it. Rabbit refinements belong in `scripts/build_rabbit_blender.py` until this transitional generator is retired; after that, the `.blend` file can become the primary hand-authored source.

## Current character state

The rabbit is approximately 13,000 triangles and uses eight skinned mesh pieces, an 11-bone generic rig, a capsule collider, a controller, and six clips: Idle, Walk, Run, Wave, Collect, and Interact. The hat and backpack remain separate meshes for later customization. Six named facial blend-shape slots exist, but their current values are neutral; the first procedural expression deformation was rejected because it damaged the imported face. Sculpt and visually approve those expressions in Blender before treating them as finished.

## Performance status

Repeated vegetation and props have near/far LOD meshes and automated triangle-budget checks. This is suitable for an initial composition review, but it is not proof of iPhone performance. Draw calls, overdraw, shader cost, memory, thermal behavior, touch controls, and device frame time have not been profiled. The next art optimization pass should atlas materials where useful, batch repeated foliage, add occlusion/frustum measurements, and profile on the oldest supported physical iPhone.

## Recommended next milestone

Approve or revise this composition, movement feel, and quest presentation first. Then refine the rabbit expressions and animation timing, improve tree silhouettes and terrain transitions, and add a small pause/settings screen with an explicit new-game action. Keep the scope to this village corner until it is pleasant to control and stable on a real device.
