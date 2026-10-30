using Empire_ERP.Models;
using System.Text.RegularExpressions;

namespace Empire_ERP.Helpers
{
    public static class AboutUsContentReader
    {
        public static AboutUsContent Load(string webRootPath)
        {
            var content = new AboutUsContent();
            try
            {
                if (string.IsNullOrWhiteSpace(webRootPath))
                {
                    return content;
                }

                string path = Path.Combine(webRootPath, "Client", "Dashboard.txt");
                if (!File.Exists(path))
                {
                    return content;
                }

                var sections = ParseIni(File.ReadAllLines(path));
                var hero = GetSection(sections, "Hero");
                var who = GetSection(sections, "WhoWeAre");
                var services = GetSection(sections, "Services");
                var contact = GetSection(sections, "Contact");

                content.HeroKicker = GetValue(hero, "Kicker");
                content.HeroTitle = GetValue(hero, "Title");
                content.HeroTagline = GetValue(hero, "Tagline");
                content.Chips = SplitChips(GetValue(hero, "Chips"));

                content.WhoWeAreTitle = GetValue(who, "Title");
                content.WhoWeAreParagraph1 = GetValue(who, "Paragraph1");
                content.WhoWeAreParagraph2 = GetValue(who, "Paragraph2");

                content.ServicesTitle = GetValue(services, "Title");
                content.Services = BuildServices(services);

                content.ContactTitle = GetValue(contact, "Title");
                content.AddressLabel = GetValue(contact, "AddressLabel");
                content.Address = GetValue(contact, "Address");
                content.PhoneLabel = GetValue(contact, "PhoneLabel");
                content.Phone = GetValue(contact, "Phone");
                content.Phone2Label = GetValue(contact, "Phone2Label");
                content.Phone2 = GetValue(contact, "Phone2");
                content.WebsiteLabel = GetValue(contact, "WebsiteLabel");
                content.WebsiteUrl = GetValue(contact, "WebsiteUrl");
                content.WebsiteText = GetValue(contact, "WebsiteText");
            }
            catch
            {
                return new AboutUsContent();
            }

            return content;
        }

        private static Dictionary<string, Dictionary<string, string>> ParseIni(string[] lines)
        {
            var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            string current = "";
            foreach (var raw in lines)
            {
                var line = raw?.Trim() ?? "";
                if (line.Length == 0 || line.StartsWith(';') || line.StartsWith('#'))
                {
                    continue;
                }

                if (line.StartsWith('[') && line.EndsWith(']') && line.Length > 2)
                {
                    current = line.Substring(1, line.Length - 2).Trim();
                    if (!sections.ContainsKey(current))
                    {
                        sections[current] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    }
                    continue;
                }

                if (string.IsNullOrEmpty(current))
                {
                    continue;
                }

                int eq = line.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }

                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                if (key.Length == 0)
                {
                    continue;
                }

                sections[current][key] = value;
            }

            return sections;
        }

        private static Dictionary<string, string> GetSection(
            Dictionary<string, Dictionary<string, string>> sections,
            string name)
        {
            if (sections.TryGetValue(name, out var section))
            {
                return section;
            }
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        private static string GetValue(Dictionary<string, string> section, string key)
        {
            if (section.TryGetValue(key, out var value) && value != null)
            {
                return value;
            }
            return "";
        }

        private static List<string> SplitChips(string chips)
        {
            if (string.IsNullOrWhiteSpace(chips))
            {
                return new List<string>();
            }

            return chips
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .ToList();
        }

        private static List<AboutUsServiceItem> BuildServices(Dictionary<string, string> section)
        {
            var indexes = new SortedSet<int>();
            var regex = new Regex(@"^Service(\d+)\.(Title|Icon|Description)$", RegexOptions.IgnoreCase);
            foreach (var key in section.Keys)
            {
                var match = regex.Match(key);
                if (match.Success && int.TryParse(match.Groups[1].Value, out int n))
                {
                    indexes.Add(n);
                }
            }

            var list = new List<AboutUsServiceItem>();
            foreach (int n in indexes)
            {
                list.Add(new AboutUsServiceItem
                {
                    Title = GetValue(section, $"Service{n}.Title"),
                    Icon = GetValue(section, $"Service{n}.Icon"),
                    Description = GetValue(section, $"Service{n}.Description")
                });
            }
            return list;
        }
    }
}
