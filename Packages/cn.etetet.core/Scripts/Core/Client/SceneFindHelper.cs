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

            string trimmed = path.Trim();
            bool rootOnly = trimmed.StartsWith("/", StringComparison.Ordinal);
            string normalized = trimmed.TrimStart('/');
            if (normalized.Length == 0)
            {
                return null;
            }

            string[] segments = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);

            // First try root objects (matches Unity /Root/Child and prefers roots for unqualified names).
            foreach (GameObject root in scene.RootObjects)
            {
                if (root != null && string.Equals(root.Name, segments[0], StringComparison.Ordinal))
                {
                    GameObject matched = WalkPath(root, segments);
                    if (matched != null)
                    {
                        return matched;
                    }
                }
            }

            if (rootOnly)
            {
                return null;
            }

            // Unity GameObject.Find("Name") without leading '/' searches the entire hierarchy.
            foreach (GameObject candidate in scene.AllObjects)
            {
                if (candidate != null && string.Equals(candidate.Name, segments[0], StringComparison.Ordinal))
                {
                    GameObject matched = WalkPath(candidate, segments);
                    if (matched != null)
                    {
                        return matched;
                    }
                }
            }

            return null;
        }

        private static GameObject WalkPath(GameObject start, string[] segments)
        {
            GameObject current = start;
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
