using System;

namespace ET
{
    [Invoke]
    public class LogInvoker_XEngine : AInvokeHandler<LogInvoker, ILog>
    {
        public override ILog Handle(LogInvoker args)
        {
            return new XEngineLogger(args.SceneName);
        }
    }

    public class XEngineLogger : ILog
    {
        private string sceneName;

        public XEngineLogger(string sceneName)
        {
            this.sceneName = sceneName;
        }

        public string SceneName { set => this.sceneName = value; }

        public void Trace(string msg)
        {
            XEngine.Runtime.Debug.Log($"{this.sceneName} {msg}");
        }

        public void Debug(string msg)
        {
            XEngine.Runtime.Debug.Log($"{this.sceneName} {msg}");
        }

        public void Info(string msg)
        {
            XEngine.Runtime.Debug.Log($"{this.sceneName} {msg}");
        }

        public void Warning(string msg)
        {
            XEngine.Runtime.Debug.LogWarning($"{this.sceneName} {msg}");
        }

        public void Error(string msg)
        {
            XEngine.Runtime.Debug.LogError($"{this.sceneName} {msg}");
        }

        public void Error(Exception e)
        {
            XEngine.Runtime.Debug.LogError($"{this.sceneName,-10}\n{e}");
        }
    }
}
