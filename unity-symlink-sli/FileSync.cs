using AUnitySymlinkSli.Commands;

namespace AUnitySymlinkSli;

public class FileSync(string sourcePath, string destinationPath)
{
    public void Sync()
    {
        if (!Directory.Exists(sourcePath))
        {
            throw new DirectoryNotFoundException($"Source path '{sourcePath}' does not exist.");
        }
        
        if (!Directory.Exists(destinationPath))
        {
            Directory.CreateDirectory(destinationPath);
        }
        
        var sourceFiles = Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories);
        var destinationFiles = Directory.GetFiles(destinationPath, "*", SearchOption.AllDirectories);
        var gitPath = ProcessClient.Git("rev-parse --git-dir").Trim();
        var repositoryPath = Path.Combine(gitPath, "..");
        
        var excludeFilePath = Path.Combine(gitPath, "info", "exclude");
        var excludeLines = File.Exists(excludeFilePath)
                               ? File.ReadAllLines(excludeFilePath)
                                     .Where(x=> !x.StartsWith('#'))
                                     .Where(x=> !string.IsNullOrWhiteSpace(x))
                                     .ToArray()
                               : [];
        
        
        
        var excluded = new List<string>();
        
        foreach (var sourceFile in sourceFiles)
        {
            var relativePath = Path.GetRelativePath(sourcePath, sourceFile);
            var newPath = Path.Combine(destinationPath, relativePath);
            var newDir = Path.GetDirectoryName(newPath);
            if (!Directory.Exists(newDir))
            {
                Directory.CreateDirectory(newDir!);
            }

            if (File.Exists(newPath))
            {
                File.SetAttributes(newPath, FileAttributes.Normal);
            }
            
            File.Copy(sourceFile, newPath, true);
            Console.WriteLine($"Copied/Updated: {newPath}");
            File.SetAttributes(newPath, FileAttributes.ReadOnly);
            var excludePath = Path.GetRelativePath(repositoryPath, newPath).Replace("\\", "/");
            excluded.Add(excludePath);
        }

        for (var i = 0; i < excludeLines.Length; i++)
        {
            var excludeLine = excludeLines[i];
            var filePath = Path.Combine(repositoryPath, excludeLine);
            if (File.Exists(filePath) && !excluded.Contains(excludeLine))
            {
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
                excludeLines[i] = "";
            }
        }

        var newExcludeLines = excludeLines.Where(x => x != "").ToList();
        foreach (var s in excluded)
        {
            if (!excludeLines.Contains(s, StringComparer.OrdinalIgnoreCase))
            {
                newExcludeLines.Add(s);
            }
        }
        
        File.WriteAllLines(excludeFilePath, newExcludeLines);
    }
}