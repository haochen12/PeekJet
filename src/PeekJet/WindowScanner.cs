using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace PeekJet
{
    internal sealed class CodeWindow
    {
        internal IntPtr Handle;
        internal string Title;
        internal bool Minimized;
        private string cachedTitle, cachedProject;
        internal string ProjectName
        {
            get
            {
                if (cachedProject == null || cachedTitle != Title)
                { cachedTitle = Title; cachedProject = WindowTitles.ProjectName(Title); }
                return cachedProject;
            }
        }
    }

    internal static class WindowTitles
    {
        private static readonly string[] AppSuffixes = {
            " - Visual Studio Code - Insiders",
            " - Visual Studio Code Insiders",
            " - Visual Studio Code"
        };

        private static readonly string[] RemoteKinds = {
            "SSH:", "WSL:", "Dev Container:", "Container:", "Codespaces:", "Tunnel:", "Remote:"
        };

        internal static string ProjectName(string title)
        {
            string name = (title ?? "").Trim();
            if (name.Length == 0 || name == "Visual Studio Code" || name == "Visual Studio Code - Insiders") return "未打开项目";
            foreach (string suffix in AppSuffixes)
            {
                if (!name.EndsWith(suffix, StringComparison.Ordinal)) continue;
                name = name.Substring(0, name.Length - suffix.Length).Trim();
                break;
            }
            // Standard VS Code title: active editor - root/workspace name - application.
            // Remove the editor prefix while preserving spaces and hyphens within the project name.
            int separator = name.IndexOf(" - ", StringComparison.Ordinal);
            if (separator >= 0) name = name.Substring(separator + 3).Trim();
            int remote = name.LastIndexOf(" [", StringComparison.Ordinal);
            if (remote >= 0 && name.EndsWith("]", StringComparison.Ordinal))
            {
                string context = name.Substring(remote + 2);
                if (RemoteKinds.Any(kind => context.StartsWith(kind, StringComparison.OrdinalIgnoreCase)))
                    name = name.Substring(0, remote).Trim();
            }
            name = name.TrimStart('●', '•', ' ');
            if (name.Length == 0 || name == "Visual Studio Code" || name == "Visual Studio Code - Insiders") return "未打开项目";
            return name;
        }
    }

    internal static class Windows
    {
        [ThreadStatic] private static WindowScanner scanner;
        internal static List<CodeWindow> Find()
        {
            if (scanner == null) scanner = new WindowScanner();
            return scanner.Find();
        }
        private sealed class WindowScanner
        {
            private List<CodeWindow> found;
            // Cache process names for this enumeration, including processes with multiple top-level windows.
            private readonly Dictionary<uint, bool> names = new Dictionary<uint, bool>();
            private readonly StringBuilder className = new StringBuilder(256);
            private readonly StringBuilder title = new StringBuilder(2048);
            private readonly StringBuilder processPath = new StringBuilder(1024);
            private readonly Native.EnumWindowProc callback;
            internal WindowScanner() { callback = Visit; }
            internal List<CodeWindow> Find()
            {
                found = new List<CodeWindow>();
                names.Clear(); // Never trust a process ID from an earlier enumeration.
                Native.EnumWindows(callback, IntPtr.Zero);
                return found;
            }
            private bool Visit(IntPtr hwnd, IntPtr unused)
            {
                if (!Native.IsWindowVisible(hwnd) || Native.GetWindow(hwnd, 4) != IntPtr.Zero) return true;
                className.Clear();
                Native.GetClassName(hwnd, className, className.Capacity);
                const string prefix = "Chrome_WidgetWin_";
                if (className.Length < prefix.Length) return true;
                for (int i = 0; i < prefix.Length; i++) if (className[i] != prefix[i]) return true;
                uint pid;
                Native.GetWindowThreadProcessId(hwnd, out pid);
                bool isCode;
                if (!names.TryGetValue(pid, out isCode))
                {
                    isCode = false;
                    // Query only this process image, rather than asking .NET Framework
                    // Process.ProcessName to collect a system-wide process snapshot.
                    IntPtr process = Native.OpenProcess(0x1000, false, pid);
                    if (process != IntPtr.Zero)
                    {
                        try
                        {
                            uint length = (uint)processPath.Capacity;
                            processPath.Clear();
                            bool queried = Native.QueryFullProcessImageName(process, 0, processPath, ref length);
                            if (!queried && Marshal.GetLastWin32Error() == 122)
                            {
                                processPath.EnsureCapacity(32768);
                                length = (uint)processPath.Capacity;
                                queried = Native.QueryFullProcessImageName(process, 0, processPath, ref length);
                            }
                            if (queried)
                            {
                                string name = Path.GetFileName(processPath.ToString());
                                isCode = name.Equals("Code.exe", StringComparison.OrdinalIgnoreCase) ||
                                    name.Equals("Code - Insiders.exe", StringComparison.OrdinalIgnoreCase);
                            }
                        }
                        finally { Native.CloseHandle(process); }
                    }
                    names[pid] = isCode;
                }
                if (!isCode) return true;
                int cloaked;
                if (Native.DwmGetWindowAttribute(hwnd, 14, out cloaked, 4) == 0 && cloaked != 0) return true;
                title.Clear();
                Native.GetWindowText(hwnd, title, title.Capacity);
                if (title.Length > 0) found.Add(new CodeWindow { Handle = hwnd, Title = title.ToString(), Minimized = Native.IsIconic(hwnd) });
                return true;
            }
        }
        internal static bool Activate(IntPtr hwnd)
        {
            if (!Native.IsWindow(hwnd)) return false;
            if (Native.IsIconic(hwnd)) Native.ShowWindowAsync(hwnd, 9);
            return Native.SetForegroundWindow(hwnd);
        }
    }
}
