
using XEngine.Runtime.UI;
using System;
using ET;
using YIUIFramework;

namespace XEngine.Runtime.UI
{
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]

    /// <summary>
    /// A component for making a child RectTransform scroll with reuseable content.
    /// </summary>
    /// <remarks>
    /// LoopScrollRect will not do any clipping on its own. Combined with a Mask component, it can be turned into a loop scroll view.
    /// </remarks>
    public abstract class LoopScrollRectBase : UIBehaviour,
            IBeginDragHandler,
            IEndDragHandler,
            IDragHandler,
            IScrollHandler,
            ILayoutElementHost,
            ILayoutGroupHost
    {
        public override void GenerateMesh(UIMeshBuilder builder, in UIContext context) { }
        public virtual bool IgnoreLayout => false;
        public virtual float MinWidth => -1f;
        public virtual float PreferredWidth => -1f;
        public virtual float FlexibleWidth => -1f;
        public virtual float MinHeight => -1f;
        public virtual float PreferredHeight => -1f;
        public virtual float FlexibleHeight => -1f;
        public virtual void Arrange(XEngine.Vector.Rect rect) { }
        //==========LoopScrollRect==========
        /// <summary>
        /// The scroll data source to fill items.
        /// </summary>
        [HideInInspector]
        [NonSerialized]
        public IYIUILoopScrollPrefabAsyncSource prefabSource = null;

        /// <summary>
        /// The scroll's total count for items with id in [0, totalCount]. Negative value like -1 means infinite items.
        /// </summary>
        [Tooltip("Total count, negative means INFINITE mode")]
        public int totalCount;

        /// <summary>
        /// [Optional] Helper for accurate size so we can achieve better scrolling.
        /// </summary>
        [HideInInspector]
        [NonSerialized]
        public LoopScrollSizeHelper sizeHelper = null;

        /// <summary>
        /// When threshold reached, we prepare new items outside view. This will be expanded to at least 1.5 * itemSize.
        /// </summary>
        protected float threshold = 0;

        /// <summary>
        /// Whether we use down-upsize or right-left direction?
        /// </summary>
        [Tooltip("Reverse direction for dragging")]
        public bool reverseDirection = false;

        /// <summary>
        /// The first item id in LoopScroll.
        /// </summary>
        protected int itemTypeStart = 0;

        /// <summary>
        /// The last item id in LoopScroll.
        /// </summary>
        protected int itemTypeEnd = 0;

        protected abstract float GetSize(RectTransform item, bool includeSpacing = true);
        protected abstract float GetDimension(Vector2 vector);
        protected abstract float GetAbsDimension(Vector2 vector);
        protected abstract Vector2 GetVector(float value);

        /// <summary>
        /// Direction for LoopScroll. This is a bit confusing with m_Horizontal/m_Vertical.
        /// </summary>
        protected enum LoopScrollRectDirection
        {
            Vertical,
            Horizontal,
        }

        protected LoopScrollRectDirection direction = LoopScrollRectDirection.Horizontal;

        private bool m_ContentSpaceInit = false;
        private float m_ContentSpacing = 0;
        protected float m_ContentLeftPadding = 0;
        protected float m_ContentRightPadding = 0;
        protected float m_ContentTopPadding = 0;
        protected float m_ContentBottomPadding = 0;
        protected GridLayoutGroup m_GridLayout = null;

        protected float contentSpacing
        {
            get
            {
                if (m_ContentSpaceInit)
                {
                    return m_ContentSpacing;
                }

                m_ContentSpaceInit = true;
                m_ContentSpacing = 0;
                if (m_Content != null)
                {
                    HorizontalOrVerticalLayoutGroup layout1 = m_Content.GetComponent<HorizontalOrVerticalLayoutGroup>();
                    if (layout1 != null)
                    {
                        m_ContentSpacing = layout1.Spacing;
                        m_ContentLeftPadding = layout1.PaddingLeft;
                        m_ContentRightPadding = layout1.PaddingRight;
                        m_ContentTopPadding = layout1.PaddingTop;
                        m_ContentBottomPadding = layout1.PaddingBottom;
                    }

                    m_GridLayout = m_Content.GetComponent<GridLayoutGroup>();
                    if (m_GridLayout != null)
                    {
                        m_ContentSpacing = GetAbsDimension(m_GridLayout.Spacing);
                        m_ContentLeftPadding = m_GridLayout.PaddingLeft;
                        m_ContentRightPadding = m_GridLayout.PaddingRight;
                        m_ContentTopPadding = m_GridLayout.PaddingTop;
                        m_ContentBottomPadding = m_GridLayout.PaddingBottom;
                    }
                }

                return m_ContentSpacing;
            }
        }

        private bool m_ContentConstraintCountInit = false;
        private int m_ContentConstraintCount = 0;

        protected int contentConstraintCount
        {
            get
            {
                if (m_ContentConstraintCountInit)
                {
                    return m_ContentConstraintCount;
                }

                m_ContentConstraintCountInit = true;
                m_ContentConstraintCount = 1;
                if (m_Content != null)
                {
                    GridLayoutGroup layout2 = m_Content.GetComponent<GridLayoutGroup>();
                    if (layout2 != null)
                    {
                        if (layout2.GridConstraint == GridLayoutGroup.Constraint.Flexible)
                        {
                            Debug.LogWarning("[LoopScrollRect] Flexible not supported yet");
                        }

                        m_ContentConstraintCount = layout2.ConstraintCount;
                    }
                }

                return m_ContentConstraintCount;
            }
        }

        /// <summary>
        /// The first line in scroll. Grid may have multiply items in one line.
        /// </summary>
        protected int StartLine
        {
            get
            {
                return Maths.CeilToInt((float)(itemTypeStart) / contentConstraintCount);
            }
        }

        /// <summary>
        /// Current line count in scroll. Grid may have multiply items in one line.
        /// </summary>
        protected int CurrentLines
        {
            get
            {
                return Maths.CeilToInt((float)(itemTypeEnd - itemTypeStart) / contentConstraintCount);
            }
        }

        /// <summary>
        /// Total line count in scroll. Grid may have multiply items in one line.
        /// </summary>
        protected int TotalLines
        {
            get
            {
                return Maths.CeilToInt((float)(totalCount) / contentConstraintCount);
            }
        }

        protected virtual async ETTask<(bool, Bounds, Bounds)> UpdateItems(Bounds viewBounds, Bounds contentBounds)
        {
            await ETTask.CompletedTask;
            return (false, viewBounds, contentBounds);
        }

        //==========LoopScrollRect==========

        /// <summary>
        /// A setting for which behavior to use when content moves beyond the confines of its container.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Scrollbar newScrollBar;
        ///
        ///     //Called when a button is pressed
        ///     public void Example(int option)
        ///     {
        ///         if (option == 0)
        ///         {
        ///             myScrollRect.movementType = ScrollRect.MovementType.Clamped;
        ///         }
        ///         else if (option == 1)
        ///         {
        ///             myScrollRect.movementType = ScrollRect.MovementType.Elastic;
        ///         }
        ///         else if (option == 2)
        ///         {
        ///             myScrollRect.movementType = ScrollRect.MovementType.Unrestricted;
        ///         }
        ///     }
        /// }
        /// </code>
        /// </example>
        public enum MovementType
        {
            /// <summary>
            /// Unrestricted movement. The content can move forever.
            /// </summary>
            Unrestricted,

            /// <summary>
            /// Elastic movement. The content is allowed to temporarily move beyond the container, but is pulled back elastically.
            /// </summary>
            Elastic,

            /// <summary>
            /// Clamped movement. The content can not be moved beyond its container.
            /// </summary>
            Clamped,
        }

        /// <summary>
        /// Enum for which behavior to use for scrollbar visibility.
        /// </summary>
        public enum ScrollbarVisibility
        {
            /// <summary>
            /// Always show the scrollbar.
            /// </summary>
            Permanent,

            /// <summary>
            /// Automatically hide the scrollbar when no scrolling is needed on this axis. The viewport rect will not be changed.
            /// </summary>
            AutoHide,

            /// <summary>
            /// Automatically hide the scrollbar when no scrolling is needed on this axis, and expand the viewport rect accordingly.
            /// </summary>
            /// <remarks>
            /// When this setting is used, the scrollbar and the viewport rect become driven, meaning that values in the RectTransform are calculated automatically and can't be manually edited.
            /// </remarks>
            AutoHideAndExpandViewport,
        }

        [Serializable]

        /// <summary>
        /// Event type used by the ScrollRect.
        /// </summary>
        public class ScrollRectEvent : UnityEvent<Vector2>
        {
        }

        [SerializeField]
        protected RectTransform m_Content; //==========LoopScrollRect==========

        /// <summary>
        /// The content that can be scrolled. It should be a child of the GameObject with ScrollRect on it.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public RectTransform scrollableContent;
        ///
        ///     //Do this when the Save button is selected.
        ///     public void Start()
        ///     {
        ///         // assigns the contect that can be scrolled using the ScrollRect.
        ///         myScrollRect.content = scrollableContent;
        ///     }
        /// }
        /// </code>
        /// </example>
        public RectTransform content { get { return m_Content; } set { m_Content = value; } }

        [SerializeField]
        private bool m_Horizontal = true;

        /// <summary>
        /// Should horizontal scrolling be enabled?
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///
        ///     public void Start()
        ///     {
        ///         // Is horizontal scrolling enabled?
        ///         if (myScrollRect.horizontal == true)
        ///         {
        ///             Debug.Log("Horizontal Scrolling is Enabled!");
        ///         }
        ///     }
        /// }
        /// </code>
        /// </example>
        public bool horizontal { get { return m_Horizontal; } set { m_Horizontal = value; } }

        [SerializeField]
        private bool m_Vertical = true;

        /// <summary>
        /// Should vertical scrolling be enabled?
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///
        ///     public void Start()
        ///     {
        ///         // Is Vertical scrolling enabled?
        ///         if (myScrollRect.vertical == true)
        ///         {
        ///             Debug.Log("Vertical Scrolling is Enabled!");
        ///         }
        ///     }
        /// }
        /// </code>
        /// </example>
        public bool vertical { get { return m_Vertical; } set { m_Vertical = value; } }

        [SerializeField]
        private MovementType m_MovementType = MovementType.Elastic;

        /// <summary>
        /// The behavior to use when the content moves beyond the scroll rect.
        /// </summary>
        public MovementType movementType { get { return m_MovementType; } set { m_MovementType = value; } }

        [SerializeField]
        private float m_Elasticity = 0.1f;

        /// <summary>
        /// The amount of elasticity to use when the content moves beyond the scroll rect.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///
        ///     public void Start()
        ///     {
        ///         // assigns a new value to the elasticity of the scroll rect.
        ///         // The higher the number the longer it takes to snap back.
        ///         myScrollRect.elasticity = 3.0f;
        ///     }
        /// }
        /// </code>
        /// </example>
        public float elasticity { get { return m_Elasticity; } set { m_Elasticity = value; } }

        [SerializeField]
        private bool m_Inertia = true;

        /// <summary>
        /// Should movement inertia be enabled?
        /// </summary>
        /// <remarks>
        /// Inertia means that the scrollrect content will keep scrolling for a while after being dragged. It gradually slows down according to the decelerationRate.
        /// </remarks>
        public bool inertia { get { return m_Inertia; } set { m_Inertia = value; } }

        [SerializeField]
        private float m_DecelerationRate = 0.135f; // Only used when inertia is enabled

        /// <summary>
        /// The rate at which movement slows down.
        /// </summary>
        /// <remarks>
        /// The deceleration rate is the speed reduction per second. A value of 0.5 halves the speed each second. The default is 0.135. The deceleration rate is only used when inertia is enabled.
        /// </remarks>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///
        ///     public void Start()
        ///     {
        ///         // assigns a new value to the decelerationRate of the scroll rect.
        ///         // The higher the number the longer it takes to decelerate.
        ///         myScrollRect.decelerationRate = 5.0f;
        ///     }
        /// }
        /// </code>
        /// </example>
        public float decelerationRate { get { return m_DecelerationRate; } set { m_DecelerationRate = value; } }

        [SerializeField]
        private float m_ScrollSensitivity = 1.0f;

        /// <summary>
        /// The sensitivity to scroll wheel and track pad scroll events.
        /// </summary>
        /// <remarks>
        /// Higher values indicate higher sensitivity.
        /// </remarks>
        public float scrollSensitivity { get { return m_ScrollSensitivity; } set { m_ScrollSensitivity = value; } }

        [SerializeField]
        private RectTransform m_Viewport;

        /// <summary>
        /// Reference to the viewport RectTransform that is the parent of the content RectTransform.
        /// </summary>
        public RectTransform viewport
        {
            get { return m_Viewport; }
            set
            {
                m_Viewport = value;
                SetDirtyCaching();
            }
        }

        [SerializeField]
        private Scrollbar m_HorizontalScrollbar;

        /// <summary>
        /// Optional Scrollbar object linked to the horizontal scrolling of the ScrollRect.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Scrollbar newScrollBar;
        ///
        ///     public void Start()
        ///     {
        ///         // Assigns a scroll bar element to the ScrollRect, allowing you to scroll in the horizontal axis.
        ///         myScrollRect.horizontalScrollbar = newScrollBar;
        ///     }
        /// }
        /// </code>
        /// </example>
        public Scrollbar horizontalScrollbar
        {
            get
            {
                return m_HorizontalScrollbar;
            }
            set
            {
                if (m_HorizontalScrollbar != null)
                    m_HorizontalScrollbar.OnValueChanged -= SetHorizontalNormalizedPosition;
                m_HorizontalScrollbar = value;
                if (m_HorizontalScrollbar != null)
                    m_HorizontalScrollbar.OnValueChanged += SetHorizontalNormalizedPosition;
                SetDirtyCaching();
            }
        }

        [SerializeField]
        private Scrollbar m_VerticalScrollbar;

        /// <summary>
        /// Optional Scrollbar object linked to the vertical scrolling of the ScrollRect.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Scrollbar newScrollBar;
        ///
        ///     public void Start()
        ///     {
        ///         // Assigns a scroll bar element to the ScrollRect, allowing you to scroll in the vertical axis.
        ///         myScrollRect.verticalScrollbar = newScrollBar;
        ///     }
        /// }
        /// </code>
        /// </example>
        public Scrollbar verticalScrollbar
        {
            get
            {
                return m_VerticalScrollbar;
            }
            set
            {
                if (m_VerticalScrollbar != null)
                    m_VerticalScrollbar.OnValueChanged -= SetVerticalNormalizedPosition;
                m_VerticalScrollbar = value;
                if (m_VerticalScrollbar != null)
                    m_VerticalScrollbar.OnValueChanged += SetVerticalNormalizedPosition;
                SetDirtyCaching();
            }
        }

        [SerializeField]
        private ScrollbarVisibility m_HorizontalScrollbarVisibility;

        /// <summary>
        /// The mode of visibility for the horizontal scrollbar.
        /// </summary>
        public ScrollbarVisibility horizontalScrollbarVisibility
        {
            get { return m_HorizontalScrollbarVisibility; }
            set
            {
                m_HorizontalScrollbarVisibility = value;
                SetDirtyCaching();
            }
        }

        [SerializeField]
        private ScrollbarVisibility m_VerticalScrollbarVisibility;

        /// <summary>
        /// The mode of visibility for the vertical scrollbar.
        /// </summary>
        public ScrollbarVisibility verticalScrollbarVisibility
        {
            get { return m_VerticalScrollbarVisibility; }
            set
            {
                m_VerticalScrollbarVisibility = value;
                SetDirtyCaching();
            }
        }

        [SerializeField]
        private float m_HorizontalScrollbarSpacing;

        /// <summary>
        /// The space between the scrollbar and the viewport.
        /// </summary>
        public float horizontalScrollbarSpacing
        {
            get { return m_HorizontalScrollbarSpacing; }
            set
            {
                m_HorizontalScrollbarSpacing = value;
                SetDirty();
            }
        }

        [SerializeField]
        private float m_VerticalScrollbarSpacing;

        /// <summary>
        /// The space between the scrollbar and the viewport.
        /// </summary>
        public float verticalScrollbarSpacing
        {
            get { return m_VerticalScrollbarSpacing; }
            set
            {
                m_VerticalScrollbarSpacing = value;
                SetDirty();
            }
        }

        [SerializeField]
        private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

        /// <summary>
        /// Callback executed when the position of the child changes.
        /// </summary>
        /// <remarks>
        /// onValueChanged is used to watch for changes in the ScrollRect object.
        /// The onValueChanged call will use the UnityEvent.AddListener API to watch for
        /// changes.  When changes happen script code provided by the user will be called.
        /// The UnityEvent.AddListener API for UI.ScrollRect._onValueChanged takes a Vector2.
        ///
        /// Note: The editor allows the onValueChanged value to be set up manually.For example the
        /// value can be set to run only a runtime.  The object and script function to call are also
        /// provided here.
        ///
        /// The onValueChanged variable can be alternatively set-up at runtime.The script example below
        /// shows how this can be done.The script is attached to the ScrollRect object.
        /// </remarks>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using XEngine.Runtime.UI;
        ///
        /// public class ExampleScript : MonoBehaviour
        /// {
        ///     static ScrollRect scrollRect;
        ///
        ///     void Start()
        ///     {
        ///         scrollRect = GetComponent<ScrollRect>();
        ///         scrollRect.OnValueChanged += ListenerMethod;
        ///     }
        ///
        ///     public void ListenerMethod(Vector2 value)
        ///     {
        ///         Debug.Log("ListenerMethod: " + value);
        ///     }
        /// }
        /// </code>
        /// </example>
        public ScrollRectEvent onValueChanged { get { return m_OnValueChanged; } set { m_OnValueChanged = value; } }

        // The offset from handle position to mouse down position
        private Vector2 m_PointerStartLocalCursor = Float2.Zero;
        protected Vector2 m_ContentStartPosition = Float2.Zero;

        private RectTransform m_ViewRect;

        protected RectTransform viewRect
        {
            get
            {
                if (m_ViewRect == null)
                    m_ViewRect = m_Viewport;
                if (m_ViewRect == null)
                    m_ViewRect = RectTransform;
                return m_ViewRect;
            }
        }

        protected Bounds m_ContentBounds;
        private Bounds m_ViewBounds;

        private Vector2 m_Velocity;

        /// <summary>
        /// The current velocity of the content.
        /// </summary>
        /// <remarks>
        /// The velocity is defined in units per second.
        /// </remarks>
        public Vector2 velocity { get { return m_Velocity; } set { m_Velocity = value; } }

        private bool m_Dragging;
        private bool m_Scrolling;

        private Vector2 m_PrevPosition = Float2.Zero;
        private Bounds m_PrevContentBounds;
        private Bounds m_PrevViewBounds;

        [NonSerialized]
        private bool m_HasRebuiltLayout = false;

        private bool m_HSliderExpand;
        private bool m_VSliderExpand;
        private float m_HSliderHeight;
        private float m_VSliderWidth;

        [System.NonSerialized]
        private RectTransform m_Rect;

        private RectTransform rectTransform
        {
            get
            {
                if (m_Rect == null)
                    m_Rect = GetComponent<RectTransform>();
                return m_Rect;
            }
        }

        private RectTransform m_HorizontalScrollbarRect;
        private RectTransform m_VerticalScrollbarRect;

        private DrivenRectTransformTracker m_Tracker;

        protected LoopScrollRectBase()
        {
        }

        //==========LoopScrollRect==========
        #if XENGINE_EDITOR
        protected override void Awake()
        {
            base.Awake();
            if (Application.IsPlaying)
            {
                float value = (reverseDirection ^ (direction == LoopScrollRectDirection.Horizontal)) ? 0 : 1;
                if (m_Content != null)
                {
                    Debug.Assert(GetAbsDimension(m_Content.Pivot) == value, $"{this.GameObject.Name} pivot 设置错误 不符合要求 LoopScroll", this);
                    Debug.Assert(GetAbsDimension(m_Content.AnchorMin) == value, $"{this.GameObject.Name} anchorMin 设置错误 不符合要求 LoopScroll", this);
                    Debug.Assert(GetAbsDimension(m_Content.AnchorMax) == value, $"{this.GameObject.Name} anchorMax 设置错误 不符合要求 LoopScroll", this);
                }

                //不需要这个断言
                /*if (direction == LoopScrollRectDirection.Vertical)
                    Debug.Assert(m_Vertical && !m_Horizontal, this);
                else
                    Debug.Assert(!m_Vertical && m_Horizontal, this);*/
            }
        }
        #endif

        public void ClearCells()
        {
            if (Application.IsPlaying)
            {
                itemTypeStart = 0;
                itemTypeEnd = 0;
                totalCount = 0;
                for (int i = m_Content.Transform.ChildCount - 1; i >= 0; i--)
                {
                    prefabSource.ReturnObject(m_Content.Transform.GetChild(i));
                }
            }
        }

        public int GetFirstItem(out float offset)
        {
            if (direction == LoopScrollRectDirection.Vertical)
                offset = m_ViewBounds.Max.Y - m_ContentBounds.Max.Y;
            else
                offset = m_ContentBounds.Min.X - m_ViewBounds.Min.X;
            int idx = 0;
            if (itemTypeEnd > itemTypeStart)
            {
                float size = GetSize(m_Content.Transform.GetChild(0).GameObject.RectTransform, false);
                while (size + offset <= 0 && itemTypeStart + idx + contentConstraintCount < itemTypeEnd)
                {
                    offset += size;
                    idx += contentConstraintCount;
                    size = GetSize(m_Content.Transform.GetChild(idx).GameObject.RectTransform);
                }
            }

            return idx + itemTypeStart;
        }

        public int GetLastItem(out float offset)
        {
            if (direction == LoopScrollRectDirection.Vertical)
                offset = m_ContentBounds.Min.Y - m_ViewBounds.Min.Y;
            else
                offset = m_ViewBounds.Max.X - m_ContentBounds.Max.X;
            int idx = 0;
            if (itemTypeEnd > itemTypeStart)
            {
                int totalChildCount = m_Content.Transform.ChildCount;
                float size = GetSize(m_Content.Transform.GetChild(totalChildCount - idx - 1).GameObject.RectTransform, false);
                while (size + offset <= 0 && itemTypeStart < itemTypeEnd - idx - contentConstraintCount)
                {
                    offset += size;
                    idx += contentConstraintCount;
                    size = GetSize(m_Content.Transform.GetChild(totalChildCount - idx - 1).GameObject.RectTransform);
                }
            }

            offset = -offset;
            return itemTypeEnd - idx - 1;
        }

        public async ETTask ScrollToCell(int index, float speed)
        {
            if (totalCount >= 0 && (index < 0 || index >= totalCount))
            {
                Debug.LogError($"invalid index {index}");
                return;
            }

            // LoopScrollRect uses ETTask
            if (speed <= 0)
            {
                await RefillCells(index);
                return;
            }

            await ScrollToCellCoroutine(index, speed);
        }

        public async ETTask ScrollToCellWithinTime(int index, float time)
        {
            if (totalCount >= 0 && (index < 0 || index >= totalCount))
            {
                Debug.LogError($"invalid index {index}");
                return;
            }

            // LoopScrollRect uses ETTask
            if (time <= 0)
            {
                await RefillCells(index);
                return;
            }

            float dist = 0;
            float offset = 0;
            int currentFirst = reverseDirection ? GetLastItem(out offset) : GetFirstItem(out offset);

            int TargetLine = (index / contentConstraintCount);
            int CurrentLine = (currentFirst / contentConstraintCount);

            if (TargetLine == CurrentLine)
            {
                dist = offset;
            }
            else
            {
                if (sizeHelper != null)
                {
                    dist = GetDimension(sizeHelper.GetItemsSize(currentFirst) - sizeHelper.GetItemsSize(index)) +
                            contentSpacing * (CurrentLine - TargetLine - 1);
                    dist += offset;
                }
                else
                {
                    float elementSize = (GetAbsDimension(new Float2(m_ContentBounds.Size.X, m_ContentBounds.Size.Y)) - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                    dist = elementSize * (CurrentLine - TargetLine) + contentSpacing * (CurrentLine - TargetLine - 1);
                    dist -= offset;
                }
            }

            await ScrollToCellCoroutine(index, Maths.Abs(dist) / time);
        }

        private readonly YIUIInvokeEntity_WaitFrameAsync m_WaitFrameAsync = new();

        private async ETTask ScrollToCellCoroutine(int index, float speed)
        {
            bool needMoving = true;

            while (needMoving)
            {
                await ET.EventSystem.Instance?.YIUIInvokeEntityAsyncSafety<YIUIInvokeEntity_WaitFrameAsync, ETTask>(YIUISingletonHelper.YIUIMgr, m_WaitFrameAsync);

                if (!m_Dragging)
                {
                    float move = 0;
                    if (index < itemTypeStart)
                    {
                        move = -Time.DeltaTime * speed;
                    }
                    else if (index >= itemTypeEnd)
                    {
                        move = Time.DeltaTime * speed;
                    }
                    else
                    {
                        m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
                        var m_ItemBounds = GetBounds4Item(index);
                        var offset = 0.0f;
                        if (direction == LoopScrollRectDirection.Vertical)
                            offset = reverseDirection ? (m_ViewBounds.Min.Y - m_ItemBounds.Min.Y) : (m_ViewBounds.Max.Y - m_ItemBounds.Max.Y);
                        else
                            offset = reverseDirection ? (m_ItemBounds.Max.X - m_ViewBounds.Max.X) : (m_ItemBounds.Min.X - m_ViewBounds.Min.X);

                        // check if we cannot move on
                        if (totalCount >= 0)
                        {
                            if (offset > 0 && itemTypeEnd == totalCount && !reverseDirection)
                            {
                                m_ItemBounds = GetBounds4Item(totalCount - 1);

                                // reach bottom
                                if ((direction == LoopScrollRectDirection.Vertical && m_ItemBounds.Min.Y > m_ViewBounds.Min.Y) ||
                                    (direction == LoopScrollRectDirection.Horizontal && m_ItemBounds.Max.X < m_ViewBounds.Max.X))
                                {
                                    needMoving = false;
                                    break;
                                }
                            }
                            else if (offset < 0 && itemTypeStart == 0 && reverseDirection)
                            {
                                m_ItemBounds = GetBounds4Item(0);
                                if ((direction == LoopScrollRectDirection.Vertical && m_ItemBounds.Max.Y < m_ViewBounds.Max.Y) ||
                                    (direction == LoopScrollRectDirection.Horizontal && m_ItemBounds.Min.X > m_ViewBounds.Min.X))
                                {
                                    needMoving = false;
                                    break;
                                }
                            }
                        }

                        float maxMove = Time.DeltaTime * speed;
                        if (Maths.Abs(offset) < maxMove)
                        {
                            needMoving = false;
                            move = offset;
                        }
                        else
                            move = Maths.Sign(offset) * maxMove;
                    }

                    if (move != 0)
                    {
                        Vector2 offset = GetVector(move);
                        m_Content.AnchoredPosition += offset;
                        m_PrevPosition += offset;
                        m_ContentStartPosition += offset;
                        await UpdateBounds(true);
                    }
                }
            }

            StopMovement();
            UpdatePrevData();
        }

        protected abstract void ProvideData(Transform transform, int index);

        /// <summary>
        /// Refresh item data
        /// </summary>
        public async ETTask RefreshCells()
        {
            if (Application.IsPlaying && Enabled && GameObject != null && GameObject.EnabledInHierarchy)
            {
                itemTypeEnd = itemTypeStart;

                // recycle items if we can
                for (int i = 0; i < m_Content.Transform.ChildCount; i++)
                {
                    if (itemTypeEnd < totalCount)
                    {
                        ProvideData(m_Content.Transform.GetChild(i), itemTypeEnd);
                        itemTypeEnd++;
                    }
                    else
                    {
                        prefabSource.ReturnObject(m_Content.Transform.GetChild(i));
                        i--;
                    }
                }

                await UpdateBounds(true);
                UpdateScrollbars(Float2.Zero);
            }
        }

        /// <summary>
        /// Refill cells from endItem at the end while clear existing ones
        /// </summary>
        public async ETTask RefillCellsFromEnd(int endItem = 0, bool alignStart = false)
        {
            if (!Application.IsPlaying)
                return;

            itemTypeEnd = reverseDirection ? endItem : totalCount - endItem;
            itemTypeStart = itemTypeEnd;

            if (totalCount >= 0 && itemTypeStart % contentConstraintCount != 0)
            {
                itemTypeStart = (itemTypeStart / contentConstraintCount) * contentConstraintCount;
            }

            ReturnToTempPool(!reverseDirection, m_Content.Transform.ChildCount);

            float sizeToFill = GetAbsDimension(viewRect.LocalRect.Size), sizeFilled = 0;
            bool first = true;

            // issue 169: fill last line
            if (itemTypeStart < itemTypeEnd)
            {
                itemTypeEnd = itemTypeStart;
                float size = reverseDirection ? await NewItemAtStart(!first) : await NewItemAtEnd(!first);
                if (size >= 0)
                {
                    first = false;
                    sizeFilled += size;
                }
            }

            while (sizeToFill > sizeFilled)
            {
                float size = reverseDirection ? await NewItemAtEnd(!first) : await NewItemAtStart(!first);
                if (size < 0)
                    break;
                first = false;
                sizeFilled += size;
            }

            // refill from start in case not full yet
            while (sizeToFill > sizeFilled)
            {
                float size = reverseDirection ? await NewItemAtStart(!first) : await NewItemAtEnd(!first);
                if (size < 0)
                    break;
                first = false;
                sizeFilled += size;
            }

            Vector2 pos = m_Content.AnchoredPosition;
            float dist = alignStart ? 0 : Maths.Max(0, sizeFilled - sizeToFill);
            if (reverseDirection)
                dist = -dist;
            if (direction == LoopScrollRectDirection.Vertical)
                pos.Y = dist;
            else
                pos.X = -dist;
            m_Content.AnchoredPosition = pos;
            m_ContentStartPosition = pos;

            ClearTempPool();

            // force build bounds here so scrollbar can access newest bounds
            // Layout rebuilt automatically by XEngine GameCanvas
            // Canvas updated automatically by XEngine
            UpdateBounds();
            UpdateScrollbars(Float2.Zero);
            StopMovement();
            UpdatePrevData();
        }

        /// <summary>
        /// Refill cells with startItem at the beginning while clear existing ones
        /// </summary>
        /// <param name="startItem">The first item to fill</param>
        /// <param name="contentOffset">The first item's offset compared to viewBound</param>
        public async ETTask RefillCells(int startItem = 0, float contentOffset = 0)
        {
            if (!Application.IsPlaying)
                return;

            itemTypeStart = reverseDirection ? totalCount - startItem : startItem;
            if (totalCount >= 0 && itemTypeStart % contentConstraintCount != 0)
            {
                itemTypeStart = (itemTypeStart / contentConstraintCount) * contentConstraintCount;
            }

            itemTypeEnd = itemTypeStart;

            // Don't `// Canvas updated automatically by XEngine` here, or it will new/delete cells to change itemTypeStart/End
            ReturnToTempPool(reverseDirection, m_Content.Transform.ChildCount);

            float sizeToFill = GetAbsDimension(viewRect.LocalRect.Size) + Maths.Abs(contentOffset);
            if (sizeToFill <= 0)
            {
                //Debug.Log($" sizeToFill <= 0 强制刷新一次");
                var lastActive = viewRect.GameObject.Enabled;
                if (!lastActive)
                {
                    viewRect.GameObject.SetActive(true);
                }

                // Canvas updated automatically by XEngine
                sizeToFill = GetAbsDimension(viewRect.LocalRect.Size) + Maths.Abs(contentOffset);
                if (!lastActive)
                {
                    viewRect.GameObject.SetActive(false);
                }

                if (sizeToFill <= 0)
                {
                    Debug.LogError($"LoopScrollRect获取刷新范围 强制刷新一次后依然 <=0 这样肯定刷新不出Item 请检查 是否设置有问题 {this.GameObject.Name}");
                }
            }

            float sizeFilled = 0;

            // m_ViewBounds may be not ready when RefillCells on Start

            float itemSize = 0;

            bool first = true;
            while (sizeToFill > sizeFilled)
            {
                float size = reverseDirection ? await NewItemAtStart(!first) : await NewItemAtEnd(!first);
                if (size < 0)
                    break;
                first = false;
                itemSize = size;
                sizeFilled += size;
            }

            // refill from start in case not full yet
            while (sizeToFill > sizeFilled)
            {
                float size = reverseDirection ? await NewItemAtEnd(!first) : await NewItemAtStart(!first);
                if (size < 0)
                    break;
                first = false;
                sizeFilled += size;
            }

            Vector2 pos = m_Content.AnchoredPosition;
            if (direction == LoopScrollRectDirection.Vertical)
                pos.Y = -contentOffset;
            else
                pos.X = contentOffset;
            m_Content.AnchoredPosition = pos;
            m_ContentStartPosition = pos;

            ClearTempPool();

            // force build bounds here so scrollbar can access newest bounds
            // Layout rebuilt automatically by XEngine GameCanvas
            // Canvas updated automatically by XEngine
            UpdateBounds();
            UpdateScrollbars(Float2.Zero);
            StopMovement();
            UpdatePrevData();
        }

        protected async ETTask<float> NewItemAtStart(bool includeSpacing = true)
        {
            if (totalCount >= 0 && itemTypeStart - contentConstraintCount < 0)
            {
                return -1;
            }

            float size = 0;
            for (int i = 0; i < contentConstraintCount; i++)
            {
                itemTypeStart--;
                var newItem = await GetFromTempPool(itemTypeStart);
                if (newItem != null)
                {
                    newItem.SetSiblingIndex(deletedItemTypeStart);
                    size = Maths.Max(GetSize(newItem, includeSpacing), size);
                }
            }

            threshold = Maths.Max(threshold, size * 1.5f);

            if (size > 0)
            {
                m_HasRebuiltLayout = false;
                if (!reverseDirection)
                {
                    Vector2 offset = GetVector(size);
                    m_Content.AnchoredPosition += offset;
                    m_PrevPosition += offset;
                    m_ContentStartPosition += offset;
                }
            }

            return size;
        }

        protected float DeleteItemAtStart()
        {
            // special case: when moving or dragging, we cannot simply delete start when we've reached the end
            if ((m_Dragging || m_Velocity != Float2.Zero) && totalCount >= 0 && itemTypeEnd >= totalCount - contentConstraintCount)
            {
                return 0;
            }

            int availableChilds = m_Content.Transform.ChildCount - deletedItemTypeStart - deletedItemTypeEnd;
            Debug.Assert(availableChilds >= 0);
            if (availableChilds == 0)
            {
                return 0;
            }

            float size = 0;
            for (int i = 0; i < contentConstraintCount; i++)
            {
                RectTransform oldItem = m_Content.Transform.GetChild(deletedItemTypeStart).GameObject.RectTransform;
                size = Maths.Max(GetSize(oldItem), size);
                ReturnToTempPool(true);
                availableChilds--;
                itemTypeStart++;

                if (availableChilds == 0)
                {
                    break;
                }
            }

            if (size > 0)
            {
                m_HasRebuiltLayout = false;
                if (!reverseDirection)
                {
                    Vector2 offset = GetVector(size);
                    m_Content.AnchoredPosition -= offset;
                    m_PrevPosition -= offset;
                    m_ContentStartPosition -= offset;
                }
            }

            return size;
        }

        protected async ETTask<float> NewItemAtEnd(bool includeSpacing = true)
        {
            if (totalCount >= 0 && itemTypeEnd >= totalCount)
            {
                return -1;
            }

            float size = 0;

            // issue 4: fill lines to end first
            int availableChilds = m_Content.Transform.ChildCount - deletedItemTypeStart - deletedItemTypeEnd;
            int count = contentConstraintCount - (availableChilds % contentConstraintCount);
            for (int i = 0; i < count; i++)
            {
                var newItem = await GetFromTempPool(itemTypeEnd);
                if (newItem != null)
                {
                    newItem.SetSiblingIndex(m_Content.Transform.ChildCount - deletedItemTypeEnd - 1);
                    size = Maths.Max(GetSize(newItem, includeSpacing), size);
                    itemTypeEnd++;
                    if (totalCount >= 0 && itemTypeEnd >= totalCount)
                    {
                        break;
                    }
                }
            }

            threshold = Maths.Max(threshold, size * 1.5f);

            if (size > 0)
            {
                m_HasRebuiltLayout = false;
                if (reverseDirection)
                {
                    Vector2 offset = GetVector(size);
                    m_Content.AnchoredPosition -= offset;
                    m_PrevPosition -= offset;
                    m_ContentStartPosition -= offset;
                }
            }

            return size;
        }

        protected float DeleteItemAtEnd()
        {
            if ((m_Dragging || m_Velocity != Float2.Zero) && totalCount >= 0 && itemTypeStart < contentConstraintCount)
            {
                return 0;
            }

            int availableChilds = m_Content.Transform.ChildCount - deletedItemTypeStart - deletedItemTypeEnd;
            Debug.Assert(availableChilds >= 0);
            if (availableChilds == 0)
            {
                return 0;
            }

            float size = 0;
            for (int i = 0; i < contentConstraintCount; i++)
            {
                RectTransform oldItem = m_Content.Transform.GetChild(m_Content.Transform.ChildCount - deletedItemTypeEnd - 1).GameObject.RectTransform;
                size = Maths.Max(GetSize(oldItem), size);
                ReturnToTempPool(false);
                availableChilds--;
                itemTypeEnd--;
                if (itemTypeEnd % contentConstraintCount == 0 || availableChilds == 0)
                {
                    break; //just delete the whole row
                }
            }

            if (size > 0)
            {
                m_HasRebuiltLayout = false;
                if (reverseDirection)
                {
                    Vector2 offset = GetVector(size);
                    m_Content.AnchoredPosition += offset;
                    m_PrevPosition += offset;
                    m_ContentStartPosition += offset;
                }
            }

            return size;
        }

        protected int deletedItemTypeStart = 0;
        protected int deletedItemTypeEnd = 0;
        protected abstract ETTask<RectTransform> GetFromTempPool(int itemIdx);
        protected abstract void ReturnToTempPool(bool fromStart, int count = 1);
        protected abstract void ClearTempPool();

        #region Deprecated API

        [Obsolete("SrollToCell(int, float) has been renamed to ScrollToCell(int, float).")]
        public void SrollToCell(int index, float speed)
        {
            ScrollToCell(index, speed).Coroutine();
        }

        [Obsolete("SrollToCellWithinTime(int, float) has been renamed to ScrollToCellWithinTime(int, float).")]
        public void SrollToCellWithinTime(int index, float time)
        {
            ScrollToCellWithinTime(index, time).Coroutine();
        }

        #endregion

        //==========LoopScrollRect==========

        public virtual void Rebuild(CanvasUpdate executing)
        {
            if (executing == CanvasUpdate.Prelayout)
            {
                UpdateCachedData();
            }

            if (executing == CanvasUpdate.PostLayout)
            {
                UpdateBounds();
                UpdateScrollbars(Float2.Zero);
                UpdatePrevData();

                m_HasRebuiltLayout = true;
            }
        }

        public virtual void LayoutComplete()
        {
        }

        public virtual void GraphicUpdateComplete()
        {
        }

        void UpdateCachedData()
        {
            Transform transform = this.Transform;
            m_HorizontalScrollbarRect = m_HorizontalScrollbar == null ? null : m_HorizontalScrollbar.GameObject.RectTransform;
            m_VerticalScrollbarRect = m_VerticalScrollbar == null ? null : m_VerticalScrollbar.GameObject.RectTransform;

            // These are true if either the elements are children, or they don't exist at all.
            bool viewIsChild = (viewRect.Transform.Parent == transform);
            bool hScrollbarIsChild = (m_HorizontalScrollbarRect == null || m_HorizontalScrollbarRect.Transform.Parent == transform);
            bool vScrollbarIsChild = (m_VerticalScrollbarRect == null || m_VerticalScrollbarRect.Transform.Parent == transform);
            bool allAreChildren = (viewIsChild && hScrollbarIsChild && vScrollbarIsChild);

            m_HSliderExpand = allAreChildren && m_HorizontalScrollbarRect != null &&
                    horizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
            m_VSliderExpand = allAreChildren && m_VerticalScrollbarRect != null &&
                    verticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
            m_HSliderHeight = (m_HorizontalScrollbarRect == null ? 0 : m_HorizontalScrollbarRect.LocalRect.Size.Y);
            m_VSliderWidth = (m_VerticalScrollbarRect == null ? 0 : m_VerticalScrollbarRect.LocalRect.Size.X);
        }

        public override void OnEnable()
        {
            base.OnEnable();

            if (m_HorizontalScrollbar != null)
                m_HorizontalScrollbar.OnValueChanged += SetHorizontalNormalizedPosition;
            if (m_VerticalScrollbar != null)
                m_VerticalScrollbar.OnValueChanged += SetVerticalNormalizedPosition;

            // Layout rebuilt automatically by XEngine GameCanvas
            SetDirty();
        }

        public override void OnDisable()
        {

            if (m_HorizontalScrollbar != null)
                m_HorizontalScrollbar.OnValueChanged -= SetHorizontalNormalizedPosition;
            if (m_VerticalScrollbar != null)
                m_VerticalScrollbar.OnValueChanged -= SetVerticalNormalizedPosition;

            m_Dragging = false;
            m_Scrolling = false;
            m_HasRebuiltLayout = false;
            m_Tracker.Clear();
            m_Velocity = Float2.Zero;
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            base.OnDisable();
        }

        /// <summary>
        /// See member in base class.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///
        ///     public void Start()
        ///     {
        ///         //Checks if the ScrollRect called "myScrollRect" is active.
        ///         if (myScrollRect.IsActive())
        ///         {
        ///             Debug.Log("The Scroll Rect is active!");
        ///         }
        ///     }
        /// }
        /// </code>
        /// </example>
        public virtual bool IsActive()
        {
            return Enabled && GameObject != null && GameObject.EnabledInHierarchy && m_Content != null;
        }

        private void EnsureLayoutHasRebuilt()
        {
            // Layout updated automatically by XEngine GameCanvas
        }

        /// <summary>
        /// Sets the velocity to zero on both axes so the content stops moving.
        /// </summary>
        public virtual void StopMovement()
        {
            m_Velocity = Float2.Zero;
        }

        public virtual void OnScroll(PointerEventData data)
        {
            if (!IsActive())
                return;

            EnsureLayoutHasRebuilt();
            UpdateBounds();

            Vector2 delta = new Vector2(0f, data.ScrollDelta);

            // Down is positive for scroll events, while in UI system up is positive.
            delta.Y *= -1;
            if (vertical && !horizontal)
            {
                if (Maths.Abs(delta.X) > Maths.Abs(delta.Y))
                    delta.Y = delta.X;
                delta.X = 0;
            }

            if (horizontal && !vertical)
            {
                if (Maths.Abs(delta.Y) > Maths.Abs(delta.X))
                    delta.X = delta.Y;
                delta.Y = 0;
            }

            if ((data.ScrollDelta != 0f))
                m_Scrolling = true;

            Vector2 position = m_Content.AnchoredPosition;
            position += delta * m_ScrollSensitivity;
            if (m_MovementType == MovementType.Clamped)
                position += CalculateOffset(position - m_Content.AnchoredPosition);

            SetContentAnchoredPosition(position);
            UpdateBounds();
        }

        public virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (eventData.Button != MouseButton.Left)
                return;

            m_Velocity = Float2.Zero;
        }

        /// <summary>
        /// Handling for when the content is beging being dragged.
        /// </summary>
        ///<example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when using event data
        ///
        /// public class ExampleClass : MonoBehaviour, IBeginDragHandler // required interface when using the OnBeginDrag method.
        /// {
        ///     //Do this when the user starts dragging the element this script is attached to..
        ///     public void OnBeginDrag(PointerEventData data)
        ///     {
        ///         Debug.Log("They started dragging " + this.Name);
        ///     }
        /// }
        /// </code>
        /// </example>
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.Button != MouseButton.Left)
                return;

            if (!IsActive())
                return;

            UpdateBounds();

            m_PointerStartLocalCursor = Float2.Zero;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.Position, null,
                out m_PointerStartLocalCursor);
            m_ContentStartPosition = m_Content.AnchoredPosition;
            m_Dragging = true;
        }

        /// <summary>
        /// Handling for when the content has finished being dragged.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when using event data
        ///
        /// public class ExampleClass : MonoBehaviour, IEndDragHandler // required interface when using the OnEndDrag method.
        /// {
        ///     //Do this when the user stops dragging this UI Element.
        ///     public void OnEndDrag(PointerEventData data)
        ///     {
        ///         Debug.Log("Stopped dragging " + this.Name + "!");
        ///     }
        /// }
        /// </code>
        /// </example>
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.Button != MouseButton.Left)
                return;

            m_Dragging = false;
        }

        /// <summary>
        /// Handling for when the content is dragged.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI; // Required when using event data
        ///
        /// public class ExampleClass : MonoBehaviour, IDragHandler // required interface when using the OnDrag method.
        /// {
        ///     //Do this while the user is dragging this UI Element.
        ///     public void OnDrag(PointerEventData data)
        ///     {
        ///         Debug.Log("Currently dragging " + this.Name);
        ///     }
        /// }
        /// </code>
        /// </example>
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (!m_Dragging)
                return;

            if (eventData.Button != MouseButton.Left)
                return;

            if (!IsActive())
                return;

            Vector2 localCursor;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.Position, null, out localCursor))
                return;

            UpdateBounds();
            ;

            var pointerDelta = localCursor - m_PointerStartLocalCursor;
            Vector2 position = m_ContentStartPosition + pointerDelta;

            // Offset to get content into place in the view.
            Vector2 offset = CalculateOffset(position - m_Content.AnchoredPosition);
            position += offset;
            if (m_MovementType == MovementType.Elastic)
            {
                if (offset.X != 0)
                    position.X = position.X - RubberDelta(offset.X, m_ViewBounds.Size.X);
                if (offset.Y != 0)
                    position.Y = position.Y - RubberDelta(offset.Y, m_ViewBounds.Size.Y);
            }

            SetContentAnchoredPosition(position);
        }

        /// <summary>
        /// Sets the anchored position of the content.
        /// </summary>
        protected virtual void SetContentAnchoredPosition(Vector2 position)
        {
            if (!m_Horizontal)
                position.X = m_Content.AnchoredPosition.X;
            if (!m_Vertical)
                position.Y = m_Content.AnchoredPosition.Y;

            //==========LoopScrollRect==========
            if (Float2.LengthSquared(position - m_Content.AnchoredPosition) > 0.001f)
            {
                m_Content.AnchoredPosition = position;
                UpdateBounds(true).Coroutine();
            }

            //==========LoopScrollRect==========
        }

        public override void LateUpdate()
        {
            if (m_Content == null)
                return;

            EnsureLayoutHasRebuilt();
            UpdateBounds();
            ;
            float deltaTime = Time.UnscaledDeltaTime;
            Vector2 offset = CalculateOffset(Float2.Zero);
            if (!m_Dragging && (offset != Float2.Zero || m_Velocity != Float2.Zero))
            {
                Vector2 position = m_Content.AnchoredPosition;
                for (int axis = 0; axis < 2; axis++)
                {
                    // Apply spring physics if movement is elastic and content has an offset from the view.
                    if (m_MovementType == MovementType.Elastic && offset[axis] != 0)
                    {
                        float speed = m_Velocity[axis];
                        float smoothTime = m_Elasticity;
                        if (m_Scrolling)
                            smoothTime *= 3.0f;
                        position[axis] = SmoothDampFloat(m_Content.AnchoredPosition[axis], m_Content.AnchoredPosition[axis] + offset[axis],
                            ref speed, smoothTime, float.PositiveInfinity, deltaTime);
                        if (Maths.Abs(speed) < 1)
                            speed = 0;
                        m_Velocity[axis] = speed;
                    }

                    // Else move content according to velocity with deceleration applied.
                    else if (m_Inertia)
                    {
                        m_Velocity[axis] *= Maths.Pow(m_DecelerationRate, deltaTime);
                        if (Maths.Abs(m_Velocity[axis]) < 1)
                            m_Velocity[axis] = 0;
                        position[axis] += m_Velocity[axis] * deltaTime;
                    }

                    // If we have neither elaticity or friction, there shouldn't be any velocity.
                    else
                    {
                        m_Velocity[axis] = 0;
                    }
                }

                if (m_MovementType == MovementType.Clamped)
                {
                    offset = CalculateOffset(position - m_Content.AnchoredPosition);
                    position += offset;
                }

                SetContentAnchoredPosition(position);
            }

            if (m_Dragging && m_Inertia)
            {
                Vector2 newVelocity = (m_Content.AnchoredPosition - m_PrevPosition) / deltaTime;
                float lerpT = Maths.Clamp(deltaTime * 10f, 0f, 1f);
                m_Velocity = new Float2(Maths.Lerp(m_Velocity.X, newVelocity.X, lerpT), Maths.Lerp(m_Velocity.Y, newVelocity.Y, lerpT));
            }

            if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds || m_Content.AnchoredPosition != m_PrevPosition)
            {
                UpdateScrollbars(offset);
                #if UNITY_2017_1_OR_NEWER
                UISystemProfilerApi.AddMarker("ScrollRect.value", this);
                #endif
                m_OnValueChanged.Invoke(normalizedPosition);
                UpdatePrevData();
            }

            UpdateScrollbarVisibility();
            m_Scrolling = false;
        }

        /// <summary>
        /// Helper function to update the previous data fields on a ScrollRect. Call this before you change data in the ScrollRect.
        /// </summary>
        protected void UpdatePrevData()
        {
            if (m_Content == null)
                m_PrevPosition = Float2.Zero;
            else
                m_PrevPosition = m_Content.AnchoredPosition;
            m_PrevViewBounds = m_ViewBounds;
            m_PrevContentBounds = m_ContentBounds;
        }

        //==========LoopScrollRect==========
        public void GetHorizonalOffsetAndSize(out float totalSize, out float offset)
        {
            if (sizeHelper != null)
            {
                totalSize = sizeHelper.GetItemsSize(TotalLines).X + contentSpacing * (TotalLines - 1);
                offset = m_ContentBounds.Min.X - sizeHelper.GetItemsSize(StartLine).X - contentSpacing * StartLine;
            }
            else
            {
                float elementSize = (m_ContentBounds.Size.X - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                totalSize = elementSize * TotalLines + contentSpacing * (TotalLines - 1);
                offset = m_ContentBounds.Min.X - elementSize * StartLine - contentSpacing * StartLine;
            }
        }

        public void GetVerticalOffsetAndSize(out float totalSize, out float offset)
        {
            if (sizeHelper != null)
            {
                totalSize = sizeHelper.GetItemsSize(TotalLines).Y + contentSpacing * (TotalLines - 1);
                offset = m_ContentBounds.Max.Y + sizeHelper.GetItemsSize(StartLine).Y + contentSpacing * StartLine;
            }
            else
            {
                float elementSize = (m_ContentBounds.Size.Y - contentSpacing * (CurrentLines - 1)) / CurrentLines;
                totalSize = elementSize * TotalLines + contentSpacing * (TotalLines - 1);
                offset = m_ContentBounds.Max.Y + elementSize * StartLine + contentSpacing * StartLine;
            }
        }

        //==========LoopScrollRect==========

        private void UpdateScrollbars(Vector2 offset)
        {
            if (m_HorizontalScrollbar != null)
            {
                //==========LoopScrollRect==========
                if (m_ContentBounds.Size.X > 0 && totalCount > 0)
                {
                    float totalSize, _;
                    GetHorizonalOffsetAndSize(out totalSize, out _);
                    m_HorizontalScrollbar.Size = Maths.Clamp((m_ViewBounds.Size.X - Maths.Abs(offset.X)) / totalSize, 0f, 1f);
                }

                //==========LoopScrollRect==========
                else
                    m_HorizontalScrollbar.Size = 1;

                m_HorizontalScrollbar.Value = horizontalNormalizedPosition;
            }

            if (m_VerticalScrollbar != null)
            {
                //==========LoopScrollRect==========
                if (m_ContentBounds.Size.Y > 0 && totalCount > 0)
                {
                    float totalSize, _;
                    GetVerticalOffsetAndSize(out totalSize, out _);
                    m_VerticalScrollbar.Size = Maths.Clamp((m_ViewBounds.Size.Y - Maths.Abs(offset.Y)) / totalSize, 0f, 1f);
                }

                //==========LoopScrollRect==========
                else
                    m_VerticalScrollbar.Size = 1;

                m_VerticalScrollbar.Value = verticalNormalizedPosition;
            }
        }

        /// <summary>
        /// The scroll position as a Vector2 between (0,0) and (1,1) with (0,0) being the lower left corner.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Vector2 myPosition = new Vector2(0.5f, 0.5f);
        ///
        ///     public void Start()
        ///     {
        ///         //Change the current scroll position.
        ///         myScrollRect.normalizedPosition = myPosition;
        ///     }
        /// }
        /// </code>
        /// </example>
        public Vector2 normalizedPosition
        {
            get
            {
                return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition);
            }
            set
            {
                SetNormalizedPosition(value.X, 0);
                SetNormalizedPosition(value.Y, 1);
            }
        }

        /// <summary>
        /// The horizontal scroll position as a value between 0 and 1, with 0 being at the left.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Scrollbar newScrollBar;
        ///
        ///     public void Start()
        ///     {
        ///         //Change the current horizontal scroll position.
        ///         myScrollRect.horizontalNormalizedPosition = 0.5f;
        ///     }
        /// }
        /// </code>
        /// </example>
        public float horizontalNormalizedPosition
        {
            get
            {
                UpdateBounds();

                //==========LoopScrollRect==========
                if (totalCount > 0 && itemTypeEnd > itemTypeStart)
                {
                    float totalSize, offset;
                    GetHorizonalOffsetAndSize(out totalSize, out offset);

                    if (totalSize <= m_ViewBounds.Size.X)
                        return (m_ViewBounds.Min.X > offset) ? 1 : 0;
                    return (m_ViewBounds.Min.X - offset) / (totalSize - m_ViewBounds.Size.X);
                }
                else
                    return 0.5f;

                //==========LoopScrollRect==========
            }
            set
            {
                SetNormalizedPosition(value, 0);
            }
        }

        /// <summary>
        /// The vertical scroll position as a value between 0 and 1, with 0 being at the bottom.
        /// </summary>
        /// <example>
        /// <code>
        /// using XEngine.Runtime;
        /// using System.Collections;
        /// using XEngine.Runtime.UI;  // Required when Using UI elements.
        ///
        /// public class ExampleClass : MonoBehaviour
        /// {
        ///     public ScrollRect myScrollRect;
        ///     public Scrollbar newScrollBar;
        ///
        ///     public void Start()
        ///     {
        ///         //Change the current vertical scroll position.
        ///         myScrollRect.verticalNormalizedPosition = 0.5f;
        ///     }
        /// }
        /// </code>
        /// </example>

        public float verticalNormalizedPosition
        {
            get
            {
                UpdateBounds();

                //==========LoopScrollRect==========
                if (totalCount > 0 && itemTypeEnd > itemTypeStart)
                {
                    float totalSize, offset;
                    GetVerticalOffsetAndSize(out totalSize, out offset);

                    if (totalSize <= m_ViewBounds.Size.Y)
                        return (offset > m_ViewBounds.Max.Y) ? 1 : 0;
                    return (offset - m_ViewBounds.Max.Y) / (totalSize - m_ViewBounds.Size.Y);
                }
                else
                    return 0.5f;

                //==========LoopScrollRect==========
            }
            set
            {
                SetNormalizedPosition(value, 1);
            }
        }

        private void SetHorizontalNormalizedPosition(float value) { SetNormalizedPosition(value, 0); }
        private void SetVerticalNormalizedPosition(float value) { SetNormalizedPosition(value, 1); }

        /// <summary>
        /// >Set the horizontal or vertical scroll position as a value between 0 and 1, with 0 being at the left or at the bottom.
        /// </summary>
        /// <param name="value">The position to set, between 0 and 1.</param>
        /// <param name="axis">The axis to set: 0 for horizontal, 1 for vertical.</param>
        protected virtual void SetNormalizedPosition(float value, int axis)
        {
            //==========LoopScrollRect==========
            if (totalCount <= 0 || itemTypeEnd <= itemTypeStart)
                return;

            //==========LoopScrollRect==========

            EnsureLayoutHasRebuilt();
            UpdateBounds();

            //==========LoopScrollRect==========
            float totalSize, offset;
            float newAnchoredPosition = m_Content.AnchoredPosition[axis];
            if (axis == 0)
            {
                GetHorizonalOffsetAndSize(out totalSize, out offset);

                if (totalSize >= m_ViewBounds.Size.X)
                {
                    newAnchoredPosition += m_ViewBounds.Min.X - value * (totalSize - m_ViewBounds.Size.X) - offset;
                }
            }
            else
            {
                GetVerticalOffsetAndSize(out totalSize, out offset);

                if (totalSize >= m_ViewBounds.Size.Y)
                {
                    newAnchoredPosition -= offset - value * (totalSize - m_ViewBounds.Size.Y) - m_ViewBounds.Max.Y;
                }
            }

            //==========LoopScrollRect==========

            Vector2 anchoredPosition = m_Content.AnchoredPosition;
            if (Maths.Abs(anchoredPosition[axis] - newAnchoredPosition) > 0.01f)
            {
                anchoredPosition[axis] = newAnchoredPosition;
                m_Content.AnchoredPosition = anchoredPosition;
                m_Velocity[axis] = 0;
                UpdateBounds(true).Coroutine(); //==========LoopScrollRect==========
            }
        }

        private static float SmoothDampFloat(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
        {
            smoothTime = Maths.Max(0.0001f, smoothTime);
            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
            float change = current - target;
            float originalTo = target;
            float maxChange = maxSpeed * smoothTime;
            change = Maths.Clamp(change, -maxChange, maxChange);
            target = current - change;
            float temp = (currentVelocity + omega * change) * deltaTime;
            currentVelocity = (currentVelocity - omega * temp) * exp;
            float output = target + (change + temp) * exp;
            if ((originalTo - current > 0f) == (output > originalTo))
            {
                output = originalTo;
                currentVelocity = (output - originalTo) / Maths.Max(deltaTime, 0.0001f);
            }
            return output;
        }

        private static float RubberDelta(float overStretching, float viewSize)
        {
            return (1 - (1 / ((Maths.Abs(overStretching) * 0.55f / viewSize) + 1))) * viewSize * Maths.Sign(overStretching);
        }

        protected virtual void OnRectTransformDimensionsChange()
        {
            SetDirty();
        }

        private bool hScrollingNeeded
        {
            get
            {
                if (Application.IsPlaying)
                    return m_ContentBounds.Size.X > m_ViewBounds.Size.X + 0.01f;
                return true;
            }
        }

        private bool vScrollingNeeded
        {
            get
            {
                if (Application.IsPlaying)
                    return m_ContentBounds.Size.Y > m_ViewBounds.Size.Y + 0.01f;
                return true;
            }
        }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual void CalculateLayoutInputHorizontal() { }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual void CalculateLayoutInputVertical() { }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float minWidth { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float preferredWidth { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float flexibleWidth { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float minHeight { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float preferredHeight { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual float flexibleHeight { get { return -1; } }

        /// <summary>
        /// Called by the layout system.
        /// </summary>
        public virtual int layoutPriority { get { return -1; } }

        public virtual void SetLayoutHorizontal()
        {
            m_Tracker.Clear();

            if (m_HSliderExpand || m_VSliderExpand)
            {
                m_Tracker.Add(this, viewRect,
                    DrivenTransformProperties.Anchors |
                    DrivenTransformProperties.SizeDelta |
                    DrivenTransformProperties.AnchoredPosition);

                // Make view full size to see if content fits.
                viewRect.AnchorMin = Float2.Zero;
                viewRect.AnchorMax = Float2.One;
                viewRect.SizeDelta = Float2.Zero;
                viewRect.AnchoredPosition = Float2.Zero;

                // Recalculate content layout with this size to see if it fits when there are no scrollbars.
                // Layout rebuilt automatically by XEngine GameCanvas
                m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
                m_ContentBounds = GetBounds();
            }

            // If it doesn't fit vertically, enable vertical scrollbar and shrink view horizontally to make room for it.
            if (m_VSliderExpand && vScrollingNeeded)
            {
                viewRect.SizeDelta = new Vector2(-(m_VSliderWidth + m_VerticalScrollbarSpacing), viewRect.SizeDelta.Y);

                // Recalculate content layout with this size to see if it fits vertically
                // when there is a vertical scrollbar (which may reflowed the content to make it taller).
                // Layout rebuilt automatically by XEngine GameCanvas
                m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
                m_ContentBounds = GetBounds();
            }

            // If it doesn't fit horizontally, enable horizontal scrollbar and shrink view vertically to make room for it.
            if (m_HSliderExpand && hScrollingNeeded)
            {
                viewRect.SizeDelta = new Vector2(viewRect.SizeDelta.X, -(m_HSliderHeight + m_HorizontalScrollbarSpacing));
                m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
                m_ContentBounds = GetBounds();
            }

            // If the vertical slider didn't kick in the first time, and the horizontal one did,
            // we need to check again if the vertical slider now needs to kick in.
            // If it doesn't fit vertically, enable vertical scrollbar and shrink view horizontally to make room for it.
            if (m_VSliderExpand && vScrollingNeeded && viewRect.SizeDelta.X == 0 && viewRect.SizeDelta.Y < 0)
            {
                viewRect.SizeDelta = new Vector2(-(m_VSliderWidth + m_VerticalScrollbarSpacing), viewRect.SizeDelta.Y);
            }
        }

        public virtual void SetLayoutVertical()
        {
            UpdateScrollbarLayout();
            m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
            m_ContentBounds = GetBounds();
        }

        void UpdateScrollbarVisibility()
        {
            UpdateOneScrollbarVisibility(vScrollingNeeded, m_Vertical, m_VerticalScrollbarVisibility, m_VerticalScrollbar);
            UpdateOneScrollbarVisibility(hScrollingNeeded, m_Horizontal, m_HorizontalScrollbarVisibility, m_HorizontalScrollbar);
        }

        private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded,
                                                         bool xAxisEnabled,
                                                         ScrollbarVisibility scrollbarVisibility,
                                                         Scrollbar scrollbar)
        {
            if (scrollbar != null)
            {
                if (scrollbarVisibility == ScrollbarVisibility.Permanent)
                {
                    if (scrollbar.GameObject.Enabled != xAxisEnabled)
                        scrollbar.GameObject.SetActive(xAxisEnabled);
                }
                else
                {
                    if (scrollbar.GameObject.Enabled != xScrollingNeeded)
                        scrollbar.GameObject.SetActive(xScrollingNeeded);
                }
            }
        }

        void UpdateScrollbarLayout()
        {
            if (m_VSliderExpand && m_HorizontalScrollbar != null)
            {
                m_Tracker.Add(this, m_HorizontalScrollbarRect,
                    DrivenTransformProperties.AnchorMinX |
                    DrivenTransformProperties.AnchorMaxX |
                    DrivenTransformProperties.SizeDeltaX |
                    DrivenTransformProperties.AnchoredPositionX);
                m_HorizontalScrollbarRect.AnchorMin = new Vector2(0, m_HorizontalScrollbarRect.AnchorMin.Y);
                m_HorizontalScrollbarRect.AnchorMax = new Vector2(1, m_HorizontalScrollbarRect.AnchorMax.Y);
                m_HorizontalScrollbarRect.AnchoredPosition = new Vector2(0, m_HorizontalScrollbarRect.AnchoredPosition.Y);
                if (vScrollingNeeded)
                    m_HorizontalScrollbarRect.SizeDelta
                            = new Vector2(-(m_VSliderWidth + m_VerticalScrollbarSpacing), m_HorizontalScrollbarRect.SizeDelta.Y);
                else
                    m_HorizontalScrollbarRect.SizeDelta = new Vector2(0, m_HorizontalScrollbarRect.SizeDelta.Y);
            }

            if (m_HSliderExpand && m_VerticalScrollbar != null)
            {
                m_Tracker.Add(this, m_VerticalScrollbarRect,
                    DrivenTransformProperties.AnchorMinY |
                    DrivenTransformProperties.AnchorMaxY |
                    DrivenTransformProperties.SizeDeltaY |
                    DrivenTransformProperties.AnchoredPositionY);
                m_VerticalScrollbarRect.AnchorMin = new Vector2(m_VerticalScrollbarRect.AnchorMin.X, 0);
                m_VerticalScrollbarRect.AnchorMax = new Vector2(m_VerticalScrollbarRect.AnchorMax.X, 1);
                m_VerticalScrollbarRect.AnchoredPosition = new Vector2(m_VerticalScrollbarRect.AnchoredPosition.X, 0);
                if (hScrollingNeeded)
                    m_VerticalScrollbarRect.SizeDelta
                            = new Vector2(m_VerticalScrollbarRect.SizeDelta.X, -(m_HSliderHeight + m_HorizontalScrollbarSpacing));
                else
                    m_VerticalScrollbarRect.SizeDelta = new Vector2(m_VerticalScrollbarRect.SizeDelta.X, 0);
            }
        }

        /// <summary>
        /// Calculate the bounds the ScrollRect should be using.
        /// </summary>
        private async ETTask UpdateBounds(bool updateItems) //==========LoopScrollRect==========
        {
            if (m_Content == null) return;

            using var _ = await ET.EventSystem.Instance.YIUIInvokeEntityAsyncSafety<YIUIInvokeEntity_CoroutineLock, ETTask<Entity>>(YIUISingletonHelper.YIUIMgr, new YIUIInvokeEntity_CoroutineLock { Lock = this.GetHashCode() });

            m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
            m_ContentBounds = GetBounds();

            // ============LoopScrollRect============
            // Don't do this in Rebuild. Make use of ContentBounds before Adjust here.
            if (Application.IsPlaying && updateItems)
            {
                var (result, viewBounds, contentBounds) = await UpdateItems(m_ViewBounds, m_ContentBounds);
                m_ViewBounds = viewBounds;
                m_ContentBounds = contentBounds;
                if (result)
                {
                    EnsureLayoutHasRebuilt();
                    m_ContentBounds = GetBounds();
                }
            }

            // ============LoopScrollRect============

            Vector3 contentSize = m_ContentBounds.Size; Vector3 contentPos = m_ContentBounds.Center;
            var contentPivot = m_Content.Pivot;
            AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
            m_ContentBounds = AABB.FromCenterAndSize(contentPos, contentSize);

            if (movementType == MovementType.Clamped)
            {
                // Adjust content so that content bounds bottom (right side) is never higher (to the left) than the view bounds bottom (right side).
                // top (left side) is never lower (to the right) than the view bounds top (left side).
                // All this can happen if content has shrunk.
                // This works because content size is at least as big as view size (because of the call to InternalUpdateBounds above).
                Vector2 delta = Float2.Zero;
                if (m_ViewBounds.Max.X > m_ContentBounds.Max.X)
                {
                    delta.X = Math.Min(m_ViewBounds.Min.X - m_ContentBounds.Min.X, m_ViewBounds.Max.X - m_ContentBounds.Max.X);
                }
                else if (m_ViewBounds.Min.X < m_ContentBounds.Min.X)
                {
                    delta.X = Math.Max(m_ViewBounds.Min.X - m_ContentBounds.Min.X, m_ViewBounds.Max.X - m_ContentBounds.Max.X);
                }

                if (m_ViewBounds.Min.Y < m_ContentBounds.Min.Y)
                {
                    delta.Y = Math.Max(m_ViewBounds.Min.Y - m_ContentBounds.Min.Y, m_ViewBounds.Max.Y - m_ContentBounds.Max.Y);
                }
                else if (m_ViewBounds.Max.Y > m_ContentBounds.Max.Y)
                {
                    delta.Y = Math.Min(m_ViewBounds.Min.Y - m_ContentBounds.Min.Y, m_ViewBounds.Max.Y - m_ContentBounds.Max.Y);
                }

                if (Float2.LengthSquared(delta) > float.Epsilon)
                {
                    var cp2 = m_Content.AnchoredPosition + delta; contentPos = new Vector3(cp2, 0f);
                    if (!m_Horizontal)
                        contentPos.X = m_Content.AnchoredPosition.X;
                    if (!m_Vertical)
                        contentPos.Y = m_Content.AnchoredPosition.Y;
                    AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
                }
            }
        }

        private void UpdateBounds() //==========LoopScrollRect==========
        {
            m_ViewBounds = AABB.FromCenterAndSize(new Float3(viewRect.LocalRect.Center, 0f), new Float3(viewRect.LocalRect.Size, 0f));
            m_ContentBounds = GetBounds();

            if (m_Content == null)
                return;

            // ============LoopScrollRect============
            // Don't do this in Rebuild. Make use of ContentBounds before Adjust here.

            // ============LoopScrollRect============

            Vector3 contentSize = m_ContentBounds.Size; Vector3 contentPos = m_ContentBounds.Center;
            var contentPivot = m_Content.Pivot;
            AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
            m_ContentBounds = AABB.FromCenterAndSize(contentPos, contentSize);

            if (movementType == MovementType.Clamped)
            {
                // Adjust content so that content bounds bottom (right side) is never higher (to the left) than the view bounds bottom (right side).
                // top (left side) is never lower (to the right) than the view bounds top (left side).
                // All this can happen if content has shrunk.
                // This works because content size is at least as big as view size (because of the call to InternalUpdateBounds above).
                Vector2 delta = Float2.Zero;
                if (m_ViewBounds.Max.X > m_ContentBounds.Max.X)
                {
                    delta.X = Math.Min(m_ViewBounds.Min.X - m_ContentBounds.Min.X, m_ViewBounds.Max.X - m_ContentBounds.Max.X);
                }
                else if (m_ViewBounds.Min.X < m_ContentBounds.Min.X)
                {
                    delta.X = Math.Max(m_ViewBounds.Min.X - m_ContentBounds.Min.X, m_ViewBounds.Max.X - m_ContentBounds.Max.X);
                }

                if (m_ViewBounds.Min.Y < m_ContentBounds.Min.Y)
                {
                    delta.Y = Math.Max(m_ViewBounds.Min.Y - m_ContentBounds.Min.Y, m_ViewBounds.Max.Y - m_ContentBounds.Max.Y);
                }
                else if (m_ViewBounds.Max.Y > m_ContentBounds.Max.Y)
                {
                    delta.Y = Math.Min(m_ViewBounds.Min.Y - m_ContentBounds.Min.Y, m_ViewBounds.Max.Y - m_ContentBounds.Max.Y);
                }

                if (Float2.LengthSquared(delta) > float.Epsilon)
                {
                    var cp2 = m_Content.AnchoredPosition + delta; contentPos = new Vector3(cp2, 0f);
                    if (!m_Horizontal)
                        contentPos.X = m_Content.AnchoredPosition.X;
                    if (!m_Vertical)
                        contentPos.Y = m_Content.AnchoredPosition.Y;
                    AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
                }
            }
        }

        internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
        {
            // Make sure content bounds are at least as large as view by adding padding if not.
            // One might think at first that if the content is smaller than the view, scrolling should be allowed.
            // However, that's not how scroll views normally work.
            // Scrolling is *only* possible when content is *larger* than view.
            // We use the pivot of the content rect to decide in which directions the content bounds should be expanded.
            // E.g. if pivot is at top, bounds are expanded downwards.
            // This also works nicely when ContentSizeFitter is used on the content.
            Vector3 excess = viewBounds.Size - contentSize;
            if (excess.X > 0)
            {
                contentPos.X -= excess.X * (contentPivot.X - 0.5f);
                contentSize.X = viewBounds.Size.X;
            }

            if (excess.Y > 0)
            {
                contentPos.Y -= excess.Y * (contentPivot.Y - 0.5f);
                contentSize.Y = viewBounds.Size.Y;
            }
        }

        private readonly Vector3[] m_Corners = new Vector3[4];

        private Bounds GetBounds()
        {
            if (m_Content == null)
                return new Bounds();
            m_Content.GetWorldCorners(m_Corners);
            Matrix4x4 viewWorldToLocalMatrix = viewRect.Transform.WorldToLocalMatrix;
            return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
        }

        internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
        {
            var vMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var vMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            for (int j = 0; j < 4; j++)
            {
                Vector3 v = viewWorldToLocalMatrix.MultiplyPoint3x4(corners[j]);
                vMin = Maths.Min(v, vMin);
                vMax = Maths.Max(v, vMax);
            }

            var bounds = AABB.FromCenterAndSize(vMin, Float3.Zero);
            bounds.Encapsulate(vMax);
            return bounds;
        }

        //==========LoopScrollRect==========
        private Bounds GetBounds4Item(int index)
        {
            if (m_Content == null)
                return new Bounds();

            int offset = index - itemTypeStart;
            if (offset < 0 || offset >= m_Content.Transform.ChildCount)
                return new Bounds();

            var rt = m_Content.Transform.GetChild(offset).GameObject.RectTransform;
            if (rt == null)
                return new Bounds();
            rt.GetWorldCorners(m_Corners);

            Matrix4x4 viewWorldToLocalMatrix = viewRect.Transform.WorldToLocalMatrix;
            return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
        }

        //==========LoopScrollRect==========

        private Vector2 CalculateOffset(Vector2 delta)
        {
            //==========LoopScrollRect==========
            if (totalCount < 0 || movementType == MovementType.Unrestricted)
                return delta;

            Bounds contentBound = m_ContentBounds;
            if (m_Horizontal)
            {
                float totalSize, offset;
                GetHorizonalOffsetAndSize(out totalSize, out offset);

                Vector3 center = contentBound.Center;
                center.X = offset;
                contentBound.Encapsulate(center);
                center.X = offset + totalSize;
                contentBound.Encapsulate(center);
            }

            if (m_Vertical)
            {
                float totalSize, offset;
                GetVerticalOffsetAndSize(out totalSize, out offset);

                Vector3 center = contentBound.Center;
                center.Y = offset;
                contentBound.Encapsulate(center);
                center.Y = offset - totalSize;
                contentBound.Encapsulate(center);
            }

            //==========LoopScrollRect==========
            return InternalCalculateOffset(ref m_ViewBounds, ref contentBound, m_Horizontal, m_Vertical, m_MovementType, ref delta);
        }

        internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds,
                                                        ref Bounds contentBounds,
                                                        bool horizontal,
                                                        bool vertical,
                                                        MovementType movementType,
                                                        ref Vector2 delta)
        {
            Vector2 offset = Float2.Zero;
            if (movementType == MovementType.Unrestricted)
                return offset;

            Vector2 min = new(contentBounds.Min.X, contentBounds.Min.Y);
            Vector2 max = new(contentBounds.Max.X, contentBounds.Max.Y);

            // min/max offset extracted to check if approximately 0 and avoid recalculating layout every frame (case 1010178)

            if (horizontal)
            {
                min.X += delta.X;
                max.X += delta.X;

                float maxOffset = viewBounds.Max.X - max.X;
                float minOffset = viewBounds.Min.X - min.X;

                if (minOffset < -0.001f)
                    offset.X = minOffset;
                else if (maxOffset > 0.001f)
                    offset.X = maxOffset;
            }

            if (vertical)
            {
                min.Y += delta.Y;
                max.Y += delta.Y;

                float maxOffset = viewBounds.Max.Y - max.Y;
                float minOffset = viewBounds.Min.Y - min.Y;

                if (maxOffset > 0.001f)
                    offset.Y = maxOffset;
                else if (minOffset < -0.001f)
                    offset.Y = minOffset;
            }

            return offset;
        }

        /// <summary>
        /// Override to alter or add to the code that keeps the appearance of the scroll rect synced with its data.
        /// </summary>
        protected void SetDirty()
        {
            if (!IsActive())
                return;

            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }

        /// <summary>
        /// Override to alter or add to the code that caches data to avoid repeated heavy operations.
        /// </summary>
        protected void SetDirtyCaching()
        {
            if (!IsActive())
                return;

            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }

        #if XENGINE_EDITOR
        protected override void OnValidate()
        {
            SetDirtyCaching();
        }

        #endif
    }
}