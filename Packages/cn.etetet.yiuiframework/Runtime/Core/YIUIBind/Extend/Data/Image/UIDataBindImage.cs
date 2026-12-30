using System;
using ET;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [RequireComponent(typeof(Image))]
    [LabelText("Image 图片")]
    [AddComponentMenu("YIUIBind/Data/图片 【Image】 UIDataBindImage")]
    public sealed class UIDataBindImage : UIDataBindSelectBase
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("图片")]
        private Image m_Image;

        [SerializeField]
        [LabelText("自动调整图像大小")]
        private bool m_SetNativeSize = false;

        [SerializeField]
        [LabelText("可修改Enabled")]
        private bool m_ChangeEnabled = true;

        [NonSerialized]
        private string m_LastSpriteName;

        protected override int Mask()
        {
            return 1 << (int)EUIBindDataType.String;
        }

        protected override int SelectMax()
        {
            return 1;
        }

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            m_Image ??= GetComponent<Image>();
            if (!m_ChangeEnabled && !m_Image.Enabled)
            {
                Logger.LogError($"{GameObject.Name} 当前禁止修改Enabled 且当前处于隐藏状态 可能会出现问题 请检查");
            }
        }

        private void SetEnabled(bool set)
        {
            if (!m_ChangeEnabled) return;

            if (m_Image == null) return;

            m_Image.Enabled = set;
        }

        protected override void OnValueChanged()
        {
            if (!UIOperationHelper.IsPlaying())
            {
                return;
            }

            if (m_Image == null || GameObject == null) return;

            var dataValue = GetFirstValue<string>();

            if (string.IsNullOrEmpty(dataValue))
            {
                SetEnabled(false);
                return;
            }

            ChangeSprite(dataValue).Coroutine();
        }

        private async ETTask ChangeSprite(string resName)
        {
            using var _ = await ET.EventSystem.Instance?.YIUIInvokeEntityAsyncSafety<YIUIInvokeEntity_CoroutineLock, ETTask<Entity>>(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_CoroutineLock { Lock = this.GetHashCode() });

            if (m_LastSpriteName == resName && m_Image != null && m_Image.OverrideSprite != null)
            {
                SetEnabled(true);
                return;
            }

            var sprite = await ET.EventSystem.Instance?.YIUIInvokeEntityAsyncSafety<YIUIInvokeEntity_LoadSprite, ETTask<Sprite>>(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_LoadSprite { ResName = resName });

            if (sprite == null)
            {
                m_LastSpriteName = "";
                // Preserve prefab default sprite if one is already assigned (e.g. Mage portrait)
                if (m_Image == null || m_Image.Sprite.IsExplicitNull)
                {
                    SetEnabled(false);
                }
                return;
            }

            ReleaseLastSprite();

            if (this == null || GameObject == null)
            {
                ET.EventSystem.Instance?.YIUIInvokeEntitySyncSafety(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_ReleaseSprite { obj = sprite });
                return;
            }

            if (m_Image == null)
            {
                ET.EventSystem.Instance?.YIUIInvokeEntitySyncSafety(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_ReleaseSprite { obj = sprite });
                Logger.LogError($"{resName} 加载过程中 对象被摧毁了 || m_Image == null");
                return;
            }

            m_LastSprite = sprite;
            m_Image.OverrideSprite = sprite;
            m_Image.Enabled = true;
            m_Image.MarkDirty(UIDirtyFlags.Vertices | UIDirtyFlags.Material);
            if (m_SetNativeSize)
            {
                m_Image.SetNativeSize();
            }

            SetEnabled(true);
            m_LastSpriteName = resName;
        }

        protected override void UnBindData()
        {
            base.UnBindData();
            if (!UIOperationHelper.IsPlaying())
            {
                return;
            }

            ReleaseLastSprite();
        }

        private Sprite m_LastSprite;

        private void ReleaseLastSprite()
        {
            if (m_LastSprite != null)
            {
                if (m_Image != null && ReferenceEquals(m_Image.OverrideSprite, m_LastSprite))
                {
                    m_Image.OverrideSprite = null;
                }
                ET.EventSystem.Instance?.YIUIInvokeEntitySyncSafety(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_ReleaseSprite { obj = m_LastSprite });
                m_LastSprite = null;
            }
            m_LastSpriteName = null;
        }
    }
}