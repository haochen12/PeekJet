using System;
using Microsoft.Win32;

namespace PeekJet
{
    internal enum DockEdge { Top, Bottom, Left, Right }

    internal sealed class DockSettings
    {
        internal int PreferredWidth = 100;
        internal int PreferredNameWidth = 120;
        internal DockEdge DockEdge = DockEdge.Top;
        internal string ScreenDevice = "";
        internal bool FollowActive = true;
        internal bool AvoidWhileTyping = true;
        internal string ThemeId = "midnight";
        internal int HoverDelayMilliseconds = 150;
        internal bool ProjectNamesMode;

        internal void Load()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey("Software\\PeekJet") ?? Registry.CurrentUser.OpenSubKey("Software\\VSCodePreview"))
                {
                    if (key == null) return;
                    PreferredWidth = Math.Max(80, Math.Min(420, Convert.ToInt32(key.GetValue("PreviewWidth", 100))));
                    // Adopt the requested smaller appearance once, then preserve subsequent size choices.
                    if (Convert.ToInt32(key.GetValue("AppearanceVersion", 0)) < 4) PreferredWidth = Math.Min(100, PreferredWidth);
                    DockEdge savedEdge;
                    if (Enum.TryParse(Convert.ToString(key.GetValue("DockEdge", "Top")), out savedEdge) && Enum.IsDefined(typeof(DockEdge), savedEdge))
                        DockEdge = savedEdge;
                    ScreenDevice = Convert.ToString(key.GetValue("Screen", ""));
                    FollowActive = Convert.ToInt32(key.GetValue("FollowActive", 1)) != 0;
                    AvoidWhileTyping = Convert.ToInt32(key.GetValue("AvoidWhileTyping", 1)) != 0;
                    string savedTheme = Convert.ToString(key.GetValue("Theme", "midnight"));
                    if (ThemeCatalog.Valid(savedTheme)) ThemeId = savedTheme;
                    int savedDelay = Convert.ToInt32(key.GetValue("HoverDelayMilliseconds", 150));
                    if (savedDelay >= 50 && savedDelay <= 2000) HoverDelayMilliseconds = savedDelay;
                    string savedDisplayMode = Convert.ToString(key.GetValue("DisplayMode", "Preview"));
                    ProjectNamesMode = savedDisplayMode == "ProjectNamesMode" || savedDisplayMode == "NamesOnly";
                    PreferredNameWidth = Math.Max(100, Math.Min(440, Convert.ToInt32(key.GetValue("NameWidth", 120))));
                }
            }
            catch (Exception e) { Program.Log(e); }
        }

        internal void Save()
        {
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey("Software\\PeekJet"))
                {
                    key.SetValue("PreviewWidth", PreferredWidth);
                    key.DeleteValue("HideAfterSwitch", false);
                    key.SetValue("Screen", ScreenDevice);
                    key.SetValue("FollowActive", FollowActive ? 1 : 0);
                    key.SetValue("AppearanceVersion", 4);
                    key.SetValue("DockEdge", DockEdge.ToString());
                    key.SetValue("AvoidWhileTyping", AvoidWhileTyping ? 1 : 0);
                    key.SetValue("Theme", ThemeId);
                    key.SetValue("HoverDelayMilliseconds", HoverDelayMilliseconds);
                    key.SetValue("DisplayMode", ProjectNamesMode ? "ProjectNamesMode" : "Preview");
                    key.SetValue("NameWidth", PreferredNameWidth);
                }
            }
            catch (Exception e) { Program.Log(e); }
        }
    }
}
