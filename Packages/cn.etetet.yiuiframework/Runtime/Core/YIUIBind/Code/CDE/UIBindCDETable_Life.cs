using System;
using XEngine.Runtime;

namespace YIUIFramework
{
    //生命周期
    public sealed partial class UIBindCDETable
    {
        internal Action UIBaseOnEnable;

        public override void OnEnable()
        {
            try
            {
                UIBaseOnEnable?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }
        }

        internal Action UIBaseStart;

        public override void Start()
        {
            try
            {
                UIBaseStart?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }
        }

        internal Action UIBaseOnDisable;

        public override void OnDisable()
        {
            try
            {
                UIBaseOnDisable?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }
        }

        internal Action UIBaseOnDestroy;

        public override void OnDispose()
        {
            try
            {
                UIBaseOnDestroy?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
            base.OnDispose();
        }
    }
}
