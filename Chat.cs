// 初学时只改这个文件。每次改完保存，双击 build.cmd 重新生成程序。
static class Chat
{
    // 以后接 Ollama 时，把这里的规则换成本地模型调用。
    // 模型生成需要时间，到时把 Reply 改成异步方法，发送处用 await 等待。
    public static string Reply(string message, bool brief)
    {
        if (brief) return message.Contains("挥手") ? "嗨！" : "收到！";
        if (message.Contains("挥手")) return "看，这只手在向你打招呼！";
        if (message.Contains("你好")) return "你好呀！今天想聊点什么？";
        if (message.Contains("你是谁")) return "我是琉璃，住在这个小窗口里的精灵。";
        return "我听到你说「" + message + "」。我还在学怎么接话。";
    }

    // 系统语音，默认不朗读。换语音引擎时改这一段。
    static System.Speech.Synthesis.SpeechSynthesizer speaker;
    public static string[] Voices()
    {
        var names = new System.Collections.Generic.List<string>();
        try {
            speaker = new System.Speech.Synthesis.SpeechSynthesizer();
            foreach (var v in speaker.GetInstalledVoices())
                if (v.Enabled) {
                    if (v.VoiceInfo.Culture.TwoLetterISOLanguageName == "zh") names.Insert(0,v.VoiceInfo.Name);
                    else names.Add(v.VoiceInfo.Name);
                }
        } catch (System.Exception) { Close(); names.Clear(); }
        return names.ToArray();
    }

    public static bool Speak(string text, string voice, int volume)
    {
        try {
            speaker.SpeakAsyncCancelAll();
            speaker.SelectVoice(voice);
            speaker.Volume = volume;
            speaker.SpeakAsync(text);
            return true;
        } catch (System.Exception) { return false; }
    }
    public static void Close()
    {
        if (speaker != null) { speaker.Dispose(); speaker = null; }
    }
}


