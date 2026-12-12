# NEO LIFE — Vehicle Garage & Driving

## Included source
- `NeoLifeGarageClient`: authenticated garage read and server-side register/activate/park/rename/customize requests.
- `garage-action` Edge Function: validates the Supabase user JWT and derives the player ID from the verified user.
- `NeoLifeVehicleDriveController`: WheelCollider/Rigidbody driving with mobile-callable throttle, steering and brake methods.
- `NeoLifeVehicleEnterExit`: proximity-based enter/exit and driver visibility handling.

## Database behavior
- A vehicle can only be registered if the player owns it in `player_inventory` and the number of registered copies is below owned quantity.
- Only one vehicle per player can be active.
- Authenticated clients can read their own garage but cannot directly insert/update/delete garage rows.
- Garage mutations run through the service-role-only RPC called by the authenticated Edge Function.
- Supported customization keys: `paint`, `wheel_style`, `decal` (short strings).

## Unity setup
1. Add `NeoLifeGarageClient` to a persistent backend object; assign the same Supabase config and auth references used by the shop.
2. Deploy `supabase/functions/garage-action` only when ready; keep normal JWT verification enabled because this function accepts the user's Supabase access token.
3. Register a purchased vehicle by calling `RegisterPurchasedVehicle(itemId)`. Example catalog IDs currently seeded: `neo_city_scooter` and `cloud_runner_car`.
4. Create a vehicle prefab with Rigidbody, four WheelColliders, visible wheel meshes and a body collider. Assign front wheels, driven wheels and all wheels to `NeoLifeVehicleDriveController`.
5. Add `NeoLifeVehicleEnterExit`; assign driver seat and exit point transforms. Call `TryEnter(playerController)` from an interact prompt and `Exit()` from a mobile exit button.
6. Connect mobile UI pointer-down/up to `SetThrottle(1/0)`, `SetSteering(-1..1)`, and `SetBrake(true/false)`. Reset controls on pointer-up.
7. Add `NeoLifeVehicleGarageController`, assign the garage client, player, spawn point and item-ID-to-prefab mappings. It loads the garage, registers purchased vehicles, activates/parks them, spawns the active prefab and forwards mobile driving inputs. A visual garage menu still needs to be built in the Unity scene.

## Current limitations
- The two seeded vehicle catalog entries have empty `asset_key`; no vehicle meshes/prefabs exist in the repository yet.
- This is a vehicle physics and ownership foundation, not a finished driving game: no traffic AI, fuel, damage, garages as 3D buildings, paint-shop UI, wheel mesh animation, camera switch, collision/handling tuning or multiplayer synchronization.
- No Unity Editor compile, play-mode test or Android performance test has been run.
- The Edge Function source is committed but not deployed. Do not expose the Supabase service-role key in Unity.
