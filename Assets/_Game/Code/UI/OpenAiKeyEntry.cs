using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.UI
{
    public static class OpenAiKeyEntry
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern string GftPromptForOpenAiKey(string message);

        public static string Read(string message) => GftPromptForOpenAiKey(message ?? string.Empty);
#else
        public static string Read(string message) => GUIUtility.systemCopyBuffer;
#endif
    }
}
