using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;

namespace TramMa
{
    internal sealed class DiscordMessage
    {
        internal string Header;
        internal string Author;
        internal string Text;
    }

    internal static class DiscordChat
    {
        static readonly string[] ProcessNames = { "Discord", "DiscordPTB", "DiscordCanary" };
        static readonly Regex Label = new Regex(
            @"^(.*?)\s+,\s([\s\S]*)\s+,\s((?:(?:Hôm nay|Hôm qua)\s+lúc\s+|(?:Today|Yesterday)\s+at\s+|\d{1,2}/\d{1,2}/\d{2,4}\s+)?\d{1,2}:\d\d(?:\s+\p{L}{2})?)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex EditMetadata = new Regex(
            @"\s+\((?:đã chỉnh sửa|edited)\)(?:\s+[^\r\n]*?\b\d{1,2}:\d{2}(?:\s+[\p{L}]{2})?)?(?=\s*(?:$|(?:Hình ảnh|Image|Tệp đính kèm|Attachment)\b))",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static string StripEditMetadata(string text)
        {
            return EditMetadata.Replace(text, "").Trim();
        }

        internal static List<DiscordMessage> ReadVisible()
        {
            var handle = IntPtr.Zero;
            foreach (string name in ProcessNames)
            {
                foreach (var process in Process.GetProcessesByName(name))
                {
                    using (process)
                    {
                        if (handle == IntPtr.Zero && process.MainWindowHandle != IntPtr.Zero &&
                            process.MainWindowTitle.IndexOf("Discord", StringComparison.OrdinalIgnoreCase) >= 0)
                            handle = process.MainWindowHandle;
                    }
                }
                if (handle != IntPtr.Zero) break;
            }
            if (handle == IntPtr.Zero)
                throw new IOException("Hãy mở cuộc trò chuyện trong Discord trên Windows.");
            var root = AutomationElement.FromHandle(handle);
            var lists = root.FindAll(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.List));
            var pane = lists.Cast<AutomationElement>().FirstOrDefault(list =>
            {
                string name = list.Current.Name ?? "";
                return !list.Current.IsOffscreen &&
                    (name.StartsWith("Tin nhắn trong ", StringComparison.OrdinalIgnoreCase) ||
                     name.StartsWith("Messages in ", StringComparison.OrdinalIgnoreCase) ||
                     name.StartsWith("Messages for ", StringComparison.OrdinalIgnoreCase));
            });
            var result = new List<DiscordMessage>();
            if (pane == null) return result;
            Rect viewport = pane.Current.BoundingRectangle;
            viewport.Intersect(root.Current.BoundingRectangle);
            if (viewport.IsEmpty) return result;
            var rows = pane.FindAll(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.ListItem));
            foreach (AutomationElement row in rows)
            {
                try
                {
                    Rect box = row.Current.BoundingRectangle;
                    if (row.Current.IsOffscreen || box.IsEmpty || !viewport.IntersectsWith(box)) continue;
                    var group = row.FindFirst(TreeScope.Children,
                        new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Group));
                    if (group == null) continue;
                    var match = Label.Match(group.Current.Name ?? "");
                    if (!match.Success) continue;
                    string author = Regex.Split(match.Groups[1].Value, @" đang phản hồi tới | replying to | Tag Máy Chủ: ")[0];
                    string body = match.Groups[2].Value.Trim();
                    if (body.Length > 0) result.Add(new DiscordMessage
                    {
                        Author = author,
                        Header = author + " · " + match.Groups[3].Value,
                        Text = body
                    });
                }
                catch (ElementNotAvailableException) { }
            }
            return result;
        }
    }
}

