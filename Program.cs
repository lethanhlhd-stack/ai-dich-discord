using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("AI Dịch Discord")]
[assembly: System.Reflection.AssemblyDescription("Dịch tin nhắn và tiếng lóng trong game")]
[assembly: System.Reflection.AssemblyProduct("AI Dịch Discord")]
[assembly: System.Reflection.AssemblyVersion("1.26.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.26.3.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.26.3.0")]

namespace TramMa
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TranslationWindow(openDiscord: args.Contains("--discord")));
        }
    }
}
