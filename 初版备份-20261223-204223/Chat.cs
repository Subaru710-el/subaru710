// 初学时只改这个文件。每次改完保存，双击 build.cmd 重新生成程序。
static class Chat
{
    // 以后接 Ollama 时，把这里的规则换成本地模型调用。
    // 模型生成需要时间，到时把 Reply 改成异步方法，发送处用 await 等待。
    public static string Reply(string message)
    {
        if (message.Contains("挥手")) return "看，这只手在向你打招呼！";
        if (message.Contains("你好")) return "你好呀！今天想聊点什么？";
        if (message.Contains("你是谁")) return "我是小零，住在这个小窗口里的火柴人。";
        return "我听到你说「" + message + "」。我还在学怎么接话。";
    }

    // 以后可在这里用 Windows 系统语音异步朗读 text。现在保持静音。
    public static void Speak(string text)
    {
    }
}
