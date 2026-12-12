# NEO LIFE — Gameplay Foundation

This is the first playable-code foundation, not a finished game build.

## Included scripts
- `NeoLifeThirdPersonController`: camera-relative movement, keyboard fallback, jump, sprint, gravity, and Human/Snake/Dragon movement profiles.
- `NeoLifeCameraFollow`: third-person follow camera with desktop mouse orbit and mobile look-input support.
- `NeoLifeMobileInput`: static bridge for movement, sprint and flight input.
- `NeoLifeVirtualJoystick`: drag joystick with pointer tracking, clamped movement and automatic reset.
- `NeoLifeTouchCameraLook`: touch-drag camera orbit input.
- `NeoLifeMobileActionButton`: tap Jump and hold Sprint/Fly Up/Fly Down actions.
- `NeoLifeFormSwitcher`: UI-callable Human/Snake/Dragon switching with optional visual roots.
- `NeoLifeWorldStateBridge`: authenticated player position/form save and restore through the Supabase world-state client.

## Unity setup
1. Create a Unity 6 3D (URP) project with Android Build Support installed. Enable the legacy Input Manager or Active Input Handling = Both because the current desktop fallback reads `Input.GetAxis`, `Input.GetKey` and `Input.GetButtonDown`.
2. Copy the `Assets/Scripts` folder into the project.
3. Create a Player object, add a CharacterController, and attach `NeoLifeThirdPersonController`. Start with capsule height 1.8 and center Y 0.9.
4. Create a Camera object, attach `NeoLifeCameraFollow`, and assign the Player as its target. Assign this camera transform to the player's controller.
5. Add an EventSystem and a Canvas (Screen Space - Overlay is suitable for the first test). Add one `NeoLifeMobileInput` component to a scene object.
6. Create a circular joystick background Image with a child handle Image. Attach `NeoLifeVirtualJoystick` to the background and assign Background, Handle and MobileInput. Keep the background raycast target enabled.
7. Create a transparent Image over the right half of the screen and attach `NeoLifeTouchCameraLook`. Assign the CameraFollow component. Keep this look area behind action buttons in the Canvas hierarchy so buttons receive pointer events first.
8. Create UI buttons for Jump, Sprint, Fly Up and Fly Down. Add `NeoLifeMobileActionButton` to each and choose its Action Type in the Inspector. Jump is a tap; the other three are hold controls. Flight buttons only affect Dragon movement.
9. Create Human, Snake and Dragon buttons and connect their OnClick events to `NeoLifeFormSwitcher.SelectHuman`, `SelectSnake` and `SelectDragon`. Assign the player controller and any available visual roots.
10. If using Animator, add parameters: Float `Speed`, Bool `IsGrounded`, Float `VerticalSpeed`, Int `Form`.

## Important integration limits
- The controller uses a conventional Unity CharacterController. It does not itself render Gaussian-splat assets or provide collision for the reconstructed scene.
- Astra and Neo City are PINOC Gaussian-splat assets. Use the Viggle Splat Engine Unity package documented at https://viggle.ai/pinoc/app/plugin to render them.
- Start with Astra's 16k performance tier on Android and profile before trying 32k. The Neo City SPZ scene has downAxis `-y`; do not treat it as a normal terrain mesh or NavMesh. Add a separate collision/navigation layer for gameplay.
- The optional Snake/Dragon visual roots are placeholders until matching form assets are created/imported. The current PINOC library has Astra (Cat Elf Girl) only.
- PINOC motion library clips are skeleton-only GLBs. They need a compatible rig/retarget workflow; they are not character models.
- Supabase save/load is source-code integration only. Configure the Auth provider and test a real signup/login before relying on it. Never place a service-role/secret key in the Unity client.

## Controls
- Desktop: WASD / arrow keys, Space to jump, Left Shift to sprint, E/Q to fly up/down in Dragon form, right mouse button to orbit camera.
- Mobile: left-side virtual joystick; drag the right-side look area to orbit; tap Jump; hold Sprint or Dragon Fly Up/Down.

## Test checklist
- [ ] Compile all scripts in Unity 6 and resolve any package/API compatibility issues.
- [ ] Verify CharacterController capsule dimensions and ground collision.
- [ ] Test joystick with one finger and verify pointer release resets movement.
- [ ] Test right-side camera drag without blocking action buttons.
- [ ] Test Jump, Sprint and Dragon flight hold/release behavior.
- [ ] Import Viggle Splat Engine and test Astra + Neo City on Android.
- [ ] Connect Supabase Auth, test signup/login, then verify save/load at a checkpoint.
- [ ] Profile frame time, memory, thermal behavior and battery on the target phone.
- [ ] Add real Snake/Dragon visual assets and retargeted animation clips.
