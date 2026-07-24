using System;
using System.Diagnostics;
using System.Text;

namespace PrinterInstallerHub.Services {
    public static class CommandExecutor {
        public static string RunPowerShell(string script, out bool success) {
            byte[] scriptBytes = Encoding.Unicode.GetBytes(script);
            string encodedScript = Convert.ToBase64String(scriptBytes);

            ProcessStartInfo psi = new ProcessStartInfo {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + encodedScript,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(psi)) {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                success = process.ExitCode == 0;
                return success ? output : error;
            }
        }

        public static string RunCommand(string exe, string args, out bool success) {
            ProcessStartInfo psi = new ProcessStartInfo {
                FileName = exe,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(psi)) {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                success = process.ExitCode == 0;
                return success ? output : output + "\n" + error;
            }
        }
    }
}
