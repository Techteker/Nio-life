# NEO LIFE — PINOC Asset Registry

Use the PINOC web app at https://viggle.ai/pinoc/app to preview the assets. The signed CDN URLs are temporary, so this file stores stable asset IDs only.

## Character
- Astra / Cat Elf Girl
- Asset ID: `78cddfe4-ba3d-4393-be8f-02ad5a4ff7e2`
- Recommended first Android test: `performance` tier (16,000 splats).
- For the Unity Splat Engine, use the character's supported `.vsplat` asset format.

## Starter environment
- NEO LIFE — Neo City Starter District
- Asset ID: `ea1bca81-2db0-5463-9f7c-2682496e605e`
- Format: SPZ Gaussian splat
- Down axis: `-y`
- This is a splat scene, not a terrain mesh. It requires the Viggle Splat Engine.

## Free curated motion clips
All eight clips below were taken from PINOC's free curated library; no generation credits were charged. Each motion is a skeleton-only clip (no character mesh).

| Clip | Asset ID |
|---|---|
| Walking | `32d71c7f-e88a-4d1f-9c0c-1fde2da5f060` |
| Running | `32c1d7ba-29d6-466c-a2bc-56ff17ca4d1a` |
| Jump | `08872e23-d695-493d-8c03-cb595cd55e9c` |
| Standing Idle | `1cbf45b5-5abe-4a88-97cd-a1a21da60d7b` |
| Crawl Forward | `d20f26a8-07a6-4bb1-a26a-e949c333cf80` |
| Swim Forward | `1796a25e-4e9f-4117-9e61-f02eed5e3cca` |
| Cast Spell Forward | `6dfd60de-5ccd-4bc4-b7d9-87a7dd624f68` |
| Wave Hello | `fcd078a0-2ea4-4be6-a395-9946b57f865d` |

## Unity motion import
For these PINOC characters, request the `splat-skeleton-fbx` export from PINOC. Use Viggle Splat Engine Unity package version 0.2.2 or later. Import the FBX with:
- Rig > Animation Type: Generic
- Avatar Definition: No Avatar
- Set the character splat Rig Mode to Generic too.

Do not use Humanoid mode for these face-enabled clips; it drops facial bones. For standard non-splat rigs, use the Mixamo FBX export instead.

## Current limitations
- Astra is the only character asset currently present. Snake and Dragon visuals still need their own assets.
- Neo City is a single Gaussian-splat reconstruction, not a fully walkable mesh-based open world. Gameplay collision, roads, buildings and navigation meshes need a separate conventional environment layer or custom collision setup.
- Signed download links expire. Fetch fresh links from PINOC when downloading; never commit temporary URLs or private credentials to GitHub.
