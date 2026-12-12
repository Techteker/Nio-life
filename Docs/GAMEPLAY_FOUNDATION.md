# NEO LIFE — Gameplay Foundation

This is the first playable-code foundation, not a finished game build.

## Included scripts
- `NeoLifeThirdPersonController`: camera-relative movement, keyboard fallback, jump, sprint, gravity, and Human/Snake/Dragon movement profiles.
- `NeoLifeCameraFollow`: third-person follow camera with desktop mouse orbit and a mobile look-input method.
- `NeoLifeMobileInput`: static touch input bridge and a UI virtual joystick.
- `NeoLifeFormSwitcher`: UI-callable Human/Snake/Dragon switching with optional visual roots.

## Unity setup
1. Create a Unity 6 3D (URP) project with Android Build Support installed.
2. Copy the `Assets/Scripts` folder into the project.
3. Create a Player object, add a CharacterController, and attach `NeoLifeThirdPersonController`.
4. Create a Camera object, attach `NeoLifeCameraFollow`, and assign the Player as its target.
5. Add a Canvas with a joystick background and handle. Attach `NeoLifeMobileInput` and `NeoLifeVirtualJoystick`; assign their references.
6. Connect UI buttons to `NeoLifeMobileInput.SetSprint(bool)`, `SetFly(float)`, and `NeoLifeThirdPersonController.QueueJump()`. For transform buttons, call the matching method on `NeoLifeFormSwitcher`.
7. If using Animator, add parameters: Float `Speed`, Bool `IsGrounded`, Float `VerticalSpeed`, Int `Form`.

## Important integration limits
- The controller is a conventional Unity CharacterController. It does not itself render Gaussian-splat assets.
- Astra and Neo City are PINOC Gaussian-splat assets. Use the Viggle Splat Engine Unity package documented at https://viggle.ai/pinoc/app/plugin to render them.
- The character asset's 16k performance tier is the sensible first mobile test. The scene is one SPZ Gaussian-splat reconstruction with downAxis `-y`; do not treat it as a normal terrain mesh or NavMesh.
- The optional Snake/Dragon visual roots are placeholders until matching form assets are created/imported. The current PINOC library has Astra (Cat Elf Girl) only.
- The PINOC motion library clips are skeleton-only GLBs. They need a compatible rig/retarget workflow; they are not character models.

## Controls
- Desktop: WASD / arrow keys, Space to jump, Left Shift to sprint, E/Q to fly up/down in Dragon form, right mouse button to orbit camera.
- Mobile: connect on-screen joystick and action buttons through the public methods above.

## Test checklist
- [ ] Compile in Unity 6.
- [ ] Verify CharacterController capsule dimensions and ground collision.
- [ ] Connect joystick and action buttons in Canvas.
- [ ] Import Viggle Splat Engine and test Astra + Neo City on Android.
- [ ] Profile frame time, memory, thermal behavior, and battery on the target phone.
- [ ] Add real Snake/Dragon visual assets and retargeted animation clips.
