using ET;
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using XEngine.Runtime;

namespace YIUIFramework
{
    public static class YIUIConstHelper
    {
        public const string YIUIConstAssetName = "YIUIConstAsset";
        public const string YIUIConstAssetPath = "Assets/GameRes/YIUI/YIUISettings/YIUIConstAsset.txt";

        private static YIUIConstAsset m_YIUIConstAsset;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            IncludeFields = true,
            WriteIndented = true,
        };

#if !XENGINE_EDITOR
        public static YIUIConstAsset Const => m_YIUIConstAsset ??= new YIUIConstAsset();
#endif

        public static async ETTask<bool> LoadAsset(ET.Scene scene)
        {
            if (Application.IsEditor)
            {
                m_YIUIConstAsset ??= new YIUIConstAsset();
                await ETTask.CompletedTask;
                return true;
            }

            m_YIUIConstAsset = await OdinSerializationHelper.RuntimeLoad<YIUIConstAsset>(scene, YIUIConstAssetName);
            m_YIUIConstAsset ??= new YIUIConstAsset();
            return true;
        }

#if XENGINE_EDITOR
        public static YIUIConstAsset Const => m_YIUIConstAsset ??= LoadEditorAsset();

        private static YIUIConstAsset LoadEditorAsset()
        {
            YIUIConstAsset constAsset = OdinSerializationHelper.EditorLoad<YIUIConstAsset>(YIUIConstAssetPath);
            constAsset ??= CreateAsset();
            return constAsset;
        }

        private static YIUIConstAsset CreateAsset()
        {
            YIUIConstAsset constAsset = new();
            try
            {
                string directoryPath = Path.GetDirectoryName(YIUIConstAssetPath);
                if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                File.WriteAllText(YIUIConstAssetPath, JsonSerializer.Serialize(constAsset, JsonOptions), Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.LogError($"写入文件失败: path = {YIUIConstAssetPath}, err = {e}");
            }

            return constAsset;
        }

        public static YIUIConstAsset ResetAsset()
        {
            return m_YIUIConstAsset = CreateAsset();
        }
#endif
    }
}
