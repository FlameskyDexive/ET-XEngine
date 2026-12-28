using System;
using System.Collections.Generic;
using XEngine.Echo;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EnableClass]
    public class BindPointComparer : IEqualityComparer<BindPoint>
    {
        public bool Equals(BindPoint x, BindPoint y) => x == y;
        public int GetHashCode(BindPoint obj) => ((int)obj).GetHashCode();
    }

    [EnableClass]
    [Serializable]
    public class BindPointComponent : MonoBehaviour
    {
        [ShowInInspector]
        [SerializeField]
        public Dictionary<BindPoint, Transform> BindPoints = new(new BindPointComparer());

        public Dictionary<BindPoint, Transform> GetBindPoints() => BindPoints;
    }
}
