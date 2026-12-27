using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    /// <summary>
    /// 点击穿透组件（适配 XEngine.Runtime.UI.EventSystem）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/点击穿透 【YIUIClickEventPenetration】")]
    public class YIUIClickEventPenetration : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [LabelText("穿透 按下")]
        public bool Down = true;

        [LabelText("穿透 抬起")]
        public bool Up = true;

        [LabelText("穿透 点击")]
        public bool Click = true;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!this.Down) return;
            this.PassToNext(eventData, static (go, ed) =>
            {
                foreach (var c in go.GetComponents<MonoBehaviour>())
                    if (c is IPointerDownHandler h) { h.OnPointerDown(ed); return; }
            });
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!this.Up) return;
            this.PassToNext(eventData, static (go, ed) =>
            {
                foreach (var c in go.GetComponents<MonoBehaviour>())
                    if (c is IPointerUpHandler h) { h.OnPointerUp(ed); return; }
            });
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!this.Click) return;
            this.PassToNext(eventData, static (go, ed) =>
            {
                foreach (var c in go.GetComponents<MonoBehaviour>())
                    if (c is IPointerClickHandler h) { h.OnPointerClick(ed); return; }
            });
        }

        private void PassToNext(PointerEventData eventData, System.Action<GameObject, PointerEventData> dispatch)
        {
            GameObject selfGo = this.GameObject;
            if (selfGo == null)
            {
                return;
            }

            List<GameObject> candidates = selfGo.Parent != null
                ? new List<GameObject>(selfGo.Parent.Children)
                : new List<GameObject>();

            int selfIdx = candidates.IndexOf(selfGo);
            for (int i = selfIdx - 1; i >= 0; --i)
            {
                GameObject other = candidates[i];
                if (other == null || !other.EnabledInHierarchy)
                {
                    continue;
                }

                dispatch(other, eventData);
                break;
            }
        }
    }
}
