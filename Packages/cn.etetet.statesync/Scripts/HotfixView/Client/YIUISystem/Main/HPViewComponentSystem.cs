using System;
using XEngine.Runtime;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// Author  Lsy
    /// Date    2024.12.9
    /// Desc
    /// </summary>
    public static partial class HPViewComponentSystem
    {
        [EntitySystem]
        private static void YIUIInitialize(this HPViewComponent self)
        {
            self.m_OwnerUnit = self.Parent.GetParent<Unit>();

            var bindPoint = self.OwnerUnit?.GetComponent<GameObjectComponent>()?.GameObject?.GetComponent<BindPointComponent>()?.GetBindPoints();
            if (bindPoint != null)
            {
                if (!bindPoint.TryGetValue(BindPoint.HP, out self.HPPoint))
                {
                    Log.Error($" {self.OwnerUnit?.Config().Name} 没有找到 HP 点位");
                }
            }
            else
            {
                Log.Error($" {self.OwnerUnit?.Config().Name} 没有找到 BindPointComponent");
            }

            self.m_Numeric = self.OwnerUnit.NumericComponent;
        }

        [EntitySystem]
        private static void Destroy(this HPViewComponent self)
        {
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this HPViewComponent self)
        {
            await ETTask.CompletedTask;
            return true;
        }

        [EntitySystem]
        private static void LateUpdate(this HPViewComponent self)
        {
            if (self.UpdateHP() <= 0)
            {
                self.SetUICache();
                return;
            }

            if (self.HPPoint == null)
            {
                return;
            }

            if (self.Player == null)
            {
                var player = UnitHelper.GetMyUnitFromCurrentScene(self.Scene());
                if (player == null)
                {
                    self.m_Player = default;
                }
                else
                {
                    self.m_Player = player;
                }
            }

            if (self.Player == null)
            {
                self.SetUICache();
                return;
            }

            if (Float3.Distance(self.Player.Position, self.OwnerUnit.Position) <= 20)
            {
                var camGo = SceneFindHelper.Find("/Global/MainCamera");
                if (camGo == null || !camGo.IsValid()) camGo = SceneFindHelper.Find("MainCamera");
                if (camGo == null || !camGo.IsValid()) camGo = SceneFindHelper.Find("/Global/Main Camera");
                if (camGo == null || !camGo.IsValid()) camGo = SceneFindHelper.Find("Main Camera");
                var cam = camGo != null && camGo.IsValid() ? camGo.GetComponent<Camera>() : null;
                if (cam == null || !cam.IsValid())
                {
                    self.SetUICache();
                    return;
                }

                Float4 worldPos4 = new Float4(self.HPPoint.Position.X, self.HPPoint.Position.Y, self.HPPoint.Position.Z, 1f);
                Float4x4 vp = cam.NonJitteredProjectionMatrix * cam.ViewMatrix;
                Float4 clip = Float4x4.TransformPoint(worldPos4, vp);
                if (clip.W <= 0.001f)
                {
                    self.SetUICache();
                    return;
                }

                Float3 ndc = new Float3(clip.X / clip.W, clip.Y / clip.W, clip.Z / clip.W);
                if (ndc.Z < 0f || ndc.Z > 1f)
                {
                    self.SetUICache();
                    return;
                }

                float sw = cam.PixelWidth > 0 ? cam.PixelWidth : 1280f;
                float sh = cam.PixelHeight > 0 ? cam.PixelHeight : 720f;
                // Screen space (origin bottom-left for ScreenPointToLocalPointInRectangle)
                var screenPos = new Float2((ndc.X * 0.5f + 0.5f) * sw, (ndc.Y * 0.5f + 0.5f) * sh);

                if (self.UIBase.OwnerRectTransform.Transform.Parent == self.YIUIMgr().UICache.Transform)
                {
                    self.DynamicEvent(new EventMain_ShowHPView
                    {
                        HPView = self
                    }).Coroutine();
                }

                if (self.UIBase.OwnerRectTransform.Transform.Parent != self.YIUIMgr().UICache.Transform)
                {
                    float ax = ndc.X * 0.5f + 0.5f;
                    float ay = ndc.Y * 0.5f + 0.5f;
                    RectTransform rt = self.UIBase.OwnerRectTransform;
                    rt.AnchorMin = new Float2(ax, ay);
                    rt.AnchorMax = new Float2(ax, ay);
                    rt.Pivot = new Float2(0.5f, 0.5f);
                    rt.AnchoredPosition = Float2.Zero;
                }
            }
            else
            {
                self.SetUICache();
            }
        }

        private static void SetUICache(this HPViewComponent self)
        {
            if (self.UIBase.OwnerRectTransform.Transform.Parent != self.YIUIMgr().UICache.Transform)
            {
                self.UIBase.OwnerRectTransform.SetParent(self.YIUIMgr().UICache);
            }
        }

        private static float UpdateHP(this HPViewComponent self)
        {
            if (self.Numeric == null) return 0;
            var hp    = self.Numeric.GetAsInt(NumericType.HP);
            var maxHP = self.Numeric.GetAsInt(NumericType.MaxHP);
            if (hp == 0 && maxHP == 0) return 0;
            var ratio = maxHP <= 0 ? 0 : (float)hp / maxHP;
            self.u_DataHPRatio.SetValue(ratio);
            return ratio;
        }

        #region YIUIEvent开始

        #endregion YIUIEvent结束
    }
}