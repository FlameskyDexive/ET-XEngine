using System.Collections.Generic;
using XEngine.Runtime.UI;
using YIUIFramework;

namespace ET.Client
{
    public partial class GMParamItemComponent : Entity
    {
        public GMParamInfo ParamInfo;
        public List<string> OptionList;
        public Dictionary<string, string> OptionDic;
    }
}