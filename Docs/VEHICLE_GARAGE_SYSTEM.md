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


## Vehicle camera, parking bays and city traffic

### Vehicle camera
- Add `NeoLifeVehicleCameraController` to the Main Camera.
- Add `NeoLifeCameraFollow` to the same camera for normal on-foot play.
- On each vehicle prefab, assign the optional `vehicleCamera` and `playerCamera` references on `NeoLifeVehicleEnterExit`; if left empty, the script tries to find them on `Camera.main`.
- Entering a vehicle disables the on-foot follow camera and switches to the vehicle chase camera. Exiting restores the player follow camera.
- Add a UI Button and connect its OnClick to `NeoLifeVehicleCameraController.CycleView()`. It cycles Chase, Hood and Overhead views.
- Set the camera obstruction mask to world geometry layers; exclude UI and non-obstacle layers.

### Parking bays
- Add a BoxCollider or other Collider to each marked parking space and enable Is Trigger.
- Add `NeoLifeVehicleParkingBay` and assign the scene's `NeoLifeVehicleGarageController`.
- A vehicle must be inside the bay and almost stationary (1.5 km/h or less). The bay requests the existing server-authoritative garage Park action; on success, the vehicle despawns and the garage refreshes.
- This saves the vehicle's parked/active garage status, not its exact world coordinates. Persistent parking coordinates and vehicle re-spawn at a saved bay require a separate database migration and server-side validation.

### Neo City traffic AI
- Create a traffic vehicle prefab with a Rigidbody, a non-trigger body collider and `NeoLifeTrafficVehicleAI`. Use a lightweight collider and tune mass/drag in the Unity Inspector.
- Create empty waypoint transforms along the road centerline, in driving order. Add `NeoLifeTrafficRoute` to a route object and assign the waypoint array.
- Add `NeoLifeTrafficManager` to a scene object, assign the traffic prefab and route objects, then set Max Vehicles. It spawns at most one vehicle per assigned route (up to the configured cap).
- The AI follows waypoints, turns toward the next point, and slows/stops when its forward obstacle sphere cast detects a collider in the configured obstacle mask.
- Keep waypoint paths separated by lane and make turns gradual. Use dedicated layers for traffic, player vehicles, world obstacles and scenery; tune each AI's Obstacle Mask so its own vehicle and irrelevant triggers are ignored.

### Current scope and limitations
- These systems are source foundations and manual Unity scene setup instructions. They have not been compiled or play-tested in Unity or on Android.
- Traffic uses simple Rigidbody waypoint steering, not full traffic rules: no traffic lights, lane changing, overtaking, pedestrian crossings, parking search or traffic persistence.
- Parking bays update the existing server garage active/parked status only; they do not store coordinates or bay IDs.


## Traffic lights and pedestrian crossings

### Traffic signal
- Add `NeoLifeTrafficSignalController` to a signal root object. Assign optional red, yellow and green lamp Renderers; use separate lamp materials/objects.
- Set green, yellow and red durations. Automatic cycle order is Green → Yellow → Red → Green. Disable Run Automatic Cycle to control it through `SetState(SignalState)`.
- Add a BoxCollider and `NeoLifeTrafficSignalStopLine` at the stop line before the intersection. Keep the collider non-trigger and assign the signal controller.
- Traffic AI detects the stop-line collider in its forward sphere cast. Red and yellow stop traffic; green lets traffic proceed. Put the stop-line collider on a layer included in the traffic AI Obstacle Mask.
- Use a separate signal and stop line per approach/lane group. Do not share one stop line across conflicting directions unless all those lanes should receive the same signal.

### Pedestrian crossing
- Create a trigger volume spanning the marked zebra crossing and add `NeoLifePedestrianCrossingZone`.
- Assign the Pedestrian tag to pedestrian NPC colliders. The Player tag is also counted by default; disable Treat Player As Pedestrian if the player should not pause traffic.
- Include the crossing trigger's layer in the traffic AI Pedestrian Mask. The AI slows to a stop while an occupant is inside the crossing volume.
- Ensure pedestrian colliders actually enter and exit the trigger. If a pedestrian is disabled or destroyed while inside, its collider may not send OnTriggerExit; clear/disable the crossing zone when resetting the scene.

### Safety and tuning
- Traffic AI currently treats yellow as stop (conservative behaviour).
- Signals and crossings are local Unity scene state; no Supabase data is required.
- This is a simple prototype controller, not a certified road traffic simulation. Add yield rules, signal coordination, pedestrian pathfinding and intersection reservation before dense traffic.


## Advanced lane changing and sidewalk pedestrians

### Lane changing
- Each traffic car can be assigned optional Left Lane Route and Right Lane Route references on `NeoLifeTrafficVehicleAI`.
- Create separate waypoint route objects for each direction and lane. Keep corresponding lane paths aligned along the road.
- When a traffic car detects another traffic AI vehicle ahead, it checks the adjacent lane for clearance and switches to the nearest waypoint on the available route.
- Assign a dedicated lane-change mask that includes traffic vehicles and physical obstacles, but excludes decorative triggers and the car's own layer where possible.
- Lane changing is a basic prototype: it does not yet model overtaking laws, turn indicators, merge priority or complex intersection reservations.

### Pedestrians on sidewalks
- Create a pedestrian prefab with a visible character, CapsuleCollider, NavMeshAgent and `NeoLifePedestrianWalkerAI`.
- Create sidewalk waypoint transforms and add `NeoLifePedestrianRoute` to a route object. Assign the ordered sidewalk points.
- Add `NeoLifePedestrianManager` to a scene object, assign the pedestrian prefab and sidewalk routes, then set Maximum Pedestrians.
- Pedestrian colliders should use the Pedestrian tag and be included in the traffic AI Pedestrian Mask.
- Where a sidewalk route crosses a road, place the pedestrian path through the existing `NeoLifePedestrianCrossingZone` trigger. Cars will stop while tagged pedestrians occupy that zone.
- Bake NavMesh for sidewalks and crossing paths. Do not bake road vehicle lanes as pedestrian walkable surfaces unless intended.

### Mobile performance
- Start with 3–5 pedestrians and 2–4 traffic cars on Android, then profile before increasing counts.
- Use simple colliders, low-cost character rigs, and avoid expensive per-frame allocations in traffic scripts.
- Lane change and pedestrian systems are source foundations and still require Unity Editor and Android validation.
