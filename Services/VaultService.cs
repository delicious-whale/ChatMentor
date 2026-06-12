namespace ChatMentor.Services;

public class VaultService
{
 public string LoadVault(string vaultPath)
    {
         // 第一步：找到所有 .md 文件
        var files = Directory.GetFiles(vaultPath, "*.md*", SearchOption.AllDirectories);
        var result = new System.Text.StringBuilder();//拼大量字符串比 += 快，避免每次新建 string 对象

        foreach (var file in files)
        {
            //跳过隐藏目录（路径里包含 \.xxx 的）、
            if(file.Contains("\\.obsidian") || file.Contains("\\.git")) continue;

            //读文件内容，拼到结果里面
            var content = File.ReadAllText(file);
            result.AppendLine($"##{Path.GetFileName(file)}");
            result.AppendLine(content);
            result.AppendLine();   

        }

        return result.ToString();
    }
}

