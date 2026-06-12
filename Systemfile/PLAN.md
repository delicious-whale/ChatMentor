# ChatMentor — 实施计划

**日期**：2026-06-11
**平台**：Android APK（.NET MAUI + C#）
**目标**：从零到可安装 APK

---

## 环境确认

| 组件 | 状态 |
|---|---|
| .NET SDK 10.0.300 | ✅ |
| MAUI android workload | ✅ |
| VS 2022 Pro | ✅ |

---

## 实施步骤

### Step 1：创建项目脚手架

```bash
cd D:\MyDesktop\MyProject
dotnet new maui -n ChatMentor
cd ChatMentor
```

- 精简 csproj，只保留 `net10.0-android`
- 删除模板自带页面代码
- `dotnet build -f net10.0-android` 确认编译通过

---

### Step 2：安装依赖

```bash
dotnet add package CommunityToolkit.Mvvm   # MVVM 简化
```

ML Kit Text Recognition 通过 Android 原生绑定调用（不通过 NuGet），在 `Platforms/Android/` 下处理。

---

### Step 3：Model 层

- `Models/ChatMessage.cs` — Id、Role(user/assistant)、Content、Timestamp
- `Models/ChatSession.cs` — Id、Title、Messages、CreatedAt

---

### Step 4：Services 层

**VaultService.cs**：
- 从设置中读取仓库路径
- 遍历所有 .md 文件
- 跳过 .obsidian/ 等隐藏目录
- 拼接为单段文本
- 按修改时间排序，超长时截断

**ChatHistoryService.cs**：
- JSON 序列化/反序列化 ChatSession
- 文件命名：`yyyy-MM-dd_HH-mm_标题.json`
- 列出所有对话、按时间排序
- 删除对话

**DeepSeekService.cs**：
- HttpClient POST 调用 DeepSeek API
- 构造 messages（system + 对话历史）
- 超时 30s
- 错误码映射为中文提示

**OcrService.cs**：
- 调用 Android ML Kit Text Recognition
- 返回 `List<TextBlock>`（文本 + 边界坐标）
- 在 `Platforms/Android/` 中实现原生绑定

---

### Step 5：BubbleSorter

- 输入：OCR 返回的文本块列表
- 输出：`[(角色, 文本), ...]`
- 逻辑：X 坐标 < 屏幕宽度/2 → 对方，否则 → 你
- 特殊：Y 坐标相差较大的文本块视为不同消息
- 提供手动切换按钮（以防识别错误）

---

### Step 6：设置页

- 仓库路径选择（文件夹浏览器）
- API Key 输入（SecureStorage）
- 聊天记录存储路径（默认/自定义）
- 首次使用引导

---

### Step 7：对话列表页（主页）

- CollectionView 展示对话列表
- 按最后更新时间倒序
- ➕ 按钮新建对话
- 左滑删除（SwipeView）
- 空状态提示

---

### Step 8：对话页

- 聊天气泡布局（用户靠右、AI 靠左）
- 底部：📎选图按钮 + 输入框 + 发送按钮
- 截图→OCR→填入输入框流程
- 知识库首次加载动画
- AI 回复加载动画
- 错误提示横幅

---

### Step 9：打包 APK

```bash
dotnet publish -f net10.0-android -c Release
```

APK 位置：`bin/Release/net10.0-android/publish/`

---

## 文件创建顺序

1. 项目脚手架 + csproj 精简
2. Models/ (ChatMessage, ChatSession)
3. Services/VaultService.cs
4. Services/ChatHistoryService.cs
5. Services/DeepSeekService.cs
6. Services/OcrService.cs（Platforms/Android/）
7. Helpers/BubbleSorter.cs
8. ViewModels/ + Views/SettingsPage
9. ViewModels/ + Views/ChatListPage（主页）
10. ViewModels/ + Views/ChatPage（核心对话页）
11. 打包 APK

**原则**：每写一个文件就编译 + 部署看一眼。

---

## 关键风险

| 风险 | 对策 |
|---|---|
| ML Kit 在 MAUI 中集成困难 | 用 Xamarin.Android 绑定，或降级为 Tesseract |
| OCR 坐标不准确 | BubbleSorter 加手动切换按钮 |
| 知识库过大超 API 限制 | 按修改时间截断，优先最近笔记 |
| DeepSeek API 不稳定 | 超时 30s + 重试 1 次 |
