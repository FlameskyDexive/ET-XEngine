/*using XEngine.Runtime;

using XEngine.Runtime.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using ET;

namespace XEngine.Runtime.UI
{
    public abstract class LoopScrollRectMulti : LoopScrollRectBase
    {
        [HideInInspector]
        [NonSerialized]
        public LoopScrollMultiDataSource dataSource = null;
        
        protected override void ProvideData(Transform transform, int index)
        {
            dataSource.ProvideData(transform, index);
        }
        
        // Multi Data Source cannot support TempPool
        protected override async ETTask<RectTransform> GetFromTempPool(int itemIdx)
        {
            RectTransform nextItem = (await prefabSource.GetObject(itemIdx)).Transform as RectTransform;
            nextItem.Transform.SetParent(m_Content, false);
            nextItem.GameObject.SetActive(true);

            ProvideData(nextItem, itemIdx);
            return nextItem;
        }

        protected override void ReturnToTempPool(bool fromStart, int count)
        {
            Debug.Assert(m_Content.ChildCount >= count);
            if (fromStart)
            {
                for (int i = count - 1; i >= 0; i--)
                {
                    prefabSource.ReturnObject(m_Content.GetChild(i));
                }
            }
            else
            {
                int t = m_Content.ChildCount - count;
                for (int i = m_Content.ChildCount - 1; i >= t; i--)
                {
                    prefabSource.ReturnObject(m_Content.GetChild(i));
                }
            }
        }

        protected override void ClearTempPool()
        {
        }
    }
}*/