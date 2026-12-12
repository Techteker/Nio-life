using UnityEngine;

namespace NeoLife.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class NeoLifeThirdPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        [Header("Movement")]
        [SerializeField] private float humanSpeed = 4.5f;
        [SerializeField] private float sprintSpeed = 7f;
        [SerializeField] private float snakeSpeed = 2.8f;
        [SerializeField] private float dragonSpeed = 8f;
        [SerializeField] private float rotationSharpness = 12f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float flyVerticalSpeed = 5f;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool jumpQueued;
        private bool sprintHeld;
        private float flyInput;

        public NeoLifeForm CurrentForm { get; private set; } = NeoLifeForm.Human;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ReadInput();
            MoveCharacter();
            UpdateAnimator();
        }

        private void ReadInput()
        {
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            moveInput = keyboard.sqrMagnitude > 0.01f ? Vector2.ClampMagnitude(keyboard, 1f) : NeoLifeMobileInput.Move;
            sprintHeld = Input.GetKey(KeyCode.LeftShift) || NeoLifeMobileInput.SprintHeld;
            if (Input.GetButtonDown("Jump")) jumpQueued = true;
            flyInput = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
            if (Mathf.Abs(NeoLifeMobileInput.Fly) > 0.01f) flyInput = NeoLifeMobileInput.Fly;
        }

        private void MoveCharacter()
        {
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 desired = forward * moveInput.y + right * moveInput.x;
            if (desired.sqrMagnitude > 1f) desired.Normalize();

            float speed = CurrentForm switch
            {
                NeoLifeForm.Snake => snakeSpeed,
                NeoLifeForm.Dragon => dragonSpeed,
                _ => sprintHeld ? sprintSpeed : humanSpeed
            };

            if (desired.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSharpness * Time.deltaTime);
            }

            Vector3 motion = desired * speed;
            if (CurrentForm == NeoLifeForm.Dragon)
            {
                verticalVelocity.y = flyInput * flyVerticalSpeed;
                if (jumpQueued) verticalVelocity.y = flyVerticalSpeed;
            }
            else
            {
                if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
                if (jumpQueued && controller.isGrounded && CurrentForm == NeoLifeForm.Human)
                    verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                verticalVelocity.y += gravity * Time.deltaTime;
            }

            controller.Move((motion + verticalVelocity) * Time.deltaTime);
            jumpQueued = false;
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;
            animator.SetFloat("Speed", moveInput.magnitude * (sprintHeld ? 1.5f : 1f), 0.12f, Time.deltaTime);
            animator.SetBool("IsGrounded", controller.isGrounded);
            animator.SetFloat("VerticalSpeed", verticalVelocity.y);
            animator.SetInteger("Form", (int)CurrentForm);
        }

        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void QueueJump() => jumpQueued = true;
        public void SetSprint(bool held) => sprintHeld = held;
        public void SetFly(float value) => flyInput = Mathf.Clamp(value, -1f, 1f);

        // Safe CharacterController teleport for checkpoint respawn and save restoration.
        public void TeleportTo(Vector3 position, Quaternion rotation)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;
            if (controller != null) controller.enabled = false;

            transform.SetPositionAndRotation(position, rotation);

            if (controller != null) controller.enabled = wasEnabled;
            verticalVelocity = Vector3.zero;
            moveInput = Vector2.zero;
            jumpQueued = false;
            sprintHeld = false;
            flyInput = 0f;
        }

        public void SetForm(NeoLifeForm form)
        {
            CurrentForm = form;
            verticalVelocity = Vector3.zero;
            if (form == NeoLifeForm.Snake)
            {
                controller.height = 0.8f;
                controller.center = new Vector3(0f, 0.4f, 0f);
            }
            else
            {
                controller.height = 1.8f;
                controller.center = new Vector3(0f, 0.9f, 0f);
            }
        }
    }

    public enum NeoLifeForm { Human = 0, Snake = 1, Dragon = 2 }
}