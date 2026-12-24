using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("FatGoats TCG Full Setup (Everything Installer)")]
[assembly: AssemblyDescription("Installs .NET 8 SDK, tModLoader 1.4.4, FatGoatsTCG mod, compiles and enables it.")]
[assembly: AssemblyCompany("youngtoaster")]
[assembly: AssemblyProduct("FatGoats TCG Full Setup Installer")]
[assembly: AssemblyVersion("20.0.3.0")]
[assembly: AssemblyFileVersion("20.0.3.0")]

namespace FatGoatsTCGInstaller
{
    internal static class Program
    {
        private const string EmbeddedScriptName = "Install-FatGoatsTCG.ps1";

        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "FatGoatsTCG-Setup");
                Directory.CreateDirectory(tempDir);
                string scriptPath = Path.Combine(tempDir, "Install-FatGoatsTCG.ps1");

                // Always prefer extracting our bundled script so the EXE is 100% standalone
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(EmbeddedScriptName))
                {
                    if (s == null)
                    {
                        MessageBox.Show(
                            "Embedded installer script was not found inside FatGoatsTCG-Setup.exe.",
                            "FatGoats TCG Installer Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return 1;
                    }
                    using (FileStream fs = File.Create(scriptPath))
                    {
                        s.CopyTo(fs);
                    }
                }

                // Determine CLI vs GUI mode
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
                        {
                            passArgs.Append('"').Append(a.Replace("\"", "\\\"")).Append('"');
                        }
                        else
                        {
                            passArgs.Append(a);
                        }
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
                    "Failed to launch FatGoats TCG installer:\r\n\r\n" + ex.Message,
                    "FatGoats TCG Installer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
