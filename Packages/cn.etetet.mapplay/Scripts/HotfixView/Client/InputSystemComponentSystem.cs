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

            if (Input.GetMouseButton(1))
            {
                Float2 delta = Input.MouseDelta;
                if (Float2.LengthSquared(delta) > 0.0001f)
                {
                    CinemachineComponent cinemachine = self.CinemachineComponent;
                    cinemachine?.RotationFollow(delta);
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                self.SelectTarget(default);
            }

            if (Input.GetKeyDown(KeyCode.Number1)) self.TriggerSpellSlot(0);
            if (Input.GetKeyDown(KeyCode.Number2)) self.TriggerSpellSlot(1);
            if (Input.GetKeyDown(KeyCode.Number3)) self.TriggerSpellSlot(2);
            if (Input.GetKeyDown(KeyCode.Number4)) self.TriggerSpellSlot(3);
            if (Input.GetKeyDown(KeyCode.Number5)) self.TriggerSpellSlot(4);
            if (Input.GetKeyDown(KeyCode.Number6)) self.TriggerSpellSlot(5);
            if (Input.GetKeyDown(KeyCode.Number0)) self.TriggerSpellSlot(10);
            if (Input.GetKeyDown(KeyCode.Minus)) self.TriggerSpellSlot(11);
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
            var camGo = SceneFindHelper.Find("/Global/MainCamera")
                ?? SceneFindHelper.Find("MainCamera")
                ?? SceneFindHelper.Find("/Global/Main Camera")
                ?? SceneFindHelper.Find("Main Camera");
            Camera mainCam = camGo != null && camGo.IsValid() ? camGo.GetComponent<Camera>() : null;
            if (mainCam == null || !mainCam.IsValid())
            {
                return;
            }

            float sw = mainCam.PixelWidth > 0 ? mainCam.PixelWidth : 1280f;
            float sh = mainCam.PixelHeight > 0 ? mainCam.PixelHeight : 720f;
            Int2 mousePosition = Input.MousePosition;
            Ray ray = mainCam.ScreenPointToRay(new Float2(mousePosition.X, mousePosition.Y), new Float2(sw, sh));
            const float maxDistance = 1000.0f;
            int unitLayer = LayerMask.NameToLayer("Unit");
            LayerMask mask = LayerMask.Everything;
            if (unitLayer >= 0) { mask = LayerMask.Nothing; mask.SetLayer(unitLayer); }
            if (!Physics.Raycast(ray.Origin, ray.Direction, out RaycastHit hit, maxDistance, mask))
            {
                return;
            }

            GameObject clickedObject = hit.Collider != null ? hit.Collider.GameObject : hit.Transform?.GameObject;
            if (clickedObject == null || !clickedObject.IsValid())
            {
                return;
            }

            GameObjectEntityRef gameObjectEntityRef = clickedObject.GetComponent<GameObjectEntityRef>();
            if (gameObjectEntityRef == null || !gameObjectEntityRef.IsValid())
            {
                gameObjectEntityRef = clickedObject.GetComponentInParent<GameObjectEntityRef>();
            }
            if (gameObjectEntityRef == null || gameObjectEntityRef.Entity is not Unit targetUnit)
            {
                return;
            }

            Unit myUnit = self.GetParent<Unit>();
            TargetComponent targetComp = myUnit.GetComponent<TargetComponent>();
            if (targetComp != null)
            {
                targetComp.Unit = targetUnit;
            }
            UnitClickHelper.Click(self.Root(), targetUnit.Id).Coroutine();
        }

        private static void ChangeTarget(this InputSystemComponent self, InputSystem.InputActionState.CallbackContext context)
        {
            Unit myUnit = self.GetParent<Unit>();
            UnitComponent unitComp = self.Scene().GetComponent<UnitComponent>();
            if (unitComp == null)
            {
                return;
            }

            TargetComponent targetComp = myUnit.GetComponent<TargetComponent>();
            long currentTargetId = targetComp?.Unit?.Id ?? 0;
            Unit best = null;
            Unit firstOther = null;
            bool passedCurrent = currentTargetId == 0;

            foreach (var kv in unitComp.Children)
            {
                if (kv.Value is not Unit candidate) continue;
                if (candidate.Id == myUnit.Id) continue;
                if (candidate.UnitType == UnitType.NPC && candidate.Config().Name == "CameraFollow") continue;

                firstOther ??= candidate;
                if (passedCurrent)
                {
                    best = candidate;
                    break;
                }
                if (candidate.Id == currentTargetId)
                {
                    passedCurrent = true;
                }
            }

            Unit chosen = best ?? firstOther;
            if (chosen == null)
            {
                return;
            }

            if (targetComp != null)
            {
                targetComp.Unit = chosen;
            }
            UnitClickHelper.Click(self.Root(), chosen.Id).Coroutine();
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
