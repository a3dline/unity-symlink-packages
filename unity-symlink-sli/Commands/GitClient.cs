using System.Diagnostics;
using System.Text;

namespace AUnitySymlinkSli.Commands;

internal class GitClient(string localPath, string gitPath, string branch)
{
    public string RepositoryPath => Path.Combine(Environment.CurrentDirectory, localPath);
    
    public string[] GetPackages()
    {
        ShadowClone();
        return ProcessClient.Git($"-C {localPath} ls-tree -r --name-only HEAD")
                            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                            .Where(x => x.EndsWith("package.json", StringComparison.OrdinalIgnoreCase))
                            .ToArray();
    }
    
    public string CheckoutPackage(string packagePath)
    {
        return ProcessClient.Git($"-C {localPath} sparse-checkout set {packagePath}");
    }

    public void ShadowClone()
    {
        var pathInfo = new DirectoryInfo(RepositoryPath);
        var hasGit = Directory.Exists(Path.Combine(RepositoryPath, ".git"));
        if (pathInfo.Exists && hasGit)
        {
            Console.WriteLine($"Update \"{gitPath}\" tree to directory: {RepositoryPath}. Branch: {branch}");
            ProcessClient.Git($"-C {RepositoryPath} config remote.origin.fetch +refs/heads/{branch}:refs/remotes/origin/{branch}");
            ProcessClient.Git($"-C {RepositoryPath} fetch --depth=1 --filter=tree:0 --prune origin {branch}");
        }
        else
        {
            Console.WriteLine($"Clone \"{gitPath}\" tree to directory: {RepositoryPath}. Branch: {branch}");
            ProcessClient.Git($"clone --filter=tree:0 --no-checkout --depth=1 --branch {branch} {gitPath} {RepositoryPath}");    
        }
    }
    public void Update(string[] configurationMasks)
    {
        var maskString = new StringBuilder();
        foreach (var mask in configurationMasks)
        {
            // Folder
            maskString.Append(mask)
                      .Append("** ")
                      // Folder meta
                      .Append(mask.Substring(0, mask.Length - 1))
                      .Append(".meta ");
        }
        
        Console.WriteLine($"Initialize sparse checkout with masks:\n {maskString}");
        ProcessClient.Git($"-C {RepositoryPath} sparse-checkout init --no-cone");
        ProcessClient.Git($"-C {RepositoryPath} sparse-checkout set {maskString}");
        ProcessClient.Git($"-C {RepositoryPath} sparse-checkout reapply");
        
        Console.WriteLine("Checkout branch and reset");
        ProcessClient.Git($"-C {RepositoryPath} checkout {branch} --force");
        ProcessClient.Git($"-C {RepositoryPath} reset --hard");
        ProcessClient.Git($"-C {RepositoryPath} clean -fdx");
    }

    public string GetRemoteHeadHash()
    {
        return ProcessClient.Git($"ls-remote --heads {gitPath} {branch}");
    }

    

    
}