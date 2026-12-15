using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace FM27Access.Plugin.Adapters;

internal class SquadPlayerButtonAdapter : ButtonAdapter
{
    public SquadPlayerButtonAdapter(VisualElement element) : base(element) { }

    // The detailed label includes condition and body language on both surfaces: speech
    // reads GetAnnouncement, the HTML surface reads GetLabel (via DisplayText), and the
    // live-values channel re-reads GetLabel each tick so condition/morale refresh in place.
    public override string GetLabel() => base.GetLabel() + (MatchPlayerRow == null ? DetailSuffix() : "");

    public override string GetAnnouncement() => base.GetAnnouncement() + (MatchPlayerRow == null ? DetailSuffix() : "");

    // The player card is a custom HTML feature that deliberately shows its whole label
    // (name plus condition/morale detail), so it does not split into primary/secondary.
    protected override bool SplitsLabel => false;

    // FM27's player-card action is nested under a layout wrapper inside the squad row.
    protected override VisualElement MatchPlayerRow => Server.MatchSquadReadout.FindRowRoot(Element);

    // The generic text collectors join every SIText descendant, which otherwise wedges the
    // shirt number and a bare goal/assist count mid-label. Suppress those nodes here so the
    // shirt number is dropped entirely and the goal/assist counts are read separately, with
    // labels, in DetailSuffix.
    private static readonly HashSet<string> ExcludedNames = new(StringComparer.Ordinal)
    {
        "fm-tactics-shirt-number", "goalSpacer", "assistSpacer",
    };

    internal static ISet<string> MatchTextExclusions => ExcludedNames;

    protected override ISet<string> ExcludedTextNodeNames => ExcludedNames;

    internal static string ReadMatchMorale(VisualElement element, VisualElement row)
    {
        if (Server.MatchSquadReadout.TryReadRowBodyLanguage(row, out var word))
            return word;
        var frame = FindByName(element, "Data frame");
        var label = frame != null ? ReadMoraleIcon(frame) : null;
        return label ?? Server.MatchSquadReadout.ReadRowMoraleIcon(row);
    }

    // Composes ", {morale}, {condition} condition" from the live sprites. The body-language
    // word stands alone ("Calm", "Overwhelmed by the feedback"): a "body language" suffix
    // after the game's own descriptor is redundant per user.
    // Empty when the data frame or its icons are absent. base.GetAnnouncement builds from
    // SIText only (never the condition/morale sprites), so appending here adds the detail
    // exactly once; a real player card always has name text, so its empty-texts fallback to
    // GetLabel never fires.
    private string DetailSuffix()
    {
        var dataFrame = FindByName(Element, "Data frame");
        if (dataFrame == null)
            return "";

        var conditionLabel = GetConditionLabel(dataFrame);
        var moraleLabel = ReadMatchMorale(Element, Element);

        var suffix = "";
        if (moraleLabel != null)
            suffix += $", {moraleLabel}";
        if (conditionLabel != null)
            suffix += ", " + conditionLabel;

        return suffix + StatusSuffix();
    }

    // Goals, assists, cards and injury, from the row's binding node in a single read. The
    // rendered spacer text is the fallback for goals/assists only — it is all the DOM can tell
    // us — and an existing-but-unreadable row says so rather than implying a clean sheet.
    private string StatusSuffix()
    {
        var read = Server.MatchSquadReadout.TryReadRowStatus(Element, out var status);
        if (read != Server.MatchSquadReadout.RowStatusRead.Ok)
        {
            var fallback = SpacerCountSuffix();
            return read == Server.MatchSquadReadout.RowStatusRead.Unreadable
                ? fallback + $", match status {Speech.Degrade.Unavailable}"
                : fallback;
        }

        var suffix = "";
        if (status.Goals > 0)
            suffix += $", {status.Goals} goal{(status.Goals == 1 ? "" : "s")}";
        if (status.Assists > 0)
            suffix += $", {status.Assists} assist{(status.Assists == 1 ? "" : "s")}";
        if (status.Yellow)
            suffix += ", booked";
        if (status.Red)
            suffix += ", sent off";
        if (status.InjuryType != 0)
            suffix += $", injured, injury code {status.InjuryType}";

        NoteInjuryCode(status.InjuryType);
        return suffix;
    }

    // The injury field is a numeric enum whose non-zero meanings are not in the decompiled
    // source, so the code is spoken raw rather than guessed at. Log each distinct code once so a
    // live sighting can be mapped to the game's own wording later.
    private static readonly HashSet<long> SeenInjuryCodes = new();

    private static void NoteInjuryCode(long code)
    {
        if (code == 0 || !SeenInjuryCodes.Add(code)) return;
        Speech.Log.Info($"[SquadPlayerButton] Unmapped MatchInjuryType code {code} seen live");
    }

    private string SpacerCountSuffix()
    {
        var suffix = "";
        var goals = ReadSpacerCount(Element, "goalSpacer");
        if (goals != null)
            suffix += $", {goals} goal{(goals == "1" ? "" : "s")}";
        var assists = ReadSpacerCount(Element, "assistSpacer");
        if (assists != null)
            suffix += $", {assists} assist{(assists == "1" ? "" : "s")}";
        return suffix;
    }

    // Reads the goal/assist count from the named spacer. The count's SIText only exists when
    // the player has scored/assisted; the spacer's inner SIVisible is collapsed otherwise, so
    // a missing or invisible text node means none, and we omit that part of the suffix.
    private static string ReadSpacerCount(VisualElement element, string spacerName)
    {
        var spacer = FindByName(element, spacerName);
        if (spacer == null)
            return null;

        var count = FindVisibleText(spacer);
        return string.IsNullOrEmpty(count) ? null : count;
    }

    private static string FindVisibleText(VisualElement root)
    {
        for (int i = 0; i < root.hierarchy.childCount; i++)
        {
            var child = root.hierarchy[i];
            if (!ElementBridge.IsVisible(child))
                continue;

            var textEl = child.TryCast<UnityEngine.UIElements.TextElement>();
            if (textEl != null && !string.IsNullOrEmpty(textEl.text))
                return textEl.text;

            var deeper = FindVisibleText(child);
            if (deeper != null)
                return deeper;
        }
        return null;
    }

    private string GetConditionLabel(VisualElement dataFrame)
    {
        var conditionIcon = FindByName(dataFrame, "Conditionicon");
        if (conditionIcon == null)
            return null;

        // Prefer the live percentage from the row's binding node (per user): the sprite bands
        // are coarse — 91–100 all render the same "Excellent" heart — while the number moves
        // continuously. The sprite word is the fallback when the binding is unreadable: the
        // game's own truth, just coarser.
        if (Server.MatchSquadReadout.TryReadRowCondition(Element, out var percent))
            return Server.ServerText.IsTurkishUi
                ? $"Kondisyon yüzde {Math.Round(percent)}"
                : Math.Round(percent).ToString(System.Globalization.CultureInfo.InvariantCulture) + "% condition";

        var spriteName = SpriteHelper.ReadSpriteName(conditionIcon);
        if (spriteName == null)
            return null;

        var label = SpriteHelper.TryConditionLabel(spriteName);
        if (label != null)
            return label;

        Speech.Log.Warn($"[SquadPlayerButton] Condition sprite has no level: \"{spriteName}\"");
        return null;
    }

    private static string ReadMoraleIcon(VisualElement dataFrame)
    {
        var moraleImage = FindMoraleImage(dataFrame);
        if (moraleImage == null)
            return null;

        string spriteName;
        try
        {
            var bg = moraleImage.resolvedStyle.backgroundImage;
            spriteName = bg.sprite?.name ?? bg.vectorImage?.name ?? bg.texture?.name;
        }
        catch
        {
            return null;
        }

        if (spriteName == null)
            return null;

        var label = SpriteHelper.TryMoraleLabel(spriteName);
        if (label != null)
            return label.Replace(" morale", "");

        Speech.Log.Warn($"[SquadPlayerButton] Unknown morale sprite: \"{spriteName}\"");
        return null;
    }

    private static VisualElement FindChildDropdownElement(VisualElement element)
    {
        for (int i = 0; i < element.hierarchy.childCount; i++)
        {
            var child = element.hierarchy[i];
            if (child.GetIl2CppType().Name == "SIDropdown")
                return child;
            // FM27's compact row wraps its own dropdown in one template.
            // Require the actual open-descendant command and its optional
            // native target, so unrelated nested card controls stay separate.
            if (child.GetIl2CppType().Name != "TemplateContainer" || child.hierarchy.childCount != 1
                || child.hierarchy[0].GetIl2CppType().Name != "SIDropdown") continue;
            var dropdown = child.hierarchy[0];
            var events = element.TryCast<SI.Bindable.SIButton>()?.Events;
            if (events == null) continue;
            for (int e = 0; e < events.Count; e++)
            {
                var open = events[e]?.TryCast<FM.UI.OpenDescendantDropdownEvent.OpenDescendantDropdownEventContext>();
                if (open != null && (string.IsNullOrEmpty(open.m_optionalDropdownName)
                    || open.m_optionalDropdownName == dropdown.name)) return dropdown;
            }
        }
        return null;
    }

    // The row's shortcut button is the player action in the compact, regular
    // and small FM 27.2 templates. Classify it before the generic button
    // paths, even while its menu template is still binding.
    public static bool IsMatchPlayerAction(VisualElement element)
    {
        if (!element.ClassListContains("shortcut-fake-button")
            && !element.ClassListContains("match-squad-overview-compact")
            && !element.ClassListContains("squad-overview-player-block")
            && !element.ClassListContains("squad-overview-item"))
            return false;

        var row = Server.MatchSquadReadout.FindRowRoot(element);
        return row != null && ElementBridge.IsInPanel(row, "OverviewPrototype");
    }

    private static VisualElement FindPlayerDropdown(VisualElement element)
    {
        var child = FindChildDropdownElement(element);
        if (child != null) return child;

        var row = Server.MatchSquadReadout.FindRowRoot(element);
        if (row == null || !ElementBridge.IsInPanel(row, "OverviewPrototype"))
            return null;

        // The actual menu is a separate descendant of this player row. Its
        // template instance name varies between layouts; popup submenus are
        // outside the row, so they must never be selected here.
        VisualElement menu = null;
        return TryFindSingleRowDropdown(row, ref menu) ? menu : null;
    }

    private static bool TryFindSingleRowDropdown(VisualElement root, ref VisualElement menu)
    {
        for (int i = 0; i < root.hierarchy.childCount; i++)
        {
            var child = root.hierarchy[i];
            if (child.name == "BindingRoot_SquadOverviewPlayerBlock")
                continue;
            if (child.GetIl2CppType().Name == "SIDropdown")
            {
                if (menu != null) return false;
                menu = child;
                continue;
            }
            if (!TryFindSingleRowDropdown(child, ref menu)) return false;
        }
        return true;
    }

    private static VisualElement FindMoraleImage(VisualElement dataFrame)
    {
        for (int i = 0; i < dataFrame.hierarchy.childCount; i++)
        {
            var child = dataFrame.hierarchy[i];
            if (child.GetIl2CppType().Name == "SIVisible")
            {
                var img = FindByName(child, "image");
                if (img != null) return img;
            }
        }
        return null;
    }

    public DropdownAdapter GetChildDropdownAdapter()
    {
        var child = FindPlayerDropdown(Element);
        return child == null ? null : new DropdownAdapter(child);
    }

    public static bool IsSquadPlayerButton(VisualElement element)
        => FindChildDropdownElement(element) != null;
}
