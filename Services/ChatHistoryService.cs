using System.Text.Json; 
using ChatMentor.Models;

namespace ChatMentor.Services;

public class ChatHistoryService //这个管对话记录的存和读——每次聊天存成一个 JSON 文件，下次打开 App 能读回来。
{
    private readonly string _chatFolder;
    
    public ChatHistoryService(string chatFolder)
    {
        _chatFolder = chatFolder;

    }

    public void Save(ChatSession session)//保存对话
{
    var fileName = $"{session.CreatedAt:yyyy-MM-dd_HH-mm}_{session.Title}.json";//把时间格式化成 2026-06-11_20-30
    var filePath = Path.Combine(_chatFolder, fileName);//拼接路径，比手写 / 安全
    var json = JsonSerializer.Serialize(session);//把 C# 对象转成 JSON 字符串
    File.WriteAllText(filePath, json);//写文件
}

    public List<ChatSession> LoadAll() //读取全部对话列表
    {
        var sessions = new List<ChatSession>();
        if (!Directory.Exists(_chatFolder)) return sessions;//如果目录不存在，直接返回空列表

        foreach(var file in Directory.GetFiles(_chatFolder, "*.json"))
        {
            var json = File.ReadAllText(file);//读文件内容
            var session = JsonSerializer.Deserialize<ChatSession>(json);//把 JSON 字符串转回 C# 对象
            if (session != null) sessions.Add(session);
        }

        //按创建时间倒序（最新的在最前面）
        sessions.Sort((a,b) => b.CreatedAt.CompareTo(a.CreatedAt));
        return sessions;
    }

    public void Delete(string sessionId)//删除指定对话
{
    foreach (var file in Directory.GetFiles(_chatFolder, "*.json"))
    {
        var json = File.ReadAllText(file);
        //JsonSerializer.Deserialize<ChatSession>(json) — 把 JSON 字符串还原成 C# 对象
        var session = JsonSerializer.Deserialize<ChatSession>(json);
        if (session?.Id == sessionId)
        {
            File.Delete(file);
            return;
        }
    }
}
}