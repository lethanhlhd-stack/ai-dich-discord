using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TramMa;

static class DiscordRegression
{
    sealed class Backend : HttpMessageHandler
    {
        internal int Calls;
        internal bool Fail;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Calls++;
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new StringContent(Fail
                ? "{\"done\":true,\"done_reason\":\"stop\",\"message\":{\"content\":\"[Chưa dịch]\"}}"
                : "{\"done\":true,\"done_reason\":\"stop\",\"message\":{\"content\":\"CT, TC\"}}");
            return Task.FromResult(response);
        }
    }

    static void Require(bool passed, string name)
    {
        if (!passed) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic;
    static FieldInfo Field(string name) { return typeof(TranslationWindow).GetField(name, Members); }
    static object Get(TranslationWindow form, string name) { return Field(name).GetValue(form); }

    static void Translate(TranslationWindow form, string source, string language)
    {
        var input = new List<DiscordMessage> { new DiscordMessage { Header = "Test", Text = source } };
        var work = (Task)typeof(TranslationWindow).GetMethod("TranslateDiscord", Members)
            .Invoke(form, new object[] { input, language, "test", CancellationToken.None });
        work.GetAwaiter().GetResult();
    }

    [STAThread]
    static int Main()
    {
        try
        {
            WindowsFormsSynchronizationContext.AutoInstall = false;
            var spoken = TranslationWindow.BuildSpokenDiscord(
                new List<DiscordMessage> {
                    new DiscordMessage { Author = "Lan · Team", Header = "Lan · Team · 18/12/2026 19:15" },
                    new DiscordMessage { Author = "Minh", Header = "Minh · 20:00" },
                    new DiscordMessage { Author = "Skipped", Header = "Skipped · 21:00" }
                },
                new List<string> { "Hẹn gặp ngày 20/12.", "Chào cả đội!", "[Chưa dịch] error" });
            Require(spoken == "Lan · Team. Hẹn gặp ngày 20/12." + Environment.NewLine + Environment.NewLine +
                "Minh. Chào cả đội!", "Speak uses author and translation only");
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "regression-memory-" + Guid.NewGuid().ToString("N") + ".json");
            var memory = new DiscordTranslationMemory(path);
            var handler = new Backend();
            using (var backend = new Ollama(handler))
            using (var form = new TranslationWindow(backend, false, memory))
            {
                var source = (TextBox)Get(form, "source");
                var result = (RichTextBox)Get(form, "result");
                source.Text = "Nguồn";
                Field("path").SetValue(form, "input.txt");
                Field("resultPath").SetValue(form, "output.txt");
                Field("discordMessages").SetValue(form, new List<DiscordMessage>());
                Translate(form, "CT and TC :grin: (edited)", "Tiếng Việt");
                Require(handler.Calls == 1 && result.Text.Contains("Băng Kết, Bộ Lạc Tranh Bá") && result.Text.Contains("😁"), "Discord glossary and emoji");
                var starts = new List<KeyValuePair<int, int>> {
                    new KeyValuePair<int, int>(0, 0), new KeyValuePair<int, int>(31, 2)
                };
                Require(TranslationWindow.SpokenMessageAt(starts, 30) == 0 &&
                    TranslationWindow.SpokenMessageAt(starts, 31) == 2, "Speech offsets follow message boundaries");
                var spans = (List<Tuple<int, int>>)Get(form, "discordResultSpans");
                var messageSpan = spans[0];
                var apply = typeof(TranslationWindow).GetMethod("SetSpokenHighlight", Members);
                apply.Invoke(form, new object[] { messageSpan });
                result.Select(messageSpan.Item1, 1);
                var firstColor = result.SelectionBackColor;
                result.Select(messageSpan.Item1 + messageSpan.Item2 - 1, 1);
                Require(firstColor.ToArgb() == System.Drawing.Color.FromArgb(255, 233, 158).ToArgb() &&
                    result.SelectionBackColor.ToArgb() == firstColor.ToArgb(), "Whole Discord message is highlighted");
                apply.Invoke(form, new object[] { null });
                result.Select(messageSpan.Item1, 1);
                Require(result.SelectionBackColor.ToArgb() == result.BackColor.ToArgb(), "Highlight clears after reading");
                var clear = (Button)Get(form, "clearAll");
                Require(clear.Text == "Xóa toàn bộ" && clear.Enabled, "Clear button is wired and enabled");
                typeof(Button).GetMethod("OnClick", Members).Invoke(clear, new object[] { EventArgs.Empty });
                Require(source.TextLength == 0 && result.TextLength == 0 && Get(form,"path") == null &&
                    Get(form,"resultPath") == null && Get(form,"discordMessages") == null &&
                    ((List<string>)Get(form,"discordResults")).Count == 0 &&
                    Get(form,"discordResultLanguage") == null && !clear.Enabled, "Clear both panes and current round state");
                Translate(form, "CT and TC :grin:", "Tiếng Việt");
                Require(handler.Calls == 1, "Reuse across rounds, including stripped edit label");
                Translate(form, "CT and TC :grin:", "Tiếng Anh");
                Require(handler.Calls == 2, "Separate target languages");
                memory.Save("Tiếng Việt", "CT and TC :grin:", "Bản dịch đã duyệt");
                Translate(form, "CT and TC :grin:", "Tiếng Việt");
                Require(handler.Calls == 2 && result.Text.Contains("Bản dịch đã duyệt"), "Reviewed translation overrides session");
                typeof(Button).GetMethod("OnClick", Members).Invoke(clear, new object[] { EventArgs.Empty });
                Require(memory.Find("Tiếng Việt", "CT and TC :grin:") == "Bản dịch đã duyệt", "Clear preserves reviewed memory on disk");
                handler.Fail = true;
                Translate(form, "Retry test", "Tiếng Việt");
                handler.Fail = false;
                Translate(form, "Retry test", "Tiếng Việt");
                Require(handler.Calls == 5, "Failure is retried and never cached");
                Require(DiscordChat.StripEditMetadata("Hold base 😁 (edited) Thursday, December 10, 2026 11:18 PM Image") ==
                    "Hold base 😁 Image" && DiscordChat.StripEditMetadata("Please type (edited) in your message.") ==
                    "Please type (edited) in your message.", "Strip Discord edit metadata without removing ordinary text");
                using (var second = new TranslationWindow(backend, false, memory))
                {
                    Translate(second, "Retry test", "Tiếng Việt");
                    Require(handler.Calls == 6, "Temporary memory is owned by the session");
                }
            }
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}