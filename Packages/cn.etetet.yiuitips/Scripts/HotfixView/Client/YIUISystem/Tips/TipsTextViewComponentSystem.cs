using System;
using YIUIFramework;
using XEngine.Runtime;

namespace ET.Client
{
    [FriendOf(typeof(TipsTextViewComponent))]
    public static partial class TipsTextViewComponentSystem
    {
        [EntitySystem]
        private static void YIUIInitialize(this TipsTextViewComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this TipsTextViewComponent self)
        {
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this TipsTextViewComponent self)
        {
            await ETTask.CompletedTask;
            return true;
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this TipsTextViewComponent self, ParamVo vo)
        {
            await ETTask.CompletedTask;
            var content = vo.Get<string>();
            if (string.IsNullOrEmpty(content))
            {
                Debug.LogError($"TextTipsView 必须有消息内容 请检查");
                return false;
            }

            self.u_DataMessageContent.SetValue(content);
            self.PlayAnimation().Coroutine();
            return true;
        }

        private static async ETTask PlayAnimation(this TipsTextViewComponent self)
        {
            EntityRef<TipsTextViewComponent> selfRef = self;
            var clip = self.u_ComAnimation?.CurrentClip ?? self.u_ComAnimation?.Clip.Res;
            if (clip != null)
            {
                self.u_ComAnimation.Play(clip);
                await self.Root().TimerComponent.WaitAsync((long)(clip.Duration * 1000));
            }
            self = selfRef;
            await self.UIView.CloseAsync();
        }

        #region YIUIEvent开始

        #endregion YIUIEvent结束
    }
}