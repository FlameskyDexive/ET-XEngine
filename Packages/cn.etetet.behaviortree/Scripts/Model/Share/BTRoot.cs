using System.Collections.Generic;
using XEngine.Runtime;

namespace ET
{
    public abstract class BTRoot: BTNode
    {
        [DisplayAsString]
        public long TreeId = RandomGenerator.RandInt64();
    }
}