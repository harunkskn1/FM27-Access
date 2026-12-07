using FM27Access.Navigation;


namespace FM27Access.Plugin.Server;

// The competition overview renders native leader cards as a flat walk. Group
// only complete, adjacent name/value pairs and keep all original action handles.
internal static class CompetitionSurface
{
    internal static void Restructure(List<ScreenWalker.RenderItem> items, object panel)
    {
        string panelName = NavigationManager.GetPanelName(panel);
        if (panelName == "CompetitionStagesCard")
        {
            foreach (var table in items.OfType<ScreenWalker.TableItem>())
                table.CompetitionStandings = true;
            return;
        }
        if (panelName != "CompetitionSite") return;

        var title = (ServerText.Clean(ServerText.GetTitle(panel)) ?? "").Trim();
        for (int i = 0; title.Length > 0 && i < Math.Min(4, items.Count); i++)
        {
            IAccessibleElement source = items[i] switch
            {
                ScreenWalker.StopItem { Element: Adapters.TextAdapter text } => text,
                ScreenWalker.JoinedTextItem { BodySource: null, Parts: [var part] } => part,
                _ => null,
            };
            if (source == null || source.CanActivate || source.HasContextMenu
                || ServerText.SafeRole(source) != "text"
                || !string.Equals(Label(source), title, StringComparison.OrdinalIgnoreCase)) continue;
            items[i] = new ScreenWalker.StopItem { Element = source, IsSectionTitle = true };
            break;
        }

        bool turkish = DocumentLanguage.IsTurkish(SI.Translation.TranslationManager.CurrentLanguage);
        items.Insert(0, new ScreenWalker.NoteItem
        {
            Text = turkish
                ? "Puan durumu için Turlar menüsünden Turlar’ı aç, ardından aşama filtresinden lig etabını seç. Ayrıntılı takım ve oyuncu tabloları İstatistikler menüsünde."
                : "For standings, open Stages from the Stages menu, then choose the league phase in the stage filter. Full player and team tables are in the Statistics menu."
        });

        bool hasStatsHeading = false;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is not ScreenWalker.StopItem section || !IsCommand(section)) continue;
            string caption = Label(section.Element);
            string rowHeading = caption switch
            {
                "Oyuncu İstatistikleri" => "Oyuncu",
                "Takım İstatistikleri" => "Takım",
                "Player Stats" or "Player Statistics" => "Player",
                "Team Stats" or "Team Statistics" => "Team",
                _ => null,
            };
            if (rowHeading == null) continue;

            var grouped = new List<ScreenWalker.RenderItem>();
            int end = i + 1;
            while (end < items.Count && items[end] is ScreenWalker.StopItem metric && IsCommand(metric))
            {
                // Another section command can immediately follow the last
                // metric. It only starts a table if it owns numeric rows.
                var rows = new List<List<List<ScreenWalker.RenderItem>>>();
                int next = end + 1;
                while (next + 1 < items.Count && items[next] is ScreenWalker.StopItem entity
                    && entity.Element.CanActivate && entity.Element.HasContextMenu
                    && items[next + 1] is ScreenWalker.StopItem value && IsNumber(value.Element))
                {
                    rows.Add(new() { new() { entity }, new() { value } });
                    next += 2;
                }
                if (rows.Count == 0) break;
                grouped.Add(metric);
                grouped.Add(new ScreenWalker.NativeFormTableItem
                {
                    Caption = caption + " – " + Label(metric.Element),
                    Headers = new[] { rowHeading, turkish ? "Değer" : "Value" },
                    RowHeader = 0,
                    Rows = rows,
                });
                end = next;
            }
            if (grouped.Count == 0) continue;
            items.RemoveRange(i + 1, end - i - 1);
            items.InsertRange(i + 1, grouped);
            if (!hasStatsHeading)
            {
                items.Insert(i++, new ScreenWalker.HeadingItem
                {
                    Level = 3,
                    Text = turkish ? "Turnuva istatistikleri özeti" : "Competition statistics summary",
                });
                hasStatsHeading = true;
            }
            i += grouped.Count;
        }
    }

    private static bool IsCommand(ScreenWalker.StopItem item) => item.Element.CanActivate
        && !item.Element.HasContextMenu && ServerText.SafeRole(item.Element) == "button";

    private static string Label(IAccessibleElement element) =>
        (ServerText.Clean(DisplayText.Of(element)) ?? "").Trim();

    private static bool IsNumber(IAccessibleElement element)
    {
        if (element.CanActivate || ServerText.SafeRole(element) != "text") return false;
        var value = Label(element);
        return value.Any(char.IsDigit) && value.All(c => char.IsDigit(c)
            || char.IsWhiteSpace(c) || c is '.' or ',' or '%' or '+' or '-' or '−');
    }

    // Confirm the native columns together before interpreting any short label.
    // The same Stages panel can also contain knockout, xG and fixtures tables.
    internal static bool IsTurkishStandings(IReadOnlyList<Contexts.TableHeader> headers)
    {
        var names = headers.Select(header => header.Text).ToHashSet(StringComparer.Ordinal);
        return names.IsSupersetOf(new[] { "Poz", "Takım", "Oyn", "G", "B", "M", "A", "Y", "AV", "Puan" });
    }

    internal static string StandingsHeader(string name) => name switch
    {
        "Poz" => "Sıra",
        "Bil" => "Tur bilgisi",
        "Oyn" => "Oynanan maç",
        "G" => "Galibiyet",
        "B" => "Beraberlik",
        "M" => "Mağlubiyet",
        "A" => "Atılan gol",
        "Y" => "Yenilen gol",
        "AV" => "Averaj",
        _ => name,
    };
}
