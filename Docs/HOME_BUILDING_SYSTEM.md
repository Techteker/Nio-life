# NEO LIFE — Home Building & Furniture Placement

This module adds the first server-backed home-layout workflow. It is a gameplay foundation, not a finished 3D house scene or tested Android build.

## Existing database reuse
- Reuses `player_homes`, `player_inventory`, `store_catalog`, and `world_regions`.
- No separate furniture ownership table is introduced.
- Existing homes are unique per player and region.
- A home layout is JSON with a `placements` array. Each placement stores `placement_id`, `item_id`, `x`, `y`, `z`, and `rotation_y`.

## Security and database
- `player_homes` is now read-only to authenticated clients; its SELECT policy only exposes the current player's homes.
- Direct client INSERT/UPDATE/DELETE access is revoked.
- `home-save` verifies the Supabase Auth JWT and derives the user ID from the verified user.
- The server-side database routine validates that the region is available, layout is an object with at most 100 placements, each item is an available furniture/decoration catalog item, and the player owns enough copies for every placed instance.
- Position bounds are x/z -50..50 and y -1..10; rotation must be 0..359 degrees.
- The private SECURITY DEFINER implementation has an empty search_path; its public wrapper is SECURITY INVOKER and callable only by service_role.
- The Edge Function source is committed but not deployed. Keep JWT verification enabled when deploying.

## Unity scripts
- `Assets/Scripts/Backend/NeoLifeHomeClient.cs`: loads the signed-in player's home for a region and saves a layout through `home-save`.
- `Assets/Scripts/Homes/NeoLifeFurniturePlacementController.cs`: loads saved placements, checks local inventory before placement, raycasts to a build surface, snaps to a grid, rotates in 90-degree steps, confirms/cancels/removes placements and saves.
- `Assets/Scripts/Homes/NeoLifeHomeBuildingUI.cs`: owned furniture picker and UI button callbacks.

## Unity setup
1. Copy the new scripts into a Unity 6 project.
2. Add `NeoLifeHomeClient` to the backend manager and assign the same Supabase Config and Auth client used elsewhere.
3. Assign `NeoLifeInventoryClient` and `NeoLifeHomeClient` to `NeoLifeFurniturePlacementController`.
4. Add furniture prefab entries with exact catalog IDs:
   - `cozy_sofa`
   - `flower_lamp`
   - `garden_planter`
   - `lavender_wallpaper`
5. Create a walkable house floor with a Collider and a dedicated build-surface layer. Set that layer in `buildSurfaceMask`.
6. Set the camera to the build camera; its screen center ray is used for placement. Configure a reasonable `maxBuildDistance`.
7. Create a Scroll View and row prefab with item-name Text, owned-count Text and a Select Button. Attach `NeoLifeFurniturePickerRowUI`.
8. Add `NeoLifeHomeBuildingUI` to the home panel and assign inventory client, placement controller, Scroll View Content, row prefab and status Text.
9. Connect UI buttons to `LoadHome()`, `Open()`, `Close()`, `ConfirmPlacement()`, `RotateFurniture()`, `CancelPlacement()`, `RemoveLastFurniture()`, and `SaveHome()`.
10. Deploy `home-save` with JWT verification enabled before testing cloud saves.

## Current limitations
- The current furniture catalog records have empty `asset_key` values. Real Unity prefab models must be created and assigned to the picker/controller; database records alone do not render furniture.
- The starter catalog currently has four furniture/decoration entries: Cozy Sofa, Flower Lamp, Garden Planter and Lavender Wallpaper.
- This first version supports position and Y rotation only. It does not yet support scale editing, wall snapping, room construction, multiple floors, collision overlap validation, furniture physics, undo history, or drag-to-move existing furniture.
- The server validates ownership and broad coordinate bounds, but it does not validate the exact physical floor footprint, room geometry or overlap. Client raycast/grid snapping is convenience logic, not authoritative anti-cheat.
- The placement preview uses the screen-center ray. A mobile touch-to-place ray from a dedicated reticle can be added to the final mobile build.
- No Unity compile, Editor play-mode test, Android test or live Edge Function test has been performed.
