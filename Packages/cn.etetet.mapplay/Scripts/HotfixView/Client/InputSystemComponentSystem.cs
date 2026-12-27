using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(InputSystemComponent))]
    public static partial class InputSystemComponentSystem
    {
        [EntitySystem]
        private static void Destroy(this InputSystemComponent self)
        {
            self.InputSystem?.Dispose();
        }

        [EntitySystem]
        private static void Awake(this InputSystemComponent self)
        {
            self.CinemachineComponent = self.GetParent<Unit>().GetComponent<CinemachineComponent>();

            self.InputSystem = new InputSystem();
            self.InputSystem.Player.Enable();

            self.InputSystem.Player.Look.performed += self.Look;
            self.InputSystem.Player.Jump.started += self.Jump;
            self.InputSystem.Player.SelectTarget.canceled += self.SelectTarget;
            self.InputSystem.Player.ChangeTarget.canceled += self.ChangeTarget;
            self.InputSystem.Player.Spell.started += self.CastSpell;
            self.InputSystem.Player.PetAttack.started += self.PetAttack;
        }

        [EntitySystem]
        private static void Update(this InputSystemComponent self)
        {
            if (self.InputSystem == null || !self.InputSystem.Player.Enabled)
            {
                return;
            }

            float moveX = 0f;
            float moveY = 0f;
            if (Input.GetKey(KeyCode.D)) moveX += 1f;
            if (Input.GetKey(KeyCode.A)) moveX -= 1f;
            if (Input.GetKey(KeyCode.W)) moveY += 1f;
            if (Input.GetKey(KeyCode.S)) moveY -= 1f;
            Float2 moveVec = new Float2(moveX, moveY);
            self.InputSystem.Player.Move.UpdateVector2(moveVec);

            if (self.InputSystem.Player.Move.IsPressed())
            {
                if (self.GetSingleton<TimeInfo>().ClientNow() - self.PressTime > 100)
                {
                    self.PressTime = self.GetSingleton<TimeInfo>().ClientNow();
                    self.Move(moveVec);
                }
            }

            if (Input.GetKeyDown(KeyCode.Number1)) self.TriggerSpellSlot(0);
            if (Input.GetKeyDown(KeyCode.Number2)) self.TriggerSpellSlot(1);
            if (Input.GetKeyDown(KeyCode.Number3)) self.TriggerSpellSlot(2);
            if (Input.GetKeyDown(KeyCode.Number4)) self.TriggerSpellSlot(3);
            if (Input.GetKeyDown(KeyCode.Tab)) self.ChangeTarget(default);
        }

        private static void Look(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
            Float2 v = context.ReadValue<Float2>();
            CinemachineComponent cinemachineComponent = self.CinemachineComponent;
            cinemachineComponent?.RotationFollow(v);
        }

        private static void Move(this InputSystemComponent self, Float2 v)
        {
            if (self.IsJumping)
            {
                return;
            }

            if (Float2.LengthSquared(v) < 0.000001f)
            {
                return;
            }

            Unit unit = self.GetParent<Unit>();
            Float2 dir = Float2.Normalize(v) * 2f;

            CinemachineComponent cinemachineComponent = self.CinemachineComponent;
            Float3 eulerAngles = cinemachineComponent?.Follow != null
                ? cinemachineComponent.Follow.LocalEulerAngles
                : Float3.Zero;
            eulerAngles.X = 0f;
            eulerAngles.Z = 0f;

            Float3 rotV = Quaternion.FromEuler(eulerAngles) * new Float3(dir.X, 0f, dir.Y);
            Float3 targetPos = rotV + unit.Position;

            unit.MoveToAsync(targetPos).Coroutine();
        }

        private static void SelectTarget(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
        }

        private static void ChangeTarget(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
        }

        private static void Jump(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
        }

        private static void PetAttack(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
            EventSystem.Instance.Publish(self.Scene(), new OnPetAttackTrigger() { Unit = self.GetParent<Unit>() });
        }

        private static void CastSpell(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
        }

        private static void TriggerSpellSlot(this InputSystemComponent self, int slotIndex)
        {
            int spellConfigId = slotIndex * 10 + 100000;
            EventSystem.Instance.Publish(self.Scene(), new OnSpellTrigger() { Unit = self.GetParent<Unit>(), SpellConfigId = spellConfigId });
        }
    }
}
