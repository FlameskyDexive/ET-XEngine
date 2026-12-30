using System;
using System.Collections.Generic;
using XEngine.Echo;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EnableClass]
    public class BindPointComparer : IEqualityComparer<BindPoint>
    {
        public bool Equals(BindPoint x, BindPoint y) => x == y;
        public int GetHashCode(BindPoint obj) => ((int)obj).GetHashCode();
    }

    [EnableClass]
    [Serializable]
    public class BindPointComponent : MonoBehaviour
    {
        [ShowInInspector]
        [SerializeField]
        public Dictionary<BindPoint, Transform> BindPoints = new(new BindPointComparer());

        [SerializeIgnore]
        private bool _resolved;

        public override void OnEnable()
        {
            base.OnEnable();
            EnsureResolved();
        }

        public Dictionary<BindPoint, Transform> GetBindPoints()
        {
            EnsureResolved();
            return BindPoints;
        }

        public bool TryGetBindPoint(BindPoint bindPoint, out Transform transform)
        {
            EnsureResolved();
            if (BindPoints.TryGetValue(bindPoint, out transform) && transform != null && transform.GameObject != null && transform.GameObject.IsValid())
            {
                return true;
            }

            transform = this.GameObject != null && this.GameObject.IsValid() ? this.GameObject.Transform : null;
            return transform != null;
        }

        private void EnsureResolved()
        {
            if (_resolved || this.GameObject == null || !this.GameObject.IsValid())
            {
                return;
            }

            _resolved = true;

            BindPoint[] standardPoints =
            {
                BindPoint.Base,
                BindPoint.Attack,
                BindPoint.Bullet,
                BindPoint.LeftHand,
                BindPoint.RightHand,
                BindPoint.Hitted,
                BindPoint.Buff,
                BindPoint.Head,
                BindPoint.HP,
            };

            foreach (BindPoint bp in standardPoints)
            {
                if (BindPoints.TryGetValue(bp, out Transform existing) && existing != null && existing.GameObject != null && existing.GameObject.IsValid())
                {
                    continue;
                }

                Transform resolved = ResolveOrCreateAnchor(bp);
                if (resolved != null)
                {
                    BindPoints[bp] = resolved;
                }
            }
        }

        private Transform ResolveOrCreateAnchor(BindPoint bp)
        {
            Transform root = this.GameObject.Transform;
            if (bp == BindPoint.Base)
            {
                return root;
            }

            if (bp == BindPoint.HP)
            {
                Transform hpPoint = FindChildRecursive(root, "HPPoint");
                if (hpPoint != null) return hpPoint;
            }
            else if (bp == BindPoint.Head)
            {
                Transform head = FindChildRecursive(root, "Head_M") ?? FindChildRecursive(root, "Head");
                if (head != null) return head;
            }

            string anchorName = $"BP_{bp}";
            Transform existingAnchor = FindChildRecursive(root, anchorName);
            if (existingAnchor != null)
            {
                return existingAnchor;
            }

            GameObject anchorGo = new GameObject(anchorName);
            anchorGo.Transform.SetParent(root, false);
            anchorGo.Transform.LocalPosition = GetDefaultOffset(bp);
            return anchorGo.Transform;
        }

        private static Float3 GetDefaultOffset(BindPoint bp)
        {
            return bp switch
            {
                BindPoint.Attack => new Float3(0f, 1.35f, 0.55f),
                BindPoint.Bullet => new Float3(0f, 1.35f, 0.55f),
                BindPoint.LeftHand => new Float3(-0.35f, 1.25f, 0.35f),
                BindPoint.RightHand => new Float3(0.35f, 1.25f, 0.35f),
                BindPoint.Hitted => new Float3(0f, 1.15f, 0f),
                BindPoint.Buff => new Float3(0f, 1.1f, 0f),
                BindPoint.Head => new Float3(0f, 1.85f, 0f),
                BindPoint.HP => new Float3(0f, 2.25f, 0f),
                _ => Float3.Zero,
            };
        }

        private static Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent == null || parent.GameObject == null || !parent.GameObject.IsValid())
            {
                return null;
            }

            foreach (GameObject child in parent.GameObject.Children)
            {
                if (child == null || !child.IsValid()) continue;
                if (child.Name == name) return child.Transform;
                Transform found = FindChildRecursive(child.Transform, name);
                if (found != null) return found;
            }

            return null;
        }
    }
}
