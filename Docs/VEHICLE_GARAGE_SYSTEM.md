# NEO LIFE — Vehicle Garage & Driving

## Included source
- `NeoLifeGarageClient`: authenticated garage read and server-side register/activate/park/rename/customize requests.
- `garage-action` Edge Function: validates the Supabase user JWT and derives the player ID from the verified user.
- `NeoLifeVehicleDriveController`: WheelCollider/Rigidbody driving.
- `NeoLifeVehicleEnterExit`: proximity-based enter/exit; pauses player movement while seated.
- `NeoLifeVehicleGarageController`: loads garage ownership, activates/parks vehicles, spawns mapped prefabs and forwards driving input.
- `NeoLifeVehicleTouchControl`: Unity EventSystem pointer controls for accelerator, reverse, brake and steering.
- `NeoLifeVehicleGarageUI`: basic garage list UI using a reusable Unity UI Button prefab.

## Database behavior
- A vehicle can only be registered if the player owns it in `player_inventory` and the number of registered copies is below owned quantity.
- Only one vehicle per player can be active; activation is serialized per player in the database.
- Authenticated clients can read their own garage but cannot directly insert/update/delete garage rows.
- Garage mutations run through the service-role-only RPC called by the authenticated Edge Function.
- Supported customization keys: `paint`, `wheel_style`, `decal` (short strings).

## Unity setup
1. Add `NeoLifeGarageClient` to a persistent backend object; assign the same Supabase config and auth references used by the shop.
2. Deploy `supabase/functions/garage-action` only when ready; keep normal JWT verification enabled because this function accepts the user's Supabase access token.
3. Register a purchased vehicle by calling `RegisterPurchasedVehicle(itemId)`. Current available catalog IDs: `neo_city_scooter` and `cloud_runner_car`.
4. Create a vehicle prefab with Rigidbody, body collider and four WheelColliders. Assign front wheels, driven wheels and all wheels to `NeoLifeVehicleDriveController`.
5. Add `NeoLifeVehicleEnterExit`; assign driver seat and exit point transforms. Call `TryEnter(playerController)` from an interaction prompt and `Exit()` from a mobile exit button.
6. Add `NeoLifeVehicleGarageController`; assign garage client, player, spawn point and exact item-ID-to-prefab mappings. Call `RefreshGarage()`, then activate a registered vehicle and call `SpawnActiveVehicle()`.
7. For the garage menu, add `NeoLifeVehicleGarageUI` to a panel. Assign a vertical list Transform, a Button prefab with a child legacy Text, a status Text and optional spawn/exit Buttons.
8. For mobile controls, add an EventSystem to the Canvas. Add `NeoLifeVehicleTouchControl` to each UI control object, assign the garage controller and choose its type: Accelerate, Reverse, Brake or Steering. Ensure each control has a raycastable Graphic. Pointer-up resets controls.
9. Connect purchase success to `RegisterPurchasedVehicle(itemId)`; the purchase itself remains handled by the existing Shop system.

## Current catalog
- `neo_city_scooter` — Neo City Scooter, 650 coins, 0 gems.
- `cloud_runner_car` — Cloud Runner, 2200 coins, 25 gems.
- Both entries currently have empty `asset_key`; no vehicle meshes/prefabs exist in the repository yet.

## Current limitations
- The system is an ownership and driving foundation, not a finished driving game: no traffic AI, fuel, damage, 3D garage building, paint-shop UI, wheel mesh animation, vehicle camera switch, saved parking coordinates, collision/handling tuning or multiplayer synchronization.
- No Unity Editor compile, play-mode test or Android performance test has been run.
- The Edge Function source is committed but not deployed. Do not expose the Supabase service-role key in Unity.
