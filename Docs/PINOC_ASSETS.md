# NEO LIFE — PINOC Asset Register

## Astra character
- Display name: Cat Elf Girl (Astra)
- PINOC asset ID: `78cddfe4-ba3d-4393-be8f-02ad5a4ff7e2`
- Gaussian-splat character (.vsplat), 131,072 source splats.
- Suggested first Android test: performance tier (16,000 splats, approx. 440 KB); compare balanced (32,000) after profiling.
- Requires Viggle Splat Engine for Unity. This is not an FBX/GLB mesh.

## Neo City starter environment
- PINOC asset ID: `ea1bca81-2db0-5463-9f7c-2682496e605e`
- Raw Gaussian-splat scene (.spz); down axis is `-y`.
- Scene uses arbitrary units. Measure its ground scale before aligning player/collider dimensions.
- Requires Viggle Splat Engine for Unity; it is not a terrain mesh or NavMesh.

## Free curated animation clips
All eight clips were taken from PINOC's free curated library; zero credits charged. Each has a skeleton-only export (no character mesh).

| Clip | PINOC asset ID |
|---|---|
| Walking | `32d71c7f-e88a-4d1f-9c0c-1fde2da5f060` |
| Running | `32c1d7ba-29d6-466c-a2bc-56ff17ca4d1a` |
| Jump | `08872e23-d695-493d-8c03-cb595cd55e9c` |
| Standing Idle | `1cbf45b5-5abe-4a88-97cd-a1a21da60d7b` |
| Crawl Forward | `d20f26a8-07a6-4bb1-a26a-e949c333cf80` |
| Swim Forward | `1796a25e-4e9f-4117-9e61-f02eed5e3cca` |
| Cast Spell Forward | `6dfd60de-5ccd-4bc4-b7d9-87a7dd624f68` |
| Wave Hello | `fcd078a0-2ea4-4be6-a395-9946b57f865d` |

## Unity integration notes
1. Install Viggle Splat Engine Unity package version 0.2.2 or later: https://viggle.ai/pinoc/app/plugin
2. Import Astra's performance or balanced VSplat and Neo City's SPZ using the plugin workflow.
3. Measure Neo City's ground scale and align the player controller and camera.
4. For Astra's splat skeleton, request the `splat-skeleton-fbx` format for each motion in PINOC. Import FBX as Generic, Avatar Definition = No Avatar; set the splat character Rig Mode to Generic. Humanoid mode drops facial bones.
5. The ordinary Mixamo FBX/GLB formats are for standard rigs and general retargeting; they are not the face-enabled splat skeleton export.
6. Profile on a real Android device; current controller values are a prototype baseline, not a performance guarantee.

## Current scope
The repository contains third-person movement, mobile joystick input, camera follow, and Human/Snake/Dragon movement-mode switching. These scripts do not yet render the splat assets, implement the full open world, or prove animation playback/retargeting.

Astra is the only PINOC character asset currently present. Snake and Dragon visual forms still need to be generated or supplied and then connected to the form switcher.


## Animator Controller contract
The gameplay controller writes these exact Animator parameters:
- `Speed` (Float): zero for idle; increasing value for walk/run blend.
- `IsGrounded` (Bool): CharacterController grounded state.
- `VerticalSpeed` (Float): vertical movement speed.
- `Form` (Int): 0 Human, 1 Snake, 2 Dragon.
- `IsFlying` (Bool): true while Dragon form has vertical flight input.
- `Jump` (Trigger): fired when a grounded Human jump starts.

Set Animator **Apply Root Motion = Off**. The CharacterController is authoritative for position and movement; imported animation clips should be visual-only. Create transitions and blend trees in a Unity Animator Controller; this repository does not yet contain a generated .controller asset.

## Suggested clip assignment
| Gameplay state | PINOC clip |
|---|---|
| Idle | Standing Idle |
| Walk | Walking |
| Run | Running |
| Human jump | Jump |
| Snake crawl | Crawl Forward |
| Swim | Swim Forward |
| Spell cast action | Cast Spell Forward |
| Greeting emote | Wave Hello |

The eight exports are skeleton-only. Export each as `splat-skeleton-fbx`, import as Generic with Avatar Definition = No Avatar, and configure the splat rig as Generic using Viggle Splat Engine. Confirm bone mapping and facial-bone playback before building the final Animator Controller. Do not assume ordinary Humanoid retargeting will preserve Astra's face rig.
