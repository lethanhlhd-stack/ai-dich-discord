using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace TramMa
{
    internal static class DiscordGlossary
    {
        internal static readonly string[][] Terms = {
            new[] { "AFK", "Tạm rời máy" },
            new[] { "BRB", "Lát quay lại" },
            new[] { "BTW", "À mà / nhân tiện" },
            new[] { "GG", "Trận hay đấy / đánh hay lắm" },
            new[] { "GLHF", "Chúc may mắn, chơi vui nhé" },
            new[] { "GJ", "Làm tốt lắm" },
            new[] { "IDK", "Tôi không biết / chưa biết" },
            new[] { "IMO", "Theo tôi" },
            new[] { "NGL", "Nói thật nhé" },
            new[] { "NP", "Không có gì / không sao" },
            new[] { "TY", "Cảm ơn" },
            new[] { "YW", "Không có gì" },
            new[] { "DM", "Nhắn riêng" },
            new[] { "ETA", "Thời gian dự kiến" },
            new[] { "LFG", "Tìm nhóm chơi; đôi khi là lời hô cổ vũ" },
            new[] { "1v1", "Đấu một chọi một" },
            new[] { "AoE", "Đánh hoặc gây hiệu ứng diện rộng" },
            new[] { "KB", "Đẩy lùi" },
            new[] { "DPS", "Sát thương mỗi giây; cũng có thể chỉ vai trò gây sát thương" },
            new[] { "DMG", "Sát thương" },
            new[] { "CC", "Khống chế" },
            new[] { "PvP", "Người chơi đấu với nhau" },
            new[] { "PvE", "Người chơi đánh quái hoặc nội dung của game" },
            new[] { "F2P", "Chơi không nạp tiền" },
            new[] { "CT", "Băng Kết" },
            new[] { "TC", "Bộ Lạc Tranh Bá" },
            new[] { "co", "Phó bang khi nói về chức vụ" },
            new[] { "alt", "Tài khoản phụ" },
            new[] { "main", "Tài khoản chính hoặc tướng chính, tùy câu" },
            new[] { "dailies", "Nhiệm vụ hằng ngày" },
            new[] { "weeklies", "Nhiệm vụ hằng tuần" },
            new[] { "lineup", "Đội hình" },
            new[] { "meta", "Đội hình hoặc cách chơi thịnh hành" },
            new[] { "merge", "Sáp nhập bang hoặc server" },
            new[] { "zeroed", "Bị đánh về 0" },
            new[] { "revive scroll", "Cuộn hồi sinh" },
            new[] { "whale", "Người nạp rất nhiều tiền" },
            new[] { "top up", "Nạp tiền" },
            new[] { "chest farming", "Cày rương" },
            new[] { "exchange tokens", "Xu đổi thưởng" },
            new[] { "frontliner", "Tướng tuyến trước" },
            new[] { "our range", "Cụm server của mình" },
            new[] { "Stargems", "Tên tiền trong game, giữ nguyên" },
            new[] { "keep someone in the loop", "Cập nhật tình hình cho người đó" },
            new[] { "burn bridges", "Cắt đứt quan hệ" },
            new[] { "sick lineup", "Đội hình ngầu hoặc quá mạnh, tùy câu" },
        };

        static readonly System.Collections.Generic.Dictionary<string, string> FullNames =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "AFK", "Away From Keyboard" },
            { "BRB", "Be Right Back" },
            { "BTW", "By The Way" },
            { "GG", "Good Game" },
            { "GLHF", "Good Luck, Have Fun" },
            { "GJ", "Good Job" },
            { "IDK", "I Don't Know" },
            { "IMO", "In My Opinion" },
            { "NGL", "Not Gonna Lie" },
            { "NP", "No Problem" },
            { "TY", "Thank You" },
            { "YW", "You're Welcome" },
            { "DM", "Direct Message" },
            { "ETA", "Estimated Time of Arrival" },
            { "LFG", "Looking For Group" },
            { "1v1", "One versus One" },
            { "AoE", "Area of Effect" },
            { "KB", "Knockback" },
            { "DPS", "Damage Per Second" },
            { "DMG", "Damage" },
            { "CC", "Crowd Control" },
            { "PvP", "Player versus Player" },
            { "PvE", "Player versus Environment" },
            { "F2P", "Free to Play" },
            { "CT", "Crystal Throne" },
            { "TC", "Tribe Clash" },
            { "co", "Co-leader" },
            { "alt", "Alternate account" },
        };

        internal static string DisplayTerm(string abbreviation)
        {
            string fullName;
            return FullNames.TryGetValue(abbreviation, out fullName)
                ? abbreviation + " (" + fullName + ")" : abbreviation;
        }

        internal static string ApplyEventNames(string source, string translation, string language)
        {
            if (language != "Tiếng Việt") return translation;
            const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
            const string protectedText = @"https?://[^\s<>]+|<[^<>\r\n]+>|[@#][\w.-]+|`[^`\r\n]+`";
            string sourceText = Regex.Replace(source, protectedText, "", options);
            bool ct = Regex.IsMatch(sourceText, @"\b(?:CT|Crystal\s+Throne)\b", options);
            bool tc = Regex.IsMatch(sourceText, @"\b(?:TC|Tribe\s+Clash)\b", options);
            return Regex.Replace(translation,
                protectedText + @"|(?<ct>\b(?:CT|Crystal\s+Throne|Băng\s+Kết)\b)|(?<tc>\b(?:TC|Tribe\s+Clash|Bộ\s+Lạc\s+Tranh\s+Bá)\b)",
                match => ct && match.Groups["ct"].Success ? "Băng Kết" :
                    tc && match.Groups["tc"].Success ? "Bộ Lạc Tranh Bá" : match.Value, options);
        }

        internal static string Guidance(string text)
        {
            var matches = Terms.Where(pair => Regex.IsMatch(text,
                @"(?<![\p{L}\p{N}_])" + Regex.Escape(pair[0]) + @"(?![\p{L}\p{N}_])",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
            string relevant = String.Join("; ", matches.Select(pair => pair[0] + " = " + pair[1]));
            return relevant.Length == 0 ? "" :
                " In gaming conversation, use these terminology hints only when their meaning fits: " + relevant + ".";
        }
    }
}

