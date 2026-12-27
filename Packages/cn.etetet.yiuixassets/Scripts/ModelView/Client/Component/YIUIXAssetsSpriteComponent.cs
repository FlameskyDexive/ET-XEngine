using System.Collections.Generic;
using XEngine.Runtime;

namespace ET.Client
{
    /// <summary>
    /// YIUI Sprite 加载组件（对接 XAssets；支持可选图集映射表）。
    /// </summary>
    [ComponentOf(typeof(YIUILoadComponent))]
    public class YIUIXAssetsSpriteComponent : Entity, IAwake
    {
        public EntityRef<YIUILoadComponent> m_YIUILoadRef;
        public YIUILoadComponent YIUILoad => this.m_YIUILoadRef;

        public readonly Dictionary<string, string> m_SpritePathMap = new();
        public readonly Dictionary<Sprite, EngineObject> m_LoadedSprites = new();
    }
}
