using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("FatGoats TCG Mod-Only Installer")]
[assembly: AssemblyDescription("Downloads and enables FatGoatsTCG.tmod for existing tModLoader 1.4.4 installations.")]
[assembly: AssemblyCompany("youngtoaster")]
[assembly: AssemblyProduct("FatGoats TCG Mod Installer")]
[assembly: AssemblyVersion("20.0.3.0")]
[assembly: AssemblyFileVersion("20.0.3.0")]

namespace FatGoatsTCGModInstaller
{
    internal static class Program
    {
        private const string EmbeddedScriptName = "Install-FatGoatsTCG-ModOnly.ps1";

        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "FatGoatsTCG-ModInstaller");
                Directory.CreateDirectory(tempDir);
                string scriptPath = Path.Combine(tempDir, EmbeddedScriptName);

                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(EmbeddedScriptName))
                {
                    if (s == null)
                    {
                        MessageBox.Show(
                            "Embedded mod installer script was not found.",
                            "FatGoats TCG Mod Installer Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return 1;
                    }
                    using (FileStream fs = File.Create(scriptPath))
                    {
                        s.CopyTo(fs);
                    }
                }

                bool cliMode = false;
                StringBuilder passArgs = new StringBuilder();
                if (args != null)
                {
                    foreach (string a in args)
                    {
                        if (string.Equals(a, "-Cli", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(a, "-Silent", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(a, "-DryRun", StringComparison.OrdinalIgnoreCase))
                        {
                            cliMode = true;
                        }
                        passArgs.Append(" ");
                        if (a.IndexOf(' ') >= 0)
                            passArgs.Append('"').Append(a.Replace("\"", "\\\"")).Append('"');
                        else
                            passArgs.Append(a);
                    }
                }

                string modeFlag = cliMode ? "" : " -Gui";
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + scriptPath + "\"" + modeFlag + passArgs.ToString();
                psi.UseShellExecute = false;
                psi.CreateNoWindow = !cliMode;
                psi.WorkingDirectory = Path.GetDirectoryName(asm.Location) ?? Environment.CurrentDirectory;

                using (Process proc = Process.Start(psi))
                {
                    if (proc == null) return 1;
                    proc.WaitForExit();
                    return proc.ExitCode;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to launch FatGoats TCG Mod Installer:\r\n\r\n" + ex.Message,
                    "FatGoats TCG Mod Installer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
