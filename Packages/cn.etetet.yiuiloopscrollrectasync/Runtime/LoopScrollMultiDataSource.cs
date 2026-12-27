using XEngine.Runtime;
using System.Collections;

namespace XEngine.Runtime.UI
{
    public interface LoopScrollMultiDataSource
    {
        void ProvideData(Transform transform, int index);
    }
}