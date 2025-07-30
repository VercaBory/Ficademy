using System.Diagnostics;
using System.IO;
using UnityEngine;

public class LatexRenderer : MonoBehaviour
{
    public static void RenderLatex(string latexExpression, string outputPath)
    {
        string pythonExePath = Path.Combine(Application.streamingAssetsPath, "Python", "Python-Windows", "python.exe");
        string scriptPath = Path.Combine(Application.streamingAssetsPath, "Python", "render_latex.py");

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = pythonExePath,
            Arguments = $"\"{scriptPath}\" \"{latexExpression}\" \"{outputPath}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        Process process = new Process { StartInfo = psi };
        process.OutputDataReceived += (sender, args) => { if (args.Data != null) UnityEngine.Debug.Log(args.Data); };
        process.ErrorDataReceived += (sender, args) => { if (args.Data != null) UnityEngine.Debug.LogError(args.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        process.WaitForExit();
    }
}
