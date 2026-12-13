# NEO LIFE — Gameplay Foundation

This is the first playable-code foundation, not a finished game build.

## Included scripts
- `NeoLifeThirdPersonController`: camera-relative movement, keyboard fallback, jump, sprint, gravity, and Human/Snake/Dragon movement profiles.
- `NeoLifeCameraFollow`: third-person follow camera with desktop mouse orbit, mobile look-input support, and smooth Human/Snake/Dragon camera framing.
- `NeoLifeMobileInput`: static bridge for movement, sprint and flight input.
- `NeoLifeVirtualJoystick`: drag joystick with pointer tracking, clamped movement and automatic reset.
- `NeoLifeTouchCameraLook`: touch-drag camera orbit input.
- `NeoLifeMobileActionButton`: tap Jump and hold Sprint/Fly Up/Fly Down actions.
- `NeoLifeFormSwitcher`: validates requested forms, synchronizes assigned visual roots and camera framing, and blocks switching into a missing form asset once any visual root is configured. It can invoke optional transformation feedback after a real form change. If no visual roots are assigned, logical-only switching remains available for greybox controller tests.
- `NeoLifeTransformationFeedback`: optional per-form ParticleSystem and AudioClip playback with a configurable presentation cooldown. Gameplay form switching is not blocked by this VFX/SFX cooldown.
- `NeoLifeWorldStateBridge`: authenticated player position/form save and restore through the Supabase world-state client.
- `NeoLifeWorldStateAutoSave`: periodic world-state save and best-effort save request when the app is backgrounded.
- `NeoLifeCheckpoint`: trigger volume that saves the current player's region, position, form and checkpoint through the world-state bridge.
- `NeoLifeRespawnZone`: trigger volume that teleports the player to an assigned respawn point and saves the new state.
- `NeoLifeWorldClock`: lightweight session clock that advances game time and exposes the current hour.
- `NeoLifeNPCBrain`: NavMeshAgent patrol behaviour with optional work/home destinations driven by the world clock.
- `NeoLifeNPCInteraction`: keyboard E and mobile-button interaction when the player is within range.
- `NeoLifeDialogueUI`: reusable multi-line dialogue panel with Next/Close behaviour.
- `NeoLifeNPCRelationship`: local NPC affinity prototype with relationship tiers, once-per-day conversation affinity, configurable gift preferences and affinity change events. The caller must verify gift ownership through the inventory/backend layer first; this component does not grant items or rewards.
- `NeoLifeShopClient` and `NeoLifeShopPanel`: authenticated store catalog, wallet and inventory reads, coin/gem purchases, free-item claims and category-filtered shop UI.
- `NeoLifeShopItemRowUI`: reusable shop row with owned state and Buy Coins / Buy Gems actions.
- `NeoLifeInventoryClient`, `NeoLifeItemPickup` and `NeoLifeInventoryPanel`: server-backed inventory reads/actions, world pickup triggers and reusable inventory UI.

## Recommended first scene hierarchy

Create a Unity scene named `NeoCity_Playable` with this starter hierarchy:

```text
NeoCity_Playable
├── World
│   ├── NeoCity_GaussianSplat        (Viggle Splat renderer)
│   ├── GameplayGround               (ordinary mesh + collider)
│   ├── CollisionBuildings           (simple invisible/low-poly colliders)
│   └── Checkpoints
│       ├── NeoCity_SpawnCheckpoint  (trigger + NeoLifeCheckpoint)
       └── CityFallRespawnZone       (trigger + NeoLifeRespawnZone)
├── Player
│   ├── AstraVisual                  (Viggle Splat character renderer)
│   └── CharacterController
├── Main Camera                      (NeoLifeCameraFollow)
├── NPCs
│   ├── Resident_A (NavMeshAgent + NeoLifeNPCBrain + NeoLifeNPCInteraction)
│   └── Resident_B (NavMeshAgent + NeoLifeNPCBrain + NeoLifeNPCInteraction)
├── Systems
│   ├── WorldClock (NeoLifeWorldClock)
│   ├── DialogueUI (NeoLifeDialogueUI)
│   ├── MobileInput                  (NeoLifeMobileInput)
│   ├── Backend                      (Auth + WorldState clients)
│   └── WorldStateBridge             (NeoLifeWorldStateBridge)
├── Canvas                           (joystick, look area, action/form buttons)
└── EventSystem
```

The tree is a manual Unity Editor assembly guide, not a committed Unity scene file.

## Unity setup
1. Create a Unity 6 3D (URP) project with Android Build Support installed. Enable the legacy Input Manager or Active Input Handling = Both because the current desktop fallback reads `Input.GetAxis`, `Input.GetKey` and `Input.GetButtonDown`.
2. Copy the `Assets/Scripts` folder into the project.
3. Create a Player object, add a CharacterController, and attach `NeoLifeThirdPersonController`. Start with capsule height 1.8 and center Y 0.9.
4. Create a Camera object, attach `NeoLifeCameraFollow`, and assign the Player as its target. Assign this camera transform to the player's controller.
5. Add an EventSystem and a Canvas (Screen Space - Overlay is suitable for the first test). Add one `NeoLifeMobileInput` component to a scene object.
6. Create a circular joystick background Image with a child handle Image. Attach `NeoLifeVirtualJoystick` to the background and assign Background, Handle and MobileInput. Keep the background raycast target enabled.
7. Create a transparent Image over the right half of the screen and attach `NeoLifeTouchCameraLook`. Assign the CameraFollow component. Keep this look area behind action buttons in the Canvas hierarchy so buttons receive pointer events first.
8. Create UI buttons for Jump, Sprint, Fly Up and Fly Down. Add `NeoLifeMobileActionButton` to each and choose its Action Type in the Inspector. Jump is a tap; the other three are hold controls. Flight buttons only affect Dragon movement.
9. Create Human, Snake and Dragon buttons and connect their OnClick events to `NeoLifeFormSwitcher.SelectHuman`, `SelectSnake` and `SelectDragon`. Assign the player controller, `NeoLifeCameraFollow`, and Astra Human visual root. Once any visual root is assigned, a form with no matching root is intentionally blocked; add the Snake/Dragon assets before enabling those forms. If all three roots are left empty, the switcher permits logic-only greybox testing.
9b. Add `NeoLifeTransformationFeedback` to a scene object and assign it to the switcher. Create separate optional ParticleSystem objects for Human, Snake and Dragon transformation effects; assign each system and its per-form AudioClip in the Inspector. Set the presentation cooldown (default 1.5 seconds). Leave references empty to disable that presentation channel. This script plays configured effects only; it does not create particle assets or animation clips.
9a. On `NeoLifeCameraFollow`, tune the Human, Snake and Dragon camera offsets/look heights in the Inspector. Defaults are Human `(0, 3.2, -5.5)` / look height `1.25`, Snake `(0, 1.35, -3.2)` / `0.35`, and Dragon `(0, 5, -9)` / `2.2`. The camera eases between these profiles when `NeoLifeFormSwitcher` changes form.
10. Add a large Plane or mesh with a non-trigger collider under the spawn point. Add simple BoxColliders for building edges, stairs and obstacles. Gaussian splats are visual scenery and do not automatically provide CharacterController collision.
11. Add a checkpoint object with a Collider set to Is Trigger. Attach `NeoLifeCheckpoint`, set its ID (for example `neo_city_spawn`), region ID (`neo_city`), World State Bridge and a child Transform as the respawn point.
12. Add the backend clients and `NeoLifeWorldStateBridge`; assign the player root and controller. After successful login and after the correct region is loaded, call `LoadAfterLogin`. Checkpoint triggers call save automatically.
12a. Add `NeoLifeWorldStateAutoSave` to the same backend/gameplay manager and assign the bridge. Default autosave interval is 60 seconds. Background saves are best-effort and must be tested on Android.
13. Add a separate trigger volume below the playable ground for falls/death zones. Attach `NeoLifeRespawnZone`, assign a safe respawn Transform above the collision ground, and assign the World State Bridge. The zone teleports the player and requests a save. Do not place the respawn point inside the trigger volume.
14. Add an Animator to Astra's visual root and assign it to the player controller. Add parameters: Float `Speed`, Bool `IsGrounded`, Float `VerticalSpeed`, Int `Form`, Bool `IsFlying`, Trigger `Jump`. Root Motion is disabled because the CharacterController owns movement.
15. Create an Animator Controller with Idle as the default state. Add locomotion transitions driven by `Speed` (Idle below 0.1, Walk at 0.1+, Run at a higher threshold), a Jump transition driven by `Jump`, and a landing transition when `IsGrounded` becomes true. Add a Dragon flight state driven by `IsFlying`; use `Form` to branch between Human, Snake and Dragon state sub-state machines.
16. Bake a NavMesh for the walkable Neo City ground (Unity AI Navigation package may be required). Add a NavMeshAgent to each NPC, attach `NeoLifeNPCBrain`, and assign patrol point Transforms. For daily routines, assign the WorldClock, Work Point and Home Point. NPCs pause patrol while a valid schedule destination is active.
17. Create a dialogue Canvas panel with two legacy UI Text elements (speaker and line) and a Button. Attach `NeoLifeDialogueUI` to a manager object and assign its references. Keep the panel initially inactive.
18. Set the player GameObject tag to `Player`. Add `NeoLifeNPCInteraction` to each NPC, assign the DialogueUI, set the NPC name and dialogue lines. Add an Interact mobile button and connect its OnClick to that NPC's `Interact()` method. Keyboard testing uses E. The player must be within the configured distance.



## Quest & mission foundation

Added quest scripts:
- `NeoLifeQuestDefinition`: ScriptableObject quest data (ID, title, description, region, objective type/target, target count and display-only reward values).
- `NeoLifeQuestManager`: accept quests, track objective progress, complete quests, emit `ProgressChanged` / `QuestCompleted` events and save prototype progress in PlayerPrefs.
- `NeoLifeQuestObjectiveReporter`: trigger-based reporter for collectables, region gates, shops, fishing spots or NPCs. Enemy defeat code should call `NeoLifeQuestManager.ReportProgress` from its death event.
- `NeoLifeQuestJournalUI`: journal controller with All, Available, Active and Completed filters, quest details, progress and reward previews, and an Accept button.
- `NeoLifeQuestRowUI`: reusable quest list row component.
- `NeoLifeRecurringMissionScheduler`: deterministic daily/weekly mission rotation with UTC reset boundaries and per-period local progress.
- `NeoLifeRecurringMissionUI`: daily/weekly mission cards with progress, reward previews, accept buttons and live reset countdowns.
- `NeoLifeQuestClient`: reads the Supabase quest catalog and current player's quest rows; sends accept/progress/claim requests to authenticated Supabase Edge Functions.
- `supabase/functions/quest-action/index.ts`: verifies the signed-in user and records quest acceptance/objective progress through a restricted server-side database function.
- `supabase/functions/claim-quest-reward/index.ts`: verifies the signed-in user and requests an atomic, one-time coin/XP claim.

### Quest setup in Unity
1. Create one or more quest assets using **Create → NEO LIFE → Quest Definition**.
2. Set a unique `questId` that matches a row in Supabase `quest_catalog` when syncing is enabled. Set objective type, exact objective target ID and target count.
3. Add `NeoLifeQuestManager` to the Systems object. Add the quest assets to Quest Definitions. Assign `NeoLifeQuestClient` if Supabase progress sync is desired.
4. Add `NeoLifeQuestClient` to the Backend object and assign the same Supabase config and Auth client used by the other backend scripts.
5. Add `NeoLifeQuestObjectiveReporter` to a trigger collider, set its objective and target ID, and assign the manager. Ensure the player has the `Player` tag.
6. For NPC interactions, shops, fishing and enemy defeats, call `ReportProgress(objectiveType, targetId, amount)` only after the gameplay action genuinely succeeds.
7. Create a Quest Journal Canvas panel. Add a Scroll View and use its Content Transform as `List Content`. Create a row prefab with a Button and three legacy UI Text fields (title, summary, status); attach `NeoLifeQuestRowUI` and assign those fields.
8. Add `NeoLifeQuestJournalUI` to a UI manager. Assign the Quest Manager, panel, Content Transform, row prefab, count/empty labels, detail labels, Accept button, Claim button and claim feedback Text. Assign the All, Available, Active and Completed filter buttons. Connect a Journal icon/button OnClick to `Open()` and a close button to `Close()`.
9. Keep the panel hidden at scene start. Use `Open()` to show it and refresh the current list. Completed quests show a Claim button; the server reads reward values from `quest_catalog`, updates the wallet/profile and records the claim in one database transaction. The client cannot choose the reward amount.

### Daily and weekly mission setup
1. Create separate `NeoLifeQuestDefinition` assets for daily and weekly mission pools. Give every asset a unique `questId`, objective target, target count and reward preview.
2. Add `NeoLifeRecurringMissionScheduler` to the Systems object. Assign the daily pool to `Daily Rotation` and the weekly pool to `Weekly Rotation`. The scheduler deterministically selects one mission from each pool for the current period.
3. Add `NeoLifeRecurringMissionUI` to the Canvas/UI manager. Assign the scheduler, daily/weekly title, description, progress, countdown and reward Text fields, plus the two Accept buttons.
4. On collectable/NPC/shop/fishing/region trigger objects, assign the recurring scheduler on `NeoLifeQuestObjectiveReporter`. It can report to both the regular quest manager and recurring scheduler.
5. Daily periods reset at 00:00 UTC. Weekly periods reset Monday 00:00 UTC. Progress is stored separately for each mission and period in PlayerPrefs; a completed mission is not auto-claimed and rewards are not granted.

### Server-side quest actions and reward claims
- The database now restricts direct `anon`/`authenticated` writes to `player_quests`, `player_inventory`, `player_wallets`, `wallet_transactions` and `quest_catalog`. Quest and inventory client writes must go through server endpoints.
- `quest_catalog` now contains `objective_type`, `objective_target_id` and `target_count` fields for the eight seeded quests. Keep these values aligned with the Unity Quest Definition assets.
- `public.record_quest_action(...)` is executable only by `service_role`; it accepts a quest and records idempotent progress events. `public.claim_quest_reward(...)` is also executable only by `service_role`; it locks the quest row, reads reward values from the catalog, credits coins/XP, records the wallet transaction and marks the quest claimed atomically.
- Edge Function source is in `supabase/functions/quest-action` and `supabase/functions/claim-quest-reward`. Deploy both functions with JWT verification enabled before testing the updated Unity client. They are committed to GitHub but have not been deployed to Supabase yet. Until deployment, quest accept/progress/claim requests will fail; do not re-enable direct table writes as a workaround.
- The Edge Functions verify the caller's Supabase Auth JWT and use the server-only service role key. Never copy that key into Unity or GitHub secrets exposed to clients.
- Progress events are deduplicated by a client-generated event UUID and checked against the server quest catalog, but the game client still reports gameplay events. This blocks direct table edits and repeated reuse of an event ID; it is not full anti-cheat against a modified client. Stronger anti-cheat requires authoritative server-side gameplay validation.
- `player_inventory` remains read-only to clients. Inventory mutations use the `inventory-action` Edge Function and service-role-only `record_inventory_action(...)`; shop purchases use `shop-purchase` and service-role-only `purchase_store_item(...)`.

### Current quest-system limits and security
- The regular Quest Manager keeps a local PlayerPrefs copy and does not yet hydrate/merge all remote quest state on login. Supabase is authoritative for reward claims.
- Daily/weekly rotation is still a local prototype: it selects one mission from each configured pool, stores progress in PlayerPrefs and uses the device UTC clock. It is not synced to Supabase and is not suitable for valuable rewards yet.
- The client never writes wallet balances, wallet transactions, XP or inventory. Reward values shown in Unity assets are previews; the claim Edge Function reads authoritative values from `quest_catalog`.
- Direct client writes to `player_quests`, `player_inventory`, `player_wallets`, `wallet_transactions` and `quest_catalog` have been revoked. Quest and inventory mutations must use server endpoints.
- Progress event IDs are deduplicated and objective type/target/count are checked against the server catalog. However, the Unity client still reports gameplay events; a modified client can forge events. This is not complete anti-cheat. Stronger protection needs authoritative gameplay validation and server-side event telemetry.
- Edge Function source is in `supabase/functions/quest-action` and `supabase/functions/claim-quest-reward`. Both must be deployed with JWT verification enabled before testing the updated Unity client. They are committed to GitHub but have not been deployed to Supabase yet. Until deployment, quest accept/progress/claim requests will fail; do not re-enable direct table writes as a workaround.
- The Edge Functions verify the caller's Supabase Auth JWT and use the server-only service role key. Never copy that key into Unity or any public client.
- `player_inventory` remains read-only to clients. Inventory mutations use the `inventory-action` Edge Function and service-role-only `record_inventory_action(...)`; shop purchases use `shop-purchase` and service-role-only `purchase_store_item(...)`.
- The Quest Journal is a reusable UI controller, not a finished committed Unity Canvas/prefab or art-designed screen. Assign the new Claim button and feedback Text in the Inspector.
- Inventory source and setup notes are documented in `Docs/INVENTORY_SYSTEM.md`; shop source and setup notes are in `Docs/SHOP_SYSTEM.md`. The `inventory-action` and `shop-purchase` Edge Functions are committed but not deployed.
- No Unity compile, play-mode, real signup, or live Edge Function integration test has been completed.

## Important integration limits
- The controller uses a conventional Unity CharacterController. It does not itself render Gaussian-splat assets or provide collision for the reconstructed scene.
- Astra and Neo City are PINOC Gaussian-splat assets. Use the Viggle Splat Engine Unity package documented at https://viggle.ai/pinoc/app/plugin to render them.
- Start with Astra's 16k performance tier on Android and profile before trying 32k. The Neo City SPZ scene has downAxis `-y`; do not treat it as a normal terrain mesh or NavMesh. Add a separate collision/navigation layer for gameplay.
- The optional Snake/Dragon visual roots are placeholders until matching form assets are created/imported. The current PINOC library has Astra (Cat Elf Girl) only. When at least one visual root is configured, the form switcher refuses a form whose corresponding visual root is missing; this prevents a model-less transformation. With all roots empty, form switching is logical-only for greybox testing.
- PINOC motion library clips are skeleton-only GLBs. They need a compatible rig/retarget workflow; they are not character models.
- Supabase save/load is source-code integration only. Configure the Auth provider and test a real signup/login before relying on it. Never place a service-role/secret key in the Unity client.
- The scene hierarchy above is a manual setup plan. No Unity scene, prefab, APK or tested build has been generated in this repository.

## Controls
- NPC interaction: approach an NPC and press E; on mobile use the configured Interact button.
- Desktop: WASD / arrow keys, Space to jump, Left Shift to sprint, E/Q to fly up/down in Dragon form, right mouse button to orbit camera.
- Mobile: left-side virtual joystick; drag the right-side look area to orbit; tap Jump; hold Sprint or Dragon Fly Up/Down.

## Test checklist
- [ ] Assemble `NeoCity_Playable` in Unity Editor.
- [ ] Compile all scripts in Unity 6 and resolve any package/API compatibility issues.
- [ ] Verify CharacterController capsule dimensions and ground collision.
- [ ] Test joystick with one finger and verify pointer release resets movement.
- [ ] Test right-side camera drag without blocking action buttons.
- [ ] Test Jump, Sprint and Dragon flight hold/release behavior.
- [ ] Verify Animator parameters exactly match the documented names and that root motion is disabled.
- [ ] Assign Astra as the Human visual root and confirm Snake/Dragon buttons are blocked until their visual assets are assigned.
- [ ] Assign optional per-form transformation ParticleSystems and AudioClips; verify effects play once per actual form change and the feedback cooldown does not block gameplay switching.
- [ ] Verify camera framing eases between Human, Snake and Dragon profiles and tune offsets for the final models.
- [ ] Import/assign Snake and Dragon roots, then verify each button activates only its matching visual root.
- [ ] Verify idle/walk/run/jump transitions on the actual Astra rig after splat-skeleton import.
- [ ] Test the fall/death trigger and confirm Astra respawns above the ground.
- [ ] Bake the Neo City NavMesh and confirm NPC agents remain on the NavMesh while patrolling.
- [ ] Verify NPC work/home schedule changes as the world clock crosses the configured hours.
- [ ] Test NPC dialogue using E and the mobile Interact button; verify Next and Close work.
- [ ] Import Viggle Splat Engine and test Astra + Neo City on Android.
- [ ] Connect Supabase Auth, test signup/login, then verify save/load at a checkpoint.
- [ ] Profile frame time, memory, thermal behavior and battery on the target phone.
- [ ] Add real Snake/Dragon visual assets and retargeted animation clips.

## Home building & furniture placement
- `NeoLifeHomeClient` loads the signed-in player's saved home and saves layouts through the `home-save` Edge Function.
- `NeoLifeFurniturePlacementController` supports prefab-based furniture preview, ground raycast, grid snapping, 90-degree rotation, confirm/cancel, remove-last and cloud save.
- `NeoLifeHomeBuildingUI` lists furniture/decorations the player owns and wires the build actions.
- Database source: `supabase/sql/home_building_system.sql`; setup notes: `Docs/HOME_BUILDING_SYSTEM.md`.
- `player_homes` is now client read-only. The `home-save` Edge Function is committed but not deployed; keep JWT verification enabled.
- The four starter furniture/decorative catalog records have no asset keys yet, so Unity prefabs still need to be created and mapped by their exact catalog IDs.


## Bus stop markers (transit groundwork)
- Add `NeoLifeBusStop` to each bus-stop scene object and assign a unique Stop ID, display name, boarding point and connected stop transforms.
- Add `NeoLifeBusStopInteraction` and assign the bus stop, player and optional dialogue bridge.
- Connect the mobile Interact button to `Interact()`. The interaction currently displays the stop name and route availability message.
- This is only a world marker and interaction foundation. It does not yet spawn a bus, sell tickets, show a route picker or teleport the player. Do not present it as a working public-transport system.


## Public bus shuttle prototype
- Add `NeoLifePublicBusService` to a scene manager and assign the bus root Transform, passenger seat Transform and an ordered array of at least two `NeoLifeBusStop` objects.
- Place the bus root at or near one route stop. On Play, the service snaps it to the nearest stop, then follows the stop list in a loop at the configured speed and waits at each stop for the dwell duration.
- Add `NeoLifeBusStopInteraction` to each stop object. Assign the same bus service, the Player Transform and the existing DialogueUI.
- Connect a mobile Interact button to the stop's `Interact()` method. When the bus is stopped at that exact stop, show the destination prompt.
- Create one destination button per route stop (except the current stop) and connect each button to `RequestRideToStop(int)`, passing the destination's index in the bus service Route Stops array.
- The service boards one player only when the bus is stopped at their origin. The player is hidden and parented to the passenger seat while riding, then restored at the selected destination.
- Bus route movement currently uses Transform movement on a flat plane. Use a dedicated visual/vehicle prefab and simple collider setup; this is a prototype shuttle, not road-physics driving.
- Limitations: one bus, one passenger, fixed loop route, no tickets/fares, no queue, no traffic-signal integration, no saved transit state, no multiplayer sync and no route-selection screen generated automatically. Destination buttons must be wired manually in the Unity Inspector.


## Railway and passenger train prototype
- Add `NeoLifeTrainRoute` to a route object. Assign ordered track waypoint Transforms along the rail centerline; enable Loop for a circular route.
- Add `NeoLifeTrainStation` to each station and assign a unique Station ID, display name, platform boarding point and the index of the waypoint at that station.
- Add `NeoLifeTrainService` to a scene manager. Assign the train root, passenger seat, route, ordered station array, speed, station dwell duration and waypoint arrival distance.
- The service starts at the nearest configured station, follows the route waypoints, waits at station waypoints and continues around the route. Use the same waypoint order for station Route Waypoint Index values.
- Add `NeoLifeTrainStationInteraction` to each station. Assign the station, player, shared train service and existing DialogueUI. Connect the mobile Interact button to `Interact()`.
- Create one destination button per station and connect it to `RequestRideToStation(int)`, passing that station's index in the Train Service Stations array.
- The prototype boards one player while the train is stopped at the selected origin and disembarks them when the train reaches the chosen destination.
- Train movement is Transform-based and follows manually placed waypoints. This is not a wheel/rail physics simulation. Use a train visual prefab with a separate root and passenger seat transform.
- Limitations: one train, one passenger, one fixed route, no ticket inventory/fare charging, no timetable persistence, no signals/platform safety, no multiplayer synchronization and no automatic route UI. No Supabase wallet changes are made by this local prototype.


## Airport & flight system prototype

Added scripts:
- `NeoLifeAirportTerminal`: airport ID/name, boarding point and its index on the flight route.
- `NeoLifeFlightRoute`: ordered 3D waypoint path with optional looping and Scene-view gizmos.
- `NeoLifeFlightService`: one aircraft follows the configured 3D path, waits at airport waypoints, boards one player and disembarks at the selected destination.
- `NeoLifeAirportInteraction`: proximity interaction and destination-button hook through `RequestFlightToAirport(int)`.

### Unity setup
1. Create an aircraft root with a visible aircraft model and assign it to `NeoLifeFlightService`. Add a child seat Transform inside the cabin.
2. Create a `NeoLifeFlightRoute` object. Add ordered waypoint Transforms for airport gate/taxi, runway, takeoff climb, cruise altitude, approach and destination taxi. The route should visit each airport's configured waypoint index in the same order as the route array.
3. Add one `NeoLifeAirportTerminal` at each destination. Assign its boarding point and route waypoint index. The boarding point should be a safe player exit position near the terminal gate.
4. Assign the aircraft, passenger seat, route and airport array to `NeoLifeFlightService`. Set cruise speed, airport dwell and arrival distance. Keep the route looping for scheduled return flights.
5. Add `NeoLifeAirportInteraction` to each airport interaction object. Assign the player, matching airport, shared flight service and dialogue UI. Connect the mobile Interact button to `Interact()`.
6. Create destination buttons and connect each button to `RequestFlightToAirport(int)`, passing the matching airport array index (0-based). Only the aircraft's current airport can board passengers.

### Prototype limitations
- One aircraft and one passenger; transform-based waypoint movement, not realistic aerodynamics or physics flight.
- No ticket/fare payment, check-in queue, flight timetable, runway traffic control, airport interior, aircraft model, cabin animation, or multiplayer synchronization.
- Airport and route waypoint geometry must be authored in Unity; this code does not create an airport scene or destination world automatically.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Water transport & marina prototype

Added scripts:
- `NeoLifeWatercraftController`: Rigidbody-based arcade boat/speedboat movement, forward/reverse thrust, steering torque, configurable buoyancy points and water-surface height.
- `NeoLifeWatercraftEnterExit`: player boarding/exit, driver seat, renderer/controller toggling and optional existing vehicle-camera integration. Exposes `SetThrottle(float)` and `SetSteering(float)` for UI controls.
- `NeoLifeWatercraftDock`: marina/dock metadata, boarding point and connected-dock gizmos.
- `NeoLifeWatercraftDockInteraction`: dock proximity interaction and indexed boat boarding through `BoardWatercraft(int)`.

### Unity setup
1. Create a boat or speedboat GameObject with a Rigidbody and visible model. Add `NeoLifeWatercraftController` and `NeoLifeWatercraftEnterExit`.
2. Add 4–6 child buoyancy-point Transforms around the hull (front/back and left/right). Assign them to Buoyancy Points. Set Water Surface Y to the world-space water height; tune buoyancy force and water drag in Play Mode.
3. Add a child driver-seat Transform and a safe exit-point Transform on the dock side. Assign both to `NeoLifeWatercraftEnterExit`.
4. Create a `NeoLifeWatercraftDock` at each marina/pier. Assign a boarding point and optional connected docks.
5. Add `NeoLifeWatercraftDockInteraction` to the dock interaction object. Assign player, dock, dialogue UI and available watercraft array. Connect Interact to `Interact()` and boat selection buttons to `BoardWatercraft(int)` with the corresponding array index.
6. Create mobile accelerate/reverse buttons using Pointer Down/Up events or a small UI bridge that calls `SetThrottle(1)` / `SetThrottle(0)`; steering controls should call `SetSteering(-1)`, `SetSteering(1)` and reset to `SetSteering(0)` on release. A UI bridge can call these methods through the watercraft enter/exit component.
7. Ensure the Rigidbody hull starts partially below the configured water surface and the buoyancy points are inside the hull. Use a separate water visual/trigger volume; the water mesh itself is not a physics buoyancy system.

### Prototype limitations
- Arcade Rigidbody boat handling, not a realistic hydrodynamics or sailing simulator; no sail/wind system, waves, water current, damage, fuel, multiplayer or persistent dock parking.
- Buoyancy is a simple point-force approximation against a flat configured water height; it does not sample animated waves.
- No boat 3D models, marina scene, water shader or prefab assets were created by these scripts.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Fishing & aquarium collection prototype

Added scripts:
- `NeoLifeFishDefinition`: ScriptableObject fish catalogue entry with ID, display name, rarity, size range, icon and coin-value metadata.
- `NeoLifeFishingSpot`: trigger-zone metadata, available fish list, randomized bite delay and reel window.
- `NeoLifeFishingController`: cast, wait-for-bite, tap-to-reel, catch/fail/cancel flow. Exposes `Cast()` and `ReelTap()`; status and catch UnityEvents can be connected to UI.
- `NeoLifeAquariumCollection`: local collection book with caught count and largest size per species, saved in PlayerPrefs.

### Unity setup
1. Create fish assets through **Create → NEO LIFE → Ocean → Fish Definition**. Give every species a unique ID; set rarity, size range, coin metadata and optional icon.
2. Create a water-area GameObject with a trigger Collider and attach `NeoLifeFishingSpot`. Assign its unique spot ID, display name and fish-definition array. Set bite-delay and reel-window values.
3. Add `NeoLifeAquariumCollection` to a persistent gameplay manager.
4. Add `NeoLifeFishingController` to the Player (or a player interaction component). Assign Player, optional cast-origin Transform and Aquarium Collection. Make sure the fishing-spot trigger can reach this component through the player's collider setup.
5. Add a Cast button and connect its OnClick to `NeoLifeFishingController.Cast()`. Add a Reel button and connect OnClick to `ReelTap()`. Connect On Status Changed to a UI text/status method and On Fish Caught to a catch notification method.
6. Build an aquarium/collection panel from `GetEntries()`; subscribe to `CollectionChanged` to refresh it. The current collection is local-device PlayerPrefs data, not cloud-synced.

### Prototype limitations
- This is a timing/tap prototype, not rod physics or a skill-based moving target minigame. No fishing rod/line models, fish swimming AI, underwater environment, aquarium scene or UI prefabs are generated.
- Fish coin value is metadata only; catching does not award wallet currency. Do not treat client-side PlayerPrefs collection as secure or cross-device progress.
- Fishing spots are trigger volumes. Configure the player's collider/tag and trigger layers so OnTriggerEnter/Exit events are delivered.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Underwater swimming & sea-life prototype

Added scripts:
- `NeoLifeUnderwaterController`: switches from the existing third-person land controller to 3D CharacterController swimming while submerged; reads the existing mobile movement joystick, exposes vertical swim methods and drains/replenishes oxygen.
- `NeoLifeUnderwaterZone`: trigger volume that enters/exits underwater mode and reads the configured water-surface height.
- `NeoLifeSeaCreatureSwimAI`: lightweight bounded waypoint-like swimming for fish and other sea-creature prefabs.

### Unity setup
1. Add `NeoLifeUnderwaterController` to the Player object that already has `CharacterController` and `NeoLifeThirdPersonController`. Assign both controller references and the gameplay camera Transform.
2. Create a water volume with a Collider set to Is Trigger. Attach `NeoLifeUnderwaterZone`; assign a water-surface Transform or use the zone Transform Y as the surface height. Ensure the volume encloses the underwater swimming area but ends at the water surface.
3. Create Up and Down UI buttons. Use EventTrigger Pointer Down to call `SwimUp()` / `SwimDown()`, and Pointer Up to call `StopVerticalSwim()`. The existing movement joystick drives horizontal/forward swimming.
4. Connect On Oxygen Changed to a UI Slider (0–1) and On Status Changed to a text label. Tune max oxygen and drain/recovery rates in the Inspector.
5. For sea life, add `NeoLifeSeaCreatureSwimAI` to a fish/turtle/dolphin prefab, assign a center Transform and set swim radius/speed. Duplicate prefabs with different values to make a small reef population.

### Prototype limitations
- Sea-creature AI is simple random bounded swimming, not schooling, predator/prey, collision avoidance or interaction. No fish/shark/dolphin/turtle 3D assets, coral meshes, underwater post-processing, bubbles, sound or aquarium scene were created.
- Oxygen depletion warns the player and automatically biases swimming upward; it does not yet apply health damage or trigger a respawn system.
- The underwater trigger assumes the player enters and exits one water volume at a time. Overlapping water volumes need a shared volume manager before use.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Combat, health & wildlife prototype

Added scripts:
- `NeoLifeDamageable`: shared damage contract for combat targets.
- `NeoLifeCombatVitals`: player health/stamina, stamina spending/recovery, damage, healing, revive and UnityEvents for UI.
- `NeoLifeCombatController`: form-specific short-range attacks. Human uses a medium-range strike, Snake a close bite, Dragon a wider-range attack; each uses configurable damage, cooldown and stamina cost.
- `NeoLifeEnemyAI`: simple detection, chase, face-target and timed attack behaviour with its own health and defeat UnityEvent.
- `NeoLifeWildlifeAI`: peaceful habitat wandering or flee-from-player behaviour for deer, rabbits and similar wildlife.

### Unity setup
1. Add `NeoLifeCombatVitals` to the Player root. Connect On Health Changed and On Stamina Changed to Slider (0–1) UI methods. Tune max health, max stamina and stamina recovery.
2. Add `NeoLifeCombatController` to the Player. Assign the existing `NeoLifeThirdPersonController`, the same root's Combat Vitals, and an attack-origin Transform near Astra's body. Set Target Layers to enemy layers only. Connect the mobile Attack button to `Attack()`.
3. Create an enemy prefab with a Collider, `NeoLifeEnemyAI` and optional child visuals/Animator. Put it on a layer included by the player's combat Target Layers. Assign the Player Transform and Player Combat Vitals. Connect On Enemy Defeated to an animation/death effect and optional loot-drop handler.
4. To use the enemy as a damage target, leave `NeoLifeEnemyAI` on the collider's parent or same object so the combat controller can find its damage interface.
5. For wildlife, add `NeoLifeWildlifeAI` to an animal prefab, assign a habitat-center Transform and optionally the Player Transform. Select Wander for peaceful roaming or Flee for skittish animals.
6. Keep attack VFX, sounds and animation hooks on the Combat Controller's On Attack event. The current form determines range and damage; tune each value in the Inspector.

### Prototype limitations
- Attacks currently use a forward-facing overlap sphere, not separate spell projectiles, fire breath particle systems or animated bite hitboxes. Visual/audio effects and per-form animation clips still need authoring.
- Enemy chase/attacks and wildlife movement are Transform-based prototypes; they do not use NavMesh pathfinding, obstacle avoidance, group tactics or advanced perception. Enemy attack range does not yet use line-of-sight checks.
- Enemy defeat only raises a UnityEvent. No coins, inventory loot or server-authoritative reward is granted; connect a future secure reward flow rather than trusting client-side rewards.
- Player defeat raises an event but does not yet automatically trigger checkpoint respawn. Connect the event to a dedicated respawn/defeat UI flow.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Advanced form abilities & cooldowns

Added:
- `NeoLifeAbilityController`: form-gated Human magic, Dragon speed boost, Snake stealth, dodge and underwater strike. Abilities spend stamina, enforce independent cooldowns and expose status/cooldown values for UI.
- `NeoLifeMagicProjectile`: configurable forward-moving trigger projectile that damages objects implementing `NeoLifeDamageable`.
- `NeoLifeStealthState`: stealth flag and configurable enemy detection multiplier.
- `NeoLifeThirdPersonController.SetAbilitySpeedMultiplier`: bounded movement-speed multiplier used by Dragon boost and reset on ability expiry/teleport.
- `NeoLifeEnemyAI` now reduces its detection radius while the target has active Snake stealth.

### Unity setup
1. Add `NeoLifeAbilityController` to the Player root alongside `NeoLifeThirdPersonController`, `NeoLifeCombatVitals`, and `NeoLifeUnderwaterController`. Assign those references and an `Ability Origin` Transform near Astra's upper body.
2. Add `NeoLifeStealthState` to the Player root. Ensure each enemy's `NeoLifeEnemyAI` targets the Player root (or a child whose parent is the Player) so it can read stealth state.
3. Create a Human magic projectile prefab with a Collider set to Is Trigger, a Rigidbody (the script makes it kinematic and disables gravity), and `NeoLifeMagicProjectile`. Add a visible mesh and optional trail/VFX. Assign it to Human Magic Projectile Prefab. Set the projectile layer collision matrix so it can detect enemy hitboxes.
4. Add mobile buttons and connect OnClick to `HumanMagic()`, `DragonBoost()`, `SnakeStealth()`, `Dodge()` and `UnderwaterAttack()`. The first three require their matching form. Dodge works in any form; underwater attack requires the underwater controller to be submerged.
5. Tune ability stamina cost, cooldowns, duration, boost multiplier, projectile damage (on projectile prefab), dodge speed and underwater strike settings in the Inspector.
6. Connect `On Ability Status` to a status Text/TMP adapter. For cooldown radial/fill UI, call `GetCooldown01("magic")`, `GetCooldown01("boost")`, `GetCooldown01("stealth")`, `GetCooldown01("dodge")` or `GetCooldown01("underwater")` from the UI refresh script; 0 means just used and 1 means ready.

### Ability prototype limitations
- Human magic is a straight-line projectile with no homing, gravity, area damage, elemental status or network authority. Its prefab needs its own visible mesh/VFX.
- Dragon boost multiplies ground/air movement speed temporarily; it is not yet a true dash impulse, stamina flight meter or wing animation.
- Snake stealth hides child renderers and reduces the current basic enemy AI's detection radius. It does not hide sounds, footprints, particles, UI markers or affect other perception systems.
- Dodge uses a short CharacterController movement window and does not yet provide invulnerability frames, collision filtering or a dodge animation.
- Underwater strike is a local overlap-sphere attack. It is not yet a fish-catching mechanic and does not reward coins or items.
- Configure the combat target layer masks carefully to avoid hitting the player or unrelated trigger volumes. Projectile colliders must overlap enemy colliders and the physics layer matrix must allow the collision.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Player progression, attributes & skill tree

Added:
- `NeoLifeSkillDefinition`: ScriptableObject skill cards with ID, description, required level, point cost, optional ability unlock ID and Strength/Speed/Defence bonuses.
- `NeoLifePlayerProgression`: XP/level progression, level-up skill points, skill unlocks, attribute point spending, one-time local quest-claim XP helper, and PlayerPrefs persistence.
- `NeoLifeProgressionUI`: profile text refresh and button-callable attribute/skill actions.
- `NeoLifeAbilityController`: optional skill-ID gates for Human Magic, Dragon Boost, Snake Stealth, Dodge and Underwater Attack. Leave each ID blank to keep that ability available without a skill unlock.

### Unity setup
1. Add `NeoLifePlayerProgression` to the Player root or a persistent Systems object. Configure base XP (default 100), XP increase per level (default 25), and skill points per level (default 1).
2. Create skill assets with **Create → NEO LIFE → Progression → Skill Definition**. Give each a unique `skillId`, required level, point cost, optional `unlocksAbilityId`, and stat bonuses. Add all assets to the Progression component's Skills list.
3. Add `NeoLifeProgressionUI` to the Profile/Character panel. Assign the Progression component and optional legacy UI Text references for Level, XP, Skill Points, Strength, Speed and Defence. Connect buttons to `SpendStrengthPoint()`, `SpendSpeedPoint()`, `SpendDefencePoint()` and `UnlockSkill(skillId)` (enter the exact skill ID in the button's persistent-call string argument).
4. Award prototype XP from trusted local gameplay events by calling `AddExperience(amount)`. For one-time local claim IDs, call `AwardQuestExperienceOnce(claimId, amount)`; do not call this in addition to the server's XP claim for the same reward.
5. To gate an ability, assign the matching skill ID in the optional Skill Gates section on `NeoLifeAbilityController`. A blank field means no skill requirement. A configured ID must match an unlocked `NeoLifeSkillDefinition.skillId`.
6. The component exposes `Level`, `TotalXp`, `XpIntoLevel`, `XpToNextLevel`, `SkillPoints`, `Strength`, `Speed`, `Defence`, `HasSkill`, `HasAbility`, `UnlockSkill` and `SpendAttributePoint` for profile and gameplay systems.

### Progression persistence and security limitations
- This progression prototype currently saves to local PlayerPrefs on the device. It is not cloud-synced, tamper-resistant, or shared across devices/accounts.
- Supabase quest reward claiming already has a separate server-authoritative XP/profile update path. Do not grant the same quest XP again through local `AddExperience` or `AwardQuestExperienceOnce`; a future profile reader should load the server's XP/level as the source of truth.
- The current attributes are progression values for UI/gameplay integration. They do not yet automatically alter weapon damage, movement speed, incoming damage or defence calculations. Connect these values to the relevant combat/movement tuning after balance testing.
- Skill assets are configuration, not a finished skill-tree screen. The UI component provides refresh and button methods; layout, icons, connectors and locked/unlocked card visuals must be assembled in Unity.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Character RPG stats & equipment bonuses (Update 14)

Update 14 fixes a duplicate `UnityEngine.Events` import in `NeoLifePlayerProgression.cs` and connects progression stats to gameplay:
- `NeoLifeThirdPersonController.SetProgressionSpeedMultiplier` applies a separate progression/equipment movement multiplier without interfering with temporary Dragon boost.
- `NeoLifeCombatController.SetStrengthMultiplier` scales Human/Snake/Dragon attack damage.
- `NeoLifeCombatVitals.SetDefenceMultiplier` reduces incoming damage by dividing it by the defence multiplier.
- `NeoLifeCombatVitals.SetMaxHealthMultiplier` changes maximum health while preserving the current health percentage.
- `NeoLifeEquipmentBonus`: ScriptableObject mapped to the exact `store_catalog.id`, with strength, speed, defence and max-health bonuses.
- `NeoLifeCharacterStatsApplier`: combines progression values with equipped inventory item bonuses, then applies the totals to movement, combat and vitals.

### Unity setup
1. Ensure Player root has `NeoLifePlayerProgression`, `NeoLifeThirdPersonController`, `NeoLifeCombatController`, `NeoLifeCombatVitals` and `NeoLifeCharacterStatsApplier`.
2. Assign the four component references on Character Stats Applier, plus the signed-in `NeoLifeInventoryClient`.
3. Create equipment bonus assets using **Create → NEO LIFE → Progression → Equipment Bonus**. Set `itemId` to the exact matching `store_catalog.id` (not the display name), and enter small additive bonuses. Add each asset to the Applier's Equipment Bonuses list.
4. After equipping or unequipping an item, call `RefreshEquipment()` on Character Stats Applier so it reloads the authenticated inventory and applies currently equipped item bonuses.
5. Progression changes automatically trigger `ApplyStats()`. Keep the inventory refresh tied to successful equip/unequip UI callbacks.
6. Suggested balance starting points: strength 1.0 baseline, speed 1.0 baseline, defence 1.0 baseline; equipment bonuses should be small (e.g. +0.05 speed or +0.1 strength) and play-tested before tuning.

### Update 14 limitations
- Equipment bonuses are configured locally through ScriptableObject mappings; the store catalog does not yet contain server-authoritative stat bonus columns. A modified client could alter local ScriptableObject values, so these bonuses must not control ranked, PvP or valuable server rewards.
- Inventory is loaded from Supabase, but progression remains PlayerPrefs-local. This is not cloud progression and does not prevent save editing.
- Current stat formulas are prototype balance values: Strength scales outgoing combat damage, Speed scales movement, Defence reduces incoming damage, and Defence/equipment can raise max health. They do not affect every ability or enemy damage source yet.
- The UI component remains a functional text/button adapter; a polished character profile, XP progress bar, skill-tree card visuals, titles and badges still need Unity scene assembly.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## Character identity, achievements & titles (Update 15)

Added:
- `NeoLifeAchievementDefinition`: configurable achievement ID, title, description, target count, badge Sprite and optional title unlock.
- `NeoLifeCharacterTitleDefinition`: title ID, display name, description and required player level.
- `NeoLifeAchievementManager`: tracks achievement progress, unlocks achievements/titles, supports title equip, and persists progress locally.
- `NeoLifeCharacterIdentityUI`: displays player level, XP progress bar, equipped title and unlocked-achievement count.
- `NeoLifePlayerProgression.LevelUp`: event emitted for each level reached so title progression can react.

### Unity setup
1. Add `NeoLifeAchievementManager` beside `NeoLifePlayerProgression` on the Player or persistent progression manager. Assign the Progression reference.
2. Create achievement assets with **Create → NEO LIFE → Progression → Achievement Definition**. Give each a unique ID, title, description, target count, optional badge Sprite and optional `unlocksTitleId`.
3. Create title assets with **Create → NEO LIFE → Progression → Character Title**. Use unique title IDs and configure the required level. Add all assets to the matching lists on Achievement Manager.
4. From gameplay event handlers, call `ReportProgress("achievement_id", amount)`. Example: report `first_fish` after a successful catch, `explorer_neo_city` after the region discovery event, or `wildlife_photographer` after a validated wildlife interaction. The caller must ensure the event is genuine and only reported once where appropriate.
5. For title equip UI buttons, connect OnClick to `NeoLifeCharacterIdentityUI.EquipTitle(titleId)` using the exact title ID. Only unlocked titles can be equipped.
6. Add `NeoLifeCharacterIdentityUI` to the character profile panel and assign progression, achievement manager, Level Text, Title Text, Achievement Summary Text, XP Progress Text and an optional Slider. The UI refreshes when local progression or achievement state changes.
7. Use badge Sprites in achievement cards and display locked/unlocked states by reading `GetProgress(achievementId)`; the manager exposes the achievement and title definitions as read-only lists.

### Daily/weekly challenge relationship
- Existing `NeoLifeRecurringMissionScheduler` provides local daily and weekly mission rotation/progress with UTC reset boundaries. It is a separate prototype from achievements.
- Mission progress and achievement progress should be reported from the same validated gameplay event handler, but avoid counting one event multiple times due to duplicate listeners.
- Daily/weekly mission state currently uses device PlayerPrefs and device-independent UTC calculation only; it is not server-authoritative and does not issue secure rewards.

### Update 15 limitations
- Achievement progress, title unlocks and equipped title are local PlayerPrefs data. They are not cloud-synced, tamper-resistant or shared across devices.
- The new achievement manager does not automatically observe all gameplay systems. Developers must connect event callbacks for exploration, quests, fishing, combat and collection in the Unity scene.
- The current UI is a functional legacy-Text/Slider adapter, not a finished visual profile/achievement gallery. Badge artwork, card layout, locked-state styling, level-up animation and notification presentation must be created in Unity.
- No coins, gems, XP or inventory rewards are granted by achievements in this prototype. Valuable rewards must be issued through a server-authoritative backend.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.


## NPC relationship prototype

Attach `NeoLifeNPCRelationship` to each resident NPC and assign a unique stable `npcId`. Configure gift item IDs and affinity changes in the Inspector. After a conversation completes, call `RecordConversation(true)` once for that NPC/day; reset the daily flag from the game's day-change event with `ResetDailyConversationFlag()`. Only call `TryGiveGift(itemId, true)` after the inventory/backend layer confirms ownership. The boolean is an integration guard, not a security boundary: client-side affinity is local prototype data and must not be treated as authoritative for competitive rewards, paid items or server grants. Cloud persistence, server-side gift consumption, dialogue branching and NPC schedule integration are not included yet.


## NPC daily life & social systems (Update 17)

Added:
- `NeoLifeNPCDailySchedule`: NavMeshAgent schedule with sleep, morning, work, lunch and leisure blocks. Assign home, work, cafe and leisure destination Transforms; schedule reads the existing `NeoLifeWorldClock.Hour`.
- `NeoLifeNPCFormReaction`: configurable Human/Snake/Dragon response lines and UnityEvents. Call `SetPlayerForm(0)`, `SetPlayerForm(1)` or `SetPlayerForm(2)` from the player's form-change event.
- `NeoLifeSocialReputation`: local reputation score with Beloved, Popular, Neutral, Unpopular and Outcast tiers. Call `RecordPositiveAction` or `RecordNegativeAction` after validated gameplay events.

### Unity setup
1. Add `NeoLifeNPCDailySchedule` to an NPC that already has a baked NavMesh and a `NavMeshAgent`. Assign the shared `NeoLifeWorldClock`, the agent, and destination Transforms for Home, Work, Cafe and Leisure.
2. Tune Wake Hour, Work Start, Lunch Start, Work End and Leisure End. Default example: wake 07:00, work 09:00, lunch 13:00–14:00, finish work 17:00, leisure until 22:00, then sleep. Set the clock's game-time speed to suit the desired day length.
3. Ensure all destination points are on or near the baked NavMesh. The component samples each destination before setting the agent path. If no valid destination is assigned for the current block, the NPC stops.
4. Add `NeoLifeNPCFormReaction` to residents that should react to Astra's transformations. Configure response entries for form 0 Human, 1 Snake and 2 Dragon, add dialogue text and optional UnityEvent reactions.
5. From the existing form switcher's successful form-changed callback, call `SetPlayerForm(int)` on nearby NPC reaction components or a small scene bridge. Do not call it every frame.
6. Add one `NeoLifeSocialReputation` component to the persistent player systems object. Call `RecordPositiveAction(points)` or `RecordNegativeAction(points)` only after a validated event such as helping a resident or causing a witnessed disturbance. Subscribe to `ReputationChanged` to refresh a reputation label.
7. Use `GetTier()` to show the current social tier in the profile or city UI.

### Update 17 limitations
- Daily schedules are local NavMesh destination switching, not a full job simulation. There are no work animations, salary payments, shift attendance, dynamic crowd schedules or NPC home interiors.
- The schedule reads the current session's `NeoLifeWorldClock`; it does not persist world time across sessions. All assigned destinations and a baked NavMesh are required.
- Form reactions expose dialogue/events but do not automatically open the existing dialogue panel; connect the `ReactionDialogue` event to the scene's dialogue UI bridge.
- Social reputation is stored in local PlayerPrefs and can be edited by a modified client. It is not cloud-synced, authoritative, multiplayer-visible or suitable for paid/competitive rewards.
- No job salary or wallet reward is granted. Any future currency must be validated and credited through a server-authoritative backend, never by local NPC scripts.
- The previous NPC relationship and gift-affinity component remains a local prototype; server-side gift consumption, affinity sync, family trees and branching dialogue are not included.
- No Unity Editor compile, Play Mode, Android test, APK build or deployment has been performed.
