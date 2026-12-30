using System;
using XEngine.Async;
using XEngine.Runtime;
using XEngine.Runtime.ParticleSystem;
using XEngine.Runtime.Resources;
using XEngine.Vector;

namespace ET.Client
{
    public static class EffectUnitHelper
    {
        private static void WarmupEffectAssets(GameObject effect)
        {
            if (effect == null || !effect.IsValid())
            {
                return;
            }

            foreach (ParticleSystemComponent ps in effect.GetComponentsInChildren<ParticleSystemComponent>())
            {
                if (ps == null) continue;
                ps.Material.EnsureLoaded();
                Material mat = ps.Material.Res;
                if (mat == null) continue;
                if (mat.ShaderRef.AssetID != Guid.Empty)
                {
                    AssetDatabase.Get(mat.ShaderRef.AssetID);
                }
                if (mat._properties != null)
                {
                    // Synchronously finish GPU texture upload for short-lived VFX particles so they never skip Frame 0.
                    foreach (string name in mat._properties.EnumerateNames())
                    {
                        AssetRef<Texture2D> texRef = mat._properties.GetTextureRef(name);
                        if (texRef.AssetID != Guid.Empty)
                        {
                            AssetDatabase.Get(texRef.AssetID);
                        }
                    }
                }
                mat.PrepareRenderAssets();
            }

            foreach (MeshRenderer mr in effect.GetComponentsInChildren<MeshRenderer>())
            {
                if (mr == null) continue;
                mr.Mesh.EnsureLoaded();
                if (mr.Materials == null) continue;
                foreach (AssetRef<Material> matRef in mr.Materials)
                {
                    if (matRef.AssetID != Guid.Empty)
                    {
                        AssetDatabase.Get(matRef.AssetID);
                    }
                }
            }
        }

        public static GameObject Create(Unit unit, BindPoint bindPoint, GameObject gameObject, bool worldPositionStays, int duration)
        {
            GameObjectComponent gameObjectComponent = unit.GetComponent<GameObjectComponent>();
            BindPointComponent bindPointComponent = gameObjectComponent.GameObject?.GetComponent<BindPointComponent>();
            Transform bindPointTransform = null;
            if (bindPointComponent != null)
            {
                bindPointComponent.GetBindPoints().TryGetValue(bindPoint, out bindPointTransform);
            }

            GameObject effect = gameObject;
            if (effect != null && effect.IsValid())
            {
                WarmupEffectAssets(effect);
                if (bindPointTransform != null)
                {
                    if (worldPositionStays)
                    {
                        var unitRoot = SceneFindHelper.Find("/Global/Unit");
                        if (unitRoot != null && unitRoot.IsValid()) effect.Transform.SetParent(unitRoot.Transform, false);
                        effect.Transform.Position = bindPointTransform.Position;
                        effect.Transform.Rotation = gameObjectComponent.GameObject.Transform.Rotation;
                    }
                    else
                    {
                        effect.Transform.SetParent(bindPointTransform, false);
                    }
                }
                else
                {
                    var unitRoot = SceneFindHelper.Find("/Global/Unit");
                    if (unitRoot != null && unitRoot.IsValid()) effect.Transform.SetParent(unitRoot.Transform, false);
                    if (gameObjectComponent?.GameObject != null && gameObjectComponent.GameObject.IsValid())
                    {
                        effect.Transform.Position = gameObjectComponent.GameObject.Transform.Position;
                        effect.Transform.Rotation = gameObjectComponent.GameObject.Transform.Rotation;
                    }
                }
            }

            if (effect != null && duration > 0)
            {
                DestroyAfterDelayAsync(effect, duration).Forget();
            }

            return effect;
        }

        public static GameObject Create(GameObject gameObject, Float3 pos, Quaternion quaternion, int duration)
        {
            if (gameObject != null && gameObject.IsValid())
            {
                WarmupEffectAssets(gameObject);
                var unitRoot = SceneFindHelper.Find("/Global/Unit");
                if (unitRoot != null && unitRoot.IsValid()) gameObject.Transform.SetParent(unitRoot.Transform, false);
                gameObject.Transform.Position = pos;
                gameObject.Transform.Rotation = quaternion;
                if (duration > 0)
                {
                    DestroyAfterDelayAsync(gameObject, duration).Forget();
                }
            }

            return gameObject;
        }

        private static async XTaskVoid DestroyAfterDelayAsync(GameObject target, int durationMs)
        {
            await XTask.Delay(TimeSpan.FromMilliseconds(durationMs));
            if (target != null && !target.IsDisposed)
            {
                EngineObject.Destroy(target);
            }
        }
    }
}
