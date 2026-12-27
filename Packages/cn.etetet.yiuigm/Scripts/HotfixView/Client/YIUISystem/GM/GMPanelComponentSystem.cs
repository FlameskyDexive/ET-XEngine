using System;
using YIUIFramework;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace ET.Client
{
    [FriendOf(typeof(GMPanelComponent))]
    public static partial class GMPanelComponentSystem
    {
        [EntitySystem]
        private static void YIUIInitialize(this GMPanelComponent self)
        {
            self._OpenGMViewKey = YIUIConstHelper.Const.OpenGMViewKey;
        }

        [EntitySystem]
        private static void Destroy(this GMPanelComponent self)
        {
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this GMPanelComponent self)
        {
            var rect = self.u_ComLimitRange.LocalRect;
            self._LimitSize = new Float2(rect.Size.X, rect.Size.Y);
            var InitX = Maths.Clamp(self._GMBtn_Pos_X.Value, 0, self._LimitSize.X);
            var InitY = Maths.Clamp(self._GMBtn_Pos_Y.Value, 0, self._LimitSize.Y);
            if (InitY == 0)
                InitY = self._LimitSize.Y;
            self.u_ComGMButton.AnchoredPosition = new Vector2(InitX, InitY);
            await ETTask.CompletedTask;
            return true;
        }

        [EntitySystem]
        private static void Update(this GMPanelComponent self)
        {
            if (self._OpenGMViewKey == KeyCode.Unknown) return;
            if (Input.GetKeyDown(self._OpenGMViewKey))
            {
                if (!self.UIPanel.CurrentOpenViewActiveSelf)
                {
                    self.OnEventOpenGMViewInvoke();
                }
                else
                {
                    if (self.UIPanel.CurrentOpenView != null)
                    {
                        var view = self.UIPanel.CurrentOpenView.GetParent<YIUIChild>().GetComponent<YIUIViewComponent>();
                        view.Close();
                    }
                }
            }
        }

        #region YIUIEvent开始

        [YIUIInvoke(GMPanelComponent.OnEventDragInvoke)]
        private static void OnEventDragInvoke(this GMPanelComponent self, object p1)
        {
            var data = (PointerEventData)p1;
            self.u_ComGMButton.AnchoredPosition = data.Position + self._Offset;
        }

        [YIUIInvoke(GMPanelComponent.OnEventEndDragInvoke)]
        private static void OnEventEndDragInvoke(this GMPanelComponent self, object p1)
        {
            var endPos = self.u_ComGMButton.AnchoredPosition;
            endPos.X                            = Maths.Clamp(endPos.X, 0, self._LimitSize.X);
            endPos.Y                            = Maths.Clamp(endPos.Y, 0, self._LimitSize.Y);
            self.u_ComGMButton.AnchoredPosition = endPos;
            self._GMBtn_Pos_X.Value             = endPos.X;
            self._GMBtn_Pos_Y.Value             = endPos.Y;
        }

        [YIUIInvoke(GMPanelComponent.OnEventBeginDragInvoke)]
        private static void OnEventBeginDragInvoke(this GMPanelComponent self, object p1)
        {
            var data = (PointerEventData)p1;
            self._Offset = self.u_ComGMButton.AnchoredPosition - data.Position;
        }

        [YIUIInvoke(GMPanelComponent.OnEventOpenGMViewInvoke)]
        private static void OnEventOpenGMViewInvoke(this GMPanelComponent self)
        {
            self.UIPanel.OpenViewAsync<GMViewComponent>().Coroutine();
        }

        #endregion YIUIEvent结束
    }
}