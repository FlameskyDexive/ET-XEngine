using XEngine.Runtime;

namespace YIUIFramework
{
    public static class TransformExtensions
    {
        public static void SetPosition(this Transform transform, float x, float y, float z)
        {
            transform.Position = new Vector3(x, y, z);
        }

        public static void SetLocalPosition(this Transform transform, float x, float y, float z)
        {
            transform.LocalPosition = new Vector3(x, y, z);
        }

        public static void SetLocalScale(this Transform transform, float x, float y, float z)
        {
            transform.LocalScale = new Vector3(x, y, z);
        }

        public static Transform FindHard(this Transform trans, string path)
        {
            if (path == string.Empty)
            {
                return trans;
            }

            var target = trans;

            var names = path.Split('/');
            foreach (var name in names)
            {
                bool find = false;
                foreach (Transform child in target.GetChildren())
                {
                    if (child.GameObject.Name == name)
                    {
                        target = child;
                        find   = true;
                        break;
                    }
                }

                if (!find)
                {
                    target = null;
                    break;
                }
            }

            return target;
        }

        public static Transform FindByName(this Transform trans, string name1, string name2)
        {
            if (trans.GameObject.Name.Equals(name1) || trans.GameObject.Name.Equals(name2))
            {
                return trans;
            }

            for (int i = 0; i < trans.ChildCount; ++i)
            {
                var child  = trans.GetChild(i);
                var result = FindByName(child, name1, name2);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        public static Transform FindByName(this Transform trans,
                                           string         name1,
                                           string         name2,
                                           string         name3)
        {
            if (trans.GameObject.Name.Equals(name1) ||
                trans.GameObject.Name.Equals(name2) ||
                trans.GameObject.Name.Equals(name3))
            {
                return trans;
            }

            for (int i = 0; i < trans.ChildCount; ++i)
            {
                var child  = trans.GetChild(i);
                var result = FindByName(child, name1, name2, name3);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        public static Transform FindByName(this Transform trans, string name)
        {
            if (trans.GameObject.Name == name)
            {
                return trans;
            }

            for (int i = 0; i < trans.ChildCount; ++i)
            {
                var child  = trans.GetChild(i);
                var result = FindByName(child, name);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        public static Transform FindChildByName(this Transform trans, string childName)
        {
            var childT = trans.Find(childName);
            if (childT != null) return childT;

            for (int i = 0; i < trans.ChildCount; i++)
            {
                childT = FindChildByName(trans.GetChild(i), childName);
                if (childT != null) return childT;
            }

            return null;
        }
    }
}
