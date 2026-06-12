namespace ChatMentor.Models;

public class ChatSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;//对话标题（默认用第一条消息截断）
    public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();//消息列表
    public DateTime CreatedAt { get; set; } = DateTime.Now;//创建时间
}
