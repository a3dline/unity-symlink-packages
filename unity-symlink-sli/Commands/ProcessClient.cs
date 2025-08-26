using System.Diagnostics;

namespace AUnitySymlinkSli.Commands;

public static class ProcessClient
{
    public static string Git(string command)
    {
        var process = new Process
                      {
                          StartInfo = new ProcessStartInfo
                                      {
                                          FileName = "git",
                                          Arguments = command,
                                          RedirectStandardOutput = true,
                                          RedirectStandardError = true,
                                          UseShellExecute = false,
                                          CreateNoWindow = true
                                      }
                      };

        process.Start();

        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();

    #if DEBUG
        Console.WriteLine(stdout);
    #endif

        if (process.ExitCode != 0)
        {
            throw new Exception($"Git command failed with exit code {process.ExitCode}.\n{stderr}");
        }

        return stdout;
    }
}