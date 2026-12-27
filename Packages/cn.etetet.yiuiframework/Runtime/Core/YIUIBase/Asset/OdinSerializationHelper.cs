using System;
using System.IO;
using System.Text;
using System.Text.Json;
using ET;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace YIUIFramework
{
    /// <summary>
    /// 序列化文件存储助手（替代原版 OdinSerializationHelper，使用 System.Text.Json）。
    /// </summary>
    public static class OdinSerializationHelper
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            IncludeFields = true,
            WriteIndented = true,
        };

#if XENGINE_EDITOR
        public static T EditorLoad<T>(string path, DataFormat dataFormat = DataFormat.JSON)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return default;
                }

                string json = File.ReadAllText(path, Encoding.UTF8);
                return JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch (Exception e)
            {
                Debug.LogError($"读取文件失败: path = {path}, err = {e}");
                return default;
            }
        }
#endif

        public static async ETTask<T> RuntimeLoad<T>(ET.Scene scene, string assetName, DataFormat dataFormat = DataFormat.JSON)
        {
            EngineObject loadResult = await ET.EventSystem.Instance?.YIUIInvokeEntityAsync<YIUIInvokeEntity_Load, ETTask<EngineObject>>(scene, new YIUIInvokeEntity_Load
            {
                LoadType = typeof(TextAsset),
                ResName = assetName
            });

            if (loadResult is not TextAsset textAsset)
            {
                return default;
            }

            string text = textAsset.Text;
            if (string.IsNullOrEmpty(text))
            {
                return default;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(text, JsonOptions);
            }
            catch (Exception e)
            {
                Debug.LogError($"反序列化错误 {typeof(T).Name} {assetName}: {e}");
                return default;
            }
        }
    }
}
