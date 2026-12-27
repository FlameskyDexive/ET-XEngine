using XEngine.Runtime;

namespace ET
{
    public enum CodeMode
    {
        Client = 1,
        Server = 2,
        ClientServer = 3,
    }

    public enum BuildType
    {
        Debug,
        Release,
    }

    [CreateAssetMenu("ET/CreateGlobalConfig", Order = 0)]
    public class GlobalConfig : ScriptableObject
    {
        public CodeMode CodeMode = CodeMode.ClientServer;

        public string SceneName = "StateSync";

        public string Address = "127.0.0.1:30002";

        public bool EditorScripts = true;
    }
}
