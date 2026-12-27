using System.Collections.Generic;
using XEngine.Runtime;


namespace YIUIFramework
{
    public class ObjectPool<T> where T : new()
    {
        #if XENGINE_EDITOR
        public static    bool       isRunning = false;
        private readonly HashSet<T> Trace     = new HashSet<T>();
        #endif

        private readonly Stack<T>       m_Stack = new Stack<T>();
        private readonly System.Action<T> m_ActionOnGet;
        private readonly System.Action<T> m_ActionOnRelease;

        public int countAll { get; private set; }

        public int countActive
        {
            get { return countAll - countInactive; }
        }

        public int countInactive
        {
            get { return m_Stack.Count; }
        }

        public ObjectPool(System.Action<T> actionOnGet, System.Action<T> actionOnRelease)
        {
            m_ActionOnGet     = actionOnGet;
            m_ActionOnRelease = actionOnRelease;
        }

        public T Get()
        {
            T element;
            if (m_Stack.Count == 0)
            {
                element = new T();
                countAll++;
                #if XENGINE_EDITOR
                Trace.Add(element);
                #endif
            }
            else
            {
                element = m_Stack.Pop();
            }

            if (m_ActionOnGet != null)
                m_ActionOnGet(element);
            return element;
        }

        public void Release(T element)
        {
            #if XENGINE_EDITOR
            if (m_Stack.Count > 0 && ReferenceEquals(m_Stack.Peek(), element))
                Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
            if (element == null)
            {
                Debug.LogError("Internal error. Release element is null.");
                return;
            }

            if (ObjectPool<bool>.isRunning == false)
            {
                if (m_ActionOnRelease != null)
                    m_ActionOnRelease(element);
                return;
            }

            if (Trace.Contains(element) == false)
            {
                Debug.LogError("Internal error. Release element is not from pool ");
            }
            #endif

            if (m_ActionOnRelease != null)
                m_ActionOnRelease(element);
            m_Stack.Push(element);
        }
    }
}
