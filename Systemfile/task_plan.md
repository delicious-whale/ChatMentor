# ChatMentor — 执行看板

> 大局看 [PLAN.md](PLAN.md)，这里只管当前在做什么和踩了什么坑。

**日期**：2026-06-11
**当前阶段**：Step 4 — Services 层

---

## 本轮聚焦（≤3 个任务）

- [ ] `Services/VaultService.cs` — 遍历 Obsidian 仓库，拼接知识库
- [ ] `Services/ChatHistoryService.cs` — JSON 读写对话记录
- [ ] `Services/DeepSeekService.cs` — 调 DeepSeek API

---

## 已完成

- [x] `dotnet new maui --force` 创建项目骨架
- [x] 精简 csproj 只保留 `net10.0-android`
- [x] 删除模板 MainPage.xaml / MainPage.xaml.cs
- [x] AppShell.xaml 清空模板引用
- [x] `dotnet build -f net10.0-android` → 0 警告 0 错误
- [x] `dotnet add package CommunityToolkit.Mvvm` → 8.4.2
- [x] OCR 方案确认 → ML Kit 原生绑定（▶ findings.md #1）
- [x] Models/ChatMessage.cs → 编译通过
- [x] Models/ChatSession.cs → 编译通过
- [x] Services/VaultService.cs → 读 .md、跳隐藏目录、拼接文本
- [x] Services/ChatHistoryService.cs → Save / LoadAll / Delete

---

## 错误日志

> 每次出错记一条：时间 · 现象 · 尝试 · 根因 · 解决

| # | 时间 | 现象 | 尝试次数 | 根因 | 解决 |
|---|------|------|----------|------|------|
| - | - | - | - | - | - |

---

## 验证检查点

> 每完成一个 Step 对照 [DESIGN.md 验证标准](DESIGN.md#八-验证标准)

| # | 标准 | 状态 |
|---|------|------|
| 1 | 配置仓库路径 + API Key 后可正常使用 | ⬜ |
| 2 | 截图能正确识别文字并分左右气泡 | ⬜ |
| 3 | 发送消息后收到 DeepSeek 回复 | ⬜ |
| 4 | 回复中引用了知识库相关内容 | ⬜ |
| 5 | 可追问，上下文保留 | ⬜ |
| 6 | 对话列表可新建/删除 | ⬜ |
| 7 | 关闭再打开，对话记录不丢 | ⬜ |
| 8 | 可打包为 APK 并在真机安装 | ⬜ |
