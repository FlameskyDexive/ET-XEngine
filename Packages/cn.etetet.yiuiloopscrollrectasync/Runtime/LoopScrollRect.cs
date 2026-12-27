using XEngine.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using ET;
using YIUIFramework;

namespace XEngine.Runtime.UI
{
    public abstract partial class LoopScrollRect : LoopScrollRectBase
    {
        [HideInInspector]
        [NonSerialized]
        public IYIUILoopScrollDataSource dataSource = null;

        protected override void ProvideData(Transform transform, int index)
        {
            dataSource.ProvideData(transform, index);
        }

        protected override async ETTask<RectTransform> GetFromTempPool(int itemIdx)
        {
            RectTransform nextItem = null;
            if (deletedItemTypeStart > 0)
            {
                deletedItemTypeStart--;
                nextItem = m_Content.Transform.GetChild(0).GameObject.RectTransform;
                nextItem.SetSiblingIndex(itemIdx - itemTypeStart + deletedItemTypeStart);
            }
            else if (deletedItemTypeEnd > 0)
            {
                deletedItemTypeEnd--;
                nextItem = m_Content.Transform.GetChild(m_Content.Transform.ChildCount - 1).GameObject.RectTransform;
                nextItem.SetSiblingIndex(itemIdx - itemTypeStart + deletedItemTypeStart);
            }
            else
            {
                var prefabObj = await prefabSource.GetObject(itemIdx);
                if (prefabObj == null)
                {   
                    Debug.LogError($"预制异步加载错误,没有加载到预制资源 请检查");
                    return null;
                }
                nextItem = prefabObj.RectTransform;
                nextItem.Transform.SetParent(m_Content.Transform, false);
                nextItem.GameObject.SetActive(true);
            }

            ProvideData(nextItem.Transform, itemIdx);
            return nextItem;
        }

        protected override void ReturnToTempPool(bool fromStart, int count)
        {
            if (fromStart)
                deletedItemTypeStart += count;
            else
                deletedItemTypeEnd += count;
        }

        protected override void ClearTempPool()
        {
            Debug.Assert(m_Content.Transform.ChildCount >= deletedItemTypeStart + deletedItemTypeEnd);
            if (deletedItemTypeStart > 0)
            {
                for (int i = deletedItemTypeStart - 1; i >= 0; i--)
                {
                    prefabSource.ReturnObject(m_Content.Transform.GetChild(i));
                }

                deletedItemTypeStart = 0;
            }

            if (deletedItemTypeEnd > 0)
            {
                int t = m_Content.Transform.ChildCount - deletedItemTypeEnd;
                for (int i = m_Content.Transform.ChildCount - 1; i >= t; i--)
                {
                    prefabSource.ReturnObject(m_Content.Transform.GetChild(i));
                }

                deletedItemTypeEnd = 0;
            }
        }
    }
}