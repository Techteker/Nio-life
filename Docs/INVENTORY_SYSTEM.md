# NEO LIFE — Inventory System

This is the first source-code and database foundation for player inventory. It is not a finished Unity scene, prefab, or tested build.

## Added source
- `Assets/Scripts/Backend/NeoLifeInventoryClient.cs`: loads the available store catalog and the signed-in player's inventory; sends pickup/equip/unequip/use actions to the inventory Edge Function.
- `Assets/Scripts/World/NeoLifeItemPickup.cs`: trigger-based world pickup. The Unity object sends only its configured pickup ID; it does not send an item quantity or reward value.
- `Assets/Scripts/Inventory/NeoLifeInventoryUI.cs`: reusable inventory panel and row binder using legacy Unity UI Text and Button components.
- `supabase/functions/inventory-action/index.ts`: validates the user's Auth JWT and calls the service-role-only database function.

## Database changes
- Reuses `store_catalog` and `player_inventory`; no duplicate player inventory table was created.
- Adds `store_catalog.is_stackable` and `store_catalog.max_stack`.
- Adds `world_item_pickups`, a server-managed allowlist mapping a unique pickup ID to an item, region and quantity. No player/client write access is granted.
- Adds `inventory_action_events` for per-player event UUID idempotency.
- Adds `public.record_inventory_action(...)`, callable only by `service_role`.
- Client access to `player_inventory` remains read-only. Authenticated clients cannot directly insert or update inventory rows.

## Actions and validation
- **pickup**: accepts a configured active pickup ID, reads item and quantity from the database, then adds the item to the player's inventory up to its catalog max stack.
- **equip / unequip**: requires the item to be owned. Only outfit, cosmetic and tool catalog types can be equipped. Equipping one item unequips the previous item of the same item type.
- **use**: only works for catalog items with item type `consumable`; decrements one unit and removes an empty inventory row.
- Each action uses a fresh event UUID. Replaying an already-recorded event returns `already_processed` rather than applying the action twice.
- The Edge Function derives the player ID from the verified Auth JWT. The client cannot choose another player's ID or set the item quantity/reward.

## Unity setup (manual)
1. Copy the repository's `Assets/Scripts` into a Unity 6 project.
2. Add `NeoLifeInventoryClient` to the Backend manager. Assign the same Supabase Config asset and Auth client used by the other backend scripts.
3. Create an inventory Canvas panel with a Scroll View. Assign its Content Transform to `rowsRoot`.
4. Create a row prefab with two legacy UI Text fields (item name and details) and one Button with a child Text label. Attach `NeoLifeInventoryRowUI` and assign those fields.
5. Add `NeoLifeInventoryPanel` to the panel manager. Assign the Inventory Client, Scroll View Content, row prefab and status Text. Connect the inventory icon to `Open()` and close button to `Close()`.
6. Create world pickup objects with a Collider set to Is Trigger. Add `NeoLifeItemPickup`, assign the Inventory Client and a unique pickup ID. Ensure the player GameObject is tagged `Player`.
7. Before pickup objects can award anything, insert matching rows into `world_item_pickups` from a trusted administrative workflow. Each pickup ID must map to a valid `store_catalog.id` and existing `world_regions.id`. Do not let the Unity client create or modify these rows.
8. Deploy `inventory-action` with JWT verification enabled before testing inventory mutations. The function source is committed, but it has not been deployed.

## Current limitations
- The `world_item_pickups` table is intentionally empty until actual Neo City pickup placements and item rewards are designed. The pickup component will not award an item until its ID is registered.
- The current catalog has 12 starter items, but most `asset_key` values are empty. Database ownership does not create or render a 3D model; assign real Unity/Viggle-compatible assets separately.
- No consumable item is currently seeded, so the Use button will not appear for the current catalog.
- The current UI is a reusable functional controller, not a finished pastel NEO LIFE art-designed prefab. It uses legacy Unity UI Text/Button.
- Equip currently supports one equipped item per item type for outfit, cosmetic and tool. A richer slot model (head/body/accessory/hand) should be added before multiple simultaneous outfit accessories are needed.
- Pickup IDs are static and the database does not yet validate player proximity, one-time world respawn rules, or authoritative server gameplay telemetry. A modified client could report a known pickup ID from anywhere. This is not full anti-cheat.
- No Unity compile, play-mode, Android test, or live Edge Function integration test has been completed.
- The Edge Function is committed but not deployed. Until it is deployed, pickup/equip/unequip/use requests will fail. Do not restore direct client table writes as a workaround.

## Security
- Never put the Supabase service-role key in Unity, Android assets, or public GitHub source.
- The Edge Function verifies the signed-in user and uses server environment secrets.
- Keep `verify_jwt` enabled when deploying.
- Keep `player_inventory` client permissions read-only.
