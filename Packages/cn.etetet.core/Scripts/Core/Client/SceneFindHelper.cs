using System;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET
{
    public static class SceneFindHelper
    {
        public static GameObject Find(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            XEngine.Runtime.Resources.Scene scene = XEngine.Runtime.Resources.Scene.Current;
            if (scene == null)
            {
                return null;
            }

            string normalized = path.Trim().TrimStart('/');
            if (normalized.Length == 0)
            {
                return null;
            }

            string[] segments = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
            GameObject current = null;

            foreach (GameObject root in scene.RootObjects)
            {
                if (root != null && string.Equals(root.Name, segments[0], StringComparison.Ordinal))
                {
                    current = root;
                    break;
                }
            }

            if (current == null)
            {
                return null;
            }

            for (int i = 1; i < segments.Length; ++i)
            {
                GameObject next = null;
                foreach (GameObject child in current.Children)
                {
                    if (child != null && string.Equals(child.Name, segments[i], StringComparison.Ordinal))
                    {
                        next = child;
                        break;
                    }
                }

                if (next == null)
                {
                    return null;
                }

                current = next;
            }

            return current;
        }
    }
}
