using XEngine.Runtime;
using XEngine.Runtime.Resources;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// XEngine 原生多通道 UI 效果组件（替代原版 Coffee.UIEffects.UIEffect）。
    /// 直接驱动引擎内置 <c>UIEffect.shader</c>（色调/灰度/复古、混色、模糊、溶解转场）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Effect/UIEffect")]
    public class UIEffect : MonoBehaviour, IMaterialModifier
    {
        [SerializeField]
        [LabelText("色调模式")]
        public ToneFilter toneFilter = ToneFilter.None;

        [SerializeField]
        [Range(0f, 1f)]
        [LabelText("色调强度")]
        public float toneIntensity = 0f;

        [SerializeField]
        [LabelText("混色模式")]
        public ColorFilter colorFilter = ColorFilter.None;

        [SerializeField]
        [Range(0f, 1f)]
        [LabelText("混色强度")]
        public float colorIntensity = 0f;

        [SerializeField]
        [LabelText("效果颜色")]
        public Color effectColor = Color.White;

        [SerializeField]
        [Range(0f, 1f)]
        [LabelText("模糊强度")]
        public float blurIntensity = 0f;

        [SerializeField]
        [LabelText("转场模式")]
        public TransitionFilter transitionFilter = TransitionFilter.None;

        [SerializeField]
        [Range(0f, 1f)]
        [LabelText("转场进度")]
        public float transitionProgress = 0f;

        [SerializeField]
        [Range(0.001f, 1f)]
        [LabelText("转场柔和度")]
        public float transitionSoftness = 0.1f;

        private Material m_EffectMaterial;

        public Material GetModifiedMaterial(Material baseMaterial) => this.GetModifiedUIMaterial(baseMaterial);

        public Material GetModifiedUIMaterial(Material baseMaterial)
        {
            if (this.toneFilter == ToneFilter.None &&
                this.colorFilter == ColorFilter.None &&
                this.blurIntensity <= 0.0001f &&
                this.transitionFilter == TransitionFilter.None)
            {
                return baseMaterial;
            }

            if (this.m_EffectMaterial == null)
            {
                this.m_EffectMaterial = GameCanvas.CreateUIEffectMaterial();
            }

            this.ApplyParameters(this.m_EffectMaterial);
            return this.m_EffectMaterial;
        }

        public void ApplyParameters(Material mat)
        {
            if (mat == null)
            {
                return;
            }

            mat.SetFloat("_ToneMode", (float)this.toneFilter);
            mat.SetFloat("_ToneIntensity", this.toneIntensity);
            mat.SetFloat("_ColorMode", (float)this.colorFilter);
            mat.SetFloat("_ColorIntensity", this.colorIntensity);
            mat.SetColor("_EffectColor", this.effectColor);
            mat.SetFloat("_BlurIntensity", this.blurIntensity);
            mat.SetFloat("_TransitionMode", (float)this.transitionFilter);
            mat.SetFloat("_TransitionProgress", this.transitionProgress);
            mat.SetFloat("_TransitionSoftness", this.transitionSoftness);
        }

        public void SetMaterialDirty()
        {
            if (this.m_EffectMaterial != null)
            {
                this.ApplyParameters(this.m_EffectMaterial);
            }

            this.GetComponent<Graphic>()?.SetMaterialDirty();
        }

        public override void OnDispose()
        {
            if (this.m_EffectMaterial != null)
            {
                EngineObject.Destroy(this.m_EffectMaterial);
                this.m_EffectMaterial = null;
            }

            base.OnDispose();
        }
    }
}
