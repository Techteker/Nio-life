# NEO LIFE — PINOC asset register

## Astra character
- PINOC asset ID: 78cddfe4-ba3d-4393-be8f-02ad5a4ff7e2
- Gaussian-splat character (.vsplat), 131,072 source splats.
- Suggested Android starting tier: performance (16,000 splats, approx. 440 KB); compare balanced (32,000) after profiling.
- Requires Viggle Splat Engine for Unity. This is not an FBX/GLB mesh.

## Neo City starter environment
- PINOC asset ID: ea1bca81-2db0-5463-9f7c-2682496e605e
- Raw Gaussian-splat scene (.spz); down axis is -y.
- Scene uses arbitrary units. Measure its ground scale before aligning player/collider dimensions.
- Requires Viggle Splat Engine for Unity.

## Free curated animation clips taken
These are armature-only GLB clips (no character mesh). They are not yet retargeted or bound to Astra's splat skeleton. All were taken free; zero credits charged.

| Clip | PINOC asset ID |
|---|---|
| Walking | 32d71c7f-e88a-4d1f-9c0c-1fde2da5f060 |
| Running | 32c1d7ba-29d6-466c-a2bc-56ff17ca4d1a |
| Jump | 08872e23-d695-493d-8c03-cb595cd55e9c |
| Crawl Forward | d20f26a8-07a6-4bb1-a26a-e949c333cf80 |
| Swim Forward | 1796a25e-4e9f-4117-9e61-f02eed5e3cca |
| Cast Spell Forward | 6dfd60de-5ccd-4bc4-b7d9-87a7dd624f68 |
| Wave Hello | fcd078a0-2ea4-4be6-a395-9946b57f865d |

## Unity integration notes
1. Install the Viggle Splat Engine Unity package: https://viggle.ai/pinoc/app/plugin
2. Import Astra's performance or balanced VSplat and Neo City's SPZ using the plugin workflow.
3. Measure Neo City's ground scale and align the player controller and camera.
4. Import the animation GLBs. They need compatible skeleton retargeting or Viggle splat-skeleton motion conversion before they can animate Astra. A standard Unity Animator should not be assumed to drive a VSplat.
5. Profile on a real Android device; current controller values are a prototype baseline, not a performance guarantee.

## Current scope
The repository contains basic third-person movement, mobile joystick input, form switching, and camera-follow scripts. These scripts do not yet render the splat assets, implement the full open world, or prove animation retargeting.
