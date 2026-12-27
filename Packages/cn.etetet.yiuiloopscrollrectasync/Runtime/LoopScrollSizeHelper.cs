using XEngine.Runtime;
using System.Collections;

namespace XEngine.Runtime.UI
{
    // optional class for better scroll support
    public interface LoopScrollSizeHelper
    {
        Vector2 GetItemsSize(int itemsCount);
    }
}
