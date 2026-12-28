using XEngine.Runtime;
using XEngine.Runtime.UI;
using System.Collections;
using ET;
using YIUIFramework;

namespace XEngine.Runtime.UI
{
    //[AddComponentMenu("UI/Loop Vertical Scroll Rect", 51)]
    [DisallowMultipleComponent]
    public class LoopVerticalScrollRect : LoopScrollRect
    {
        public LoopVerticalScrollRect()
        {
            direction = LoopScrollRectDirection.Vertical;
        }

        protected override float GetSize(RectTransform item, bool includeSpacing)
        {
            float size = includeSpacing ? contentSpacing : 0;
            if (m_GridLayout != null)
            {
                size += m_GridLayout.CellSize.Y;
            }
            else
            {
                size += item.GetPreferredHeight();
            }
            size *= m_Content.LocalScale.Y;
            return size;
        }

        protected override float GetDimension(Vector2 vector)
        {
            return vector.Y;
        }
        
        protected override float GetAbsDimension(Vector2 vector)
        {
            return vector.Y;
        }

        protected override Vector2 GetVector(float value)
        {
            return new Vector2(0, value);
        }

        protected virtual void Awake()
        {
            if (m_Content != null)
            {
                GridLayoutGroup layout = m_Content.GetComponent<GridLayoutGroup>();
                if (layout != null && layout.GridConstraint != GridLayoutGroup.Constraint.FixedColumnCount)
                {
                    Debug.LogError($"[LoopScrollRect] {this.GameObject.Name} 不支持的GridLayoutGroup约束 必须使用 FixedColumnCount");
                }
            }
        }

        protected override async ETTask<(bool,Bounds,Bounds)> UpdateItems(Bounds viewBounds, Bounds contentBounds)
        {
            bool changed = false;

            // special case: handling move several page in one frame
            if ((viewBounds.Size.Y < contentBounds.Min.Y - viewBounds.Max.Y) && itemTypeEnd > itemTypeStart)
            {
                int maxItemTypeStart = -1;
                if (totalCount >= 0)
                {
                    maxItemTypeStart = Maths.Max(0, totalCount - (itemTypeEnd - itemTypeStart));
                }
                float currentSize = contentBounds.Size.Y;
                float elementSize = (currentSize - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                ReturnToTempPool(true, itemTypeEnd - itemTypeStart);
                itemTypeStart = itemTypeEnd;

                int offsetCount = Maths.FloorToInt((contentBounds.Min.Y - viewBounds.Max.Y) / (elementSize + contentSpacing));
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
                m_Content.AnchoredPosition -= new Vector2(0, offset + (reverseDirection ? 0 : currentSize));
                contentBounds = AABB.FromCenterAndSize(contentBounds.Center - new Vector3(0, offset + currentSize / 2, 0), Float3.Zero);

                changed = true;
            }

            if ((viewBounds.Min.Y - contentBounds.Max.Y > viewBounds.Size.Y) && itemTypeEnd > itemTypeStart)
            {
                float currentSize = contentBounds.Size.Y;
                float elementSize = (currentSize - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                ReturnToTempPool(false, itemTypeEnd - itemTypeStart);
                itemTypeEnd = itemTypeStart;

                int offsetCount = Maths.FloorToInt((viewBounds.Min.Y - contentBounds.Max.Y) / (elementSize + contentSpacing));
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
                m_Content.AnchoredPosition += new Vector2(0, offset + (reverseDirection ? currentSize : 0));
                contentBounds = AABB.FromCenterAndSize(contentBounds.Center + new Vector3(0, offset + currentSize / 2, 0), Float3.Zero);

                changed = true;
            }
            // issue #149: new item before delete
            if (viewBounds.Min.Y < contentBounds.Min.Y + m_ContentBottomPadding)
            {
                float size = await NewItemAtEnd(), totalSize = size;
                while (size > 0 && viewBounds.Min.Y < contentBounds.Min.Y + m_ContentBottomPadding - totalSize)
                {
                    size = await NewItemAtEnd();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Max.Y > contentBounds.Max.Y - m_ContentTopPadding)
            {
                float size = await NewItemAtStart(), totalSize = size;
                while (size > 0 && viewBounds.Max.Y > contentBounds.Max.Y - m_ContentTopPadding + totalSize)
                {
                    size = await NewItemAtStart();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Min.Y > contentBounds.Min.Y + threshold + m_ContentBottomPadding)
            {
                float size = DeleteItemAtEnd(), totalSize = size;
                while (size > 0 && viewBounds.Min.Y > contentBounds.Min.Y + threshold + m_ContentBottomPadding + totalSize)
                {
                    size = DeleteItemAtEnd();
                    totalSize += size;
                }
                if (totalSize > 0)
                    changed = true;
            }

            if (viewBounds.Max.Y < contentBounds.Max.Y - threshold - m_ContentTopPadding)
            {
                float size = DeleteItemAtStart(), totalSize = size;
                while (size > 0 && viewBounds.Max.Y < contentBounds.Max.Y - threshold - m_ContentTopPadding - totalSize)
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
}