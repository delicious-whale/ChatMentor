# ChatMentor — 设计说明书

**日期**：2026-06-11
**平台**：Android APK（.NET MAUI + C#）
**用途**：社交聊天辅助，结合个人 Obsidian 知识库 + DeepSeek API 出聊天建议

---

## 一、产品定义

Android App，截图读取聊天内容 → 加载 Obsidian 知识库 → DeepSeek 生成聊天建议。适用于微信、火花等任何社交 App。

---

## 二、技术栈

| 层 | 选型 | 说明 |
|---|---|---|
| UI 框架 | .NET MAUI | C# 编写，编译 Android APK |
| OCR | Google ML Kit Text Recognition | 离线识别截图文字+坐标 |
| 气泡排序 | 自写 BubbleSorter | 按 X 坐标分左右 → 标记对方/你 |
| 知识库读取 | System.IO | 读 Obsidian 仓库 .md 文件 |
| AI | DeepSeek API (deepseek-chat) | HTTP 调用 |
| 本地存储 | System.Text.Json | 对话记录 JSON 文件 |
| API Key | SecureStorage | 加密存储 |

---

## 三、架构

```
ChatMentor/
├── Systemfile/                      ← 项目文档
│   ├── DESIGN.md
│   ├── PLAN.md
│   ├── task_plan.md
│   ├── findings.md
│   └── progress.md
├── Models/
│   ├── ChatMessage.cs           — 消息：角色、内容、时间
│   └── ChatSession.cs           — 对话：消息列表、标题、时间
├── Services/
│   ├── VaultService.cs          — 读 Obsidian 仓库全部 .md
│   ├── DeepSeekService.cs       — DeepSeek API 调用
│   ├── ChatHistoryService.cs    — 对话记录 JSON 读写
│   └── OcrService.cs            — Android OCR，返回文字+坐标
├── Helpers/
│   └── BubbleSorter.cs          — 按 X 坐标分左右气泡
├── ViewModels/
│   ├── ChatListViewModel.cs     — 对话列表页
│   ├── ChatViewModel.cs         — 对话页
│   └── SettingsViewModel.cs     — 设置页
├── Views/
│   ├── ChatListPage.xaml        — 对话列表（主页）
│   ├── ChatPage.xaml            — 对话详情 + 选截图 + 输入框
│   └── SettingsPage.xaml        — 设置页
```

---

## 四、页面设计

### 对话列表页（主页）

- 显示已有对话，按最后更新时间排序
- 每行：标题 + 消息数 + 最后更新时间
- 顶栏 ➕ 新建对话
- 空状态："还没有对话，点击 ➕ 开始"
- 左滑删除对话

### 对话页

底部常驻：
- 📎 选截图按钮（从相册选）
- 文本输入框
- 发送按钮

截图流程：
1. 选图 → OCR 识别 → 按 X 坐标分左右
2. 文本填入输入框（带标签：[对方] / [你]）
3. 用户可编辑、补充、纠正
4. 手动点发送

消息展示：
- 聊天气泡样式（用户消息靠右/灰色，AI 建议靠左/蓝色）
- 首次发送时显示"正在加载知识库..."
- AI 回复时显示加载动画

### 设置页

| 字段 | 存储方式 | 说明 |
|---|---|---|
| Obsidian 仓库路径 | Preferences | 选文件夹 |
| DeepSeek API Key | SecureStorage | 加密 |
| 聊天记录存储位置 | Preferences | 默认 App 内部，可选自定义 |

---

## 五、核心逻辑

### 知识库加载

- 首次发送消息时触发
- 遍历仓库根目录，读全部 .md（跳过 .obsidian/ 等隐藏目录）
- 拼接为一段文本，整个对话生命周期缓存
- 超长时按文件修改时间倒序，优先取最近笔记（兜底）

### DeepSeek 调用

```
POST https://api.deepseek.com/v1/chat/completions

system: "你是聊天导师。以下是用户个人知识库：\n{全部笔记}\n
         结合知识库给出聊天回复建议。"
messages: [对话历史...]
```

| 参数 | 值 |
|---|---|
| model | deepseek-chat |
| max_tokens | 2000 |
| temperature | 0.7 |

### 气泡排序（BubbleSorter）

- OCR 返回文本块坐标
- X 坐标 < 屏幕宽度一半 → 对方
- X 坐标 ≥ 屏幕宽度一半 → 你
- 极端情况提供手动切换

### 对话记录存储

- 格式：JSON，一个对话一个文件
- 默认路径：`FileSystem.AppDataDirectory/chats/`
- 可改为自定义路径（如 Obsidian 仓库内）

---

## 六、错误处理

| 情况 | 处理 |
|---|---|
| 仓库路径未配置 | 弹提示 → 跳设置页 |
| 仓库无 .md | 提示"知识库为空" |
| API Key 无效 | 提示检查设置 |
| 网络超时 | 提示重试 |
| DeepSeek 余额不足 | 提示充值 |
| OCR 无文字 | 提示"未识别到文字，换张截图试试" |
| 读文件失败 | 跳过该文件，继续 |

---

## 七、MVP 边界

### ✅ 做
- 截图 OCR 识别聊天
- 气泡左右分
- 读 Obsidian 知识库
- DeepSeek 生成建议
- 对话列表管理（新建/删除）
- 对话历史持久化
- 追问能力

### ❌ 不做
- 悬浮球
- 实时监听
- 多语言
- 深色模式
- 知识库增量更新（每次全量读）
- 多知识库切换

---

## 八、验证标准

1. 配置仓库路径 + API Key 后可正常使用
2. 截图能正确识别文字并分左右气泡
3. 发送消息后收到 DeepSeek 回复
4. 回复中引用了知识库相关内容
5. 可追问，上下文保留
6. 对话列表可新建/删除
7. 关闭再打开，对话记录不丢
