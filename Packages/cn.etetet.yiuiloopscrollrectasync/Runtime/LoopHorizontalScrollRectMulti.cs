/*using XEngine.Runtime;
using System.Collections;
using ET;

namespace XEngine.Runtime.UI
{
    [AddComponentMenu("UI/Loop Horizontal Scroll Rect(MultiPrefab)", 52)]
    [DisallowMultipleComponent]
    public class LoopHorizontalScrollRectMulti : LoopScrollRectMulti
    {
        LoopHorizontalScrollRectMulti()
        {
            direction = LoopScrollRectDirection.Horizontal;
        }

        protected override float GetSize(RectTransform item, bool includeSpacing)
        {
            float size = includeSpacing ? contentSpacing : 0;
            if (m_GridLayout != null)
            {
                size += m_GridLayout.CellSize.X;
            }
            else
            {
                size += LayoutUtility.GetPreferredWidth(item);
            }
            size *= m_Content.LocalScale.X;
            return size;
        }

        protected override float GetDimension(Vector2 vector)
        {
            return -vector.X;
        }
        
        protected override float GetAbsDimension(Vector2 vector)
        {
            return vector.X;
        }

        protected override Vector2 GetVector(float value)
        {
            return new Vector2(-value, 0);
        }

        protected override void Awake()
        {
            base.Awake();
            if (m_Content)
            {
                GridLayoutGroup layout = m_Content.GetComponent<GridLayoutGroup>();
                if (layout != null && layout.GridConstraint != GridLayoutGroup.Constraint.FixedRowCount)
                {
                    Debug.LogError($"[LoopScrollRect] {this.GameObject.Name} 不支持的GridLayoutGroup约束 必须使用 FixedRowCount",this);
                }
            }
        }

        protected override async ETTask<(bool,Bounds,Bounds)> UpdateItems(Bounds viewBounds, Bounds contentBounds)
        {
            bool changed = false;

            // special case: handling move several page in one frame
            if ((viewBounds.Size.X < contentBounds.Min.X - viewBounds.Max.X) && itemTypeEnd > itemTypeStart)
            {
                float currentSize = contentBounds.Size.X;
                float elementSize = (currentSize - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                ReturnToTempPool(false, itemTypeEnd - itemTypeStart);
                itemTypeEnd = itemTypeStart;

                int offsetCount = Maths.FloorToInt((contentBounds.Min.X - viewBounds.Max.X) / (elementSize + contentSpacing));
                if (totalCount >= 0 && itemTypeStart - offsetCount * contentConstraintCount < 0)
                {
                    offsetCount = Maths.FloorToInt((float)(itemTypeStart) / contentConstraintCount);
                }
                itemTypeStart -= offsetCount * contentConstraintCount;
                if (totalCount >= 0)
                {
                    itemTypeStart = Maths.Max(itemTypeStart, 0);
                }
                itemTypeEnd = itemTypeStart;

                float offset = offsetCount * (elementSize + contentSpacing);
                m_Content.AnchoredPosition -= new Vector2(offset + (reverseDirection ? currentSize : 0), 0);
                contentBounds.Center -= new Vector3(offset + currentSize / 2, 0, 0);
                contentBounds.Size = Float3.Zero;

                changed = true;
            }

            if ((viewBounds.Min.X - contentBounds.Max.X > viewBounds.Size.X)  && itemTypeEnd > itemTypeStart)
            {
                int maxItemTypeStart = -1;
                if (totalCount >= 0)
                {
                    maxItemTypeStart = Maths.Max(0, totalCount - (itemTypeEnd - itemTypeStart));
                    maxItemTypeStart = (maxItemTypeStart / contentConstraintCount) * contentConstraintCount;
                }
                float currentSize = contentBounds.Size.X;
                float elementSize = (currentSize - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                ReturnToTempPool(true, itemTypeEnd - itemTypeStart);
                // TODO: fix with contentConstraint?
                itemTypeStart = itemTypeEnd;
            
                int offsetCount = Maths.FloorToInt((viewBounds.Min.X - contentBounds.Max.X) / (elementSize + contentSpacing));
                if (maxItemTypeStart >= 0 && itemTypeStart + offsetCount * contentConstraintCount > maxItemTypeStart)
                {
                    offsetCount = Maths.FloorToInt((float)(maxItemTypeStart - itemTypeStart) / contentConstraintCount);
                }
                itemTypeStart += offsetCount * contentConstraintCount;
                if (totalCount >= 0)
                {
                    itemTypeStart = Maths.Max(itemTypeStart, 0);
                }
                itemTypeEnd = itemTypeStart;

                float offset = offsetCount * (elementSize + contentSpacing);
                m_Content.AnchoredPosition += new Vector2(offset + (reverseDirection ? 0 : currentSize), 0);
                contentBounds.Center += new Vector3(offset + currentSize / 2, 0, 0);
                contentBounds.Size = Float3.Zero;

                changed = true;
            }

            if (viewBounds.Max.X > contentBounds.Max.X - m_ContentRightPadding)
            {
                float size = await NewItemAtEnd(), totalSize = size;
                while (size > 0 && viewBounds.Max.X > contentBounds.Max.X - m_ContentRightPadding + totalSize)
                {
                    size = await NewItemAtEnd();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Min.X < contentBounds.Min.X + m_ContentLeftPadding)
            {
                float size = await NewItemAtStart(), totalSize = size;
                while (size > 0 && viewBounds.Min.X < contentBounds.Min.X + m_ContentLeftPadding - totalSize)
                {
                    size = await NewItemAtStart();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Max.X < contentBounds.Max.X - threshold - m_ContentRightPadding)
            {
                float size = DeleteItemAtEnd(), totalSize = size;
                while (size > 0 && viewBounds.Max.X < contentBounds.Max.X - threshold - m_ContentRightPadding - totalSize)
                {
                    size = DeleteItemAtEnd();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Min.X > contentBounds.Min.X + threshold + m_ContentLeftPadding)
            {
                float size = DeleteItemAtStart(), totalSize = size;
                while (size > 0 && viewBounds.Min.X > contentBounds.Min.X + threshold + m_ContentLeftPadding + totalSize)
                {
                    size = DeleteItemAtStart();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (changed)
            {
                ClearTempPool();
            }

            return (changed,viewBounds,contentBounds);
        }
    }
}*/