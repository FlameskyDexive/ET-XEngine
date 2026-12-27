using System;
using System.Net.Http;
using XEngine.Runtime.AssetBundles;

namespace ET
{
    public static class CoroutineHelper
    {
        public static async ETTask GetAwaiter(this AsyncOperationBase asyncOperation)
        {
            if (asyncOperation == null || asyncOperation.IsDone)
            {
                return;
            }

            ETTask task = ETTask.Create(true);
            asyncOperation.Completed += _ => { task.SetResult(); };
            await task;
        }

        public static async ETTask<string> HttpGet(string link)
        {
            try
            {
                using HttpClient httpClient = new();
                HttpResponseMessage response = await httpClient.GetAsync(link);
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                int qIndex = link.IndexOf('?');
                string prefix = qIndex >= 0 ? link.Substring(0, qIndex) : link;
                throw new Exception($"http request fail: {prefix}\n{e}");
            }
        }
    }
}
