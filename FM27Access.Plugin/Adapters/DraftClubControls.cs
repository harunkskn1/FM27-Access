using SI.Bindable;
using UnityEngine.UIElements;

namespace FM27Access.Plugin.Adapters;

internal static class DraftClubControls
{
    private const string PanelName = "FantasyDraftCreateAClubScreen";

    internal static bool TryGetStyleButtons(VisualElement element, out ButtonAdapter previous, out ButtonAdapter next)
    {
        previous = next = null;
        if (!IsDraftClub(element)) return false;

        var part = FindKitPart(element);
        var kit = FindKit(element);
        bool isCrest = kit == null && IsLogoStepper(element);
        if (!isCrest && (kit == null || part == null)) return false;

        var stepper = element.Cast<SIInputStepper>();
        var earlier = stepper.m_prevButton;
        var later = stepper.m_nextButton;
        // The native slots may still be binding. Let normal traversal handle
        // the widget until both controls exist.
        if (earlier == null || later == null) return false;
        var caption = isCrest ? "Club logo" : KitCaption(kit) + ", " + PartCaption(part);
        if (ElementBridge.IsVisibleInHierarchy(earlier))
            previous = new StyleButton(earlier, stepper, caption, false);
        if (ElementBridge.IsVisibleInHierarchy(later))
            next = new StyleButton(later, stepper, caption, true);
        return previous != null || next != null;
    }

    internal static string ButtonLabel(VisualElement element, string name)
    {
        var action = name switch
        {
            "ShuffleButton" => "Randomize kit",
            "AdvancedButton" => "Advanced kit options",
            "PrimaryColor" => "Colour 1",
            "SecondaryColor" => "Colour 2",
            "TertiaryColor" => "Colour 3",
            _ => null
        };
        if (action == null) return null;
        if (name is "PrimaryColor" or "SecondaryColor" or "TertiaryColor")
        {
            for (var current = element; current != null; current = current.hierarchy.parent)
            {
                var template = current.TryCast<TemplateContainer>()?.templateId;
                if (current.name is "FantasyDraft_CoreColoursPicker" or "FantasyDraft_CoreColousPicker"
                    || template is "FantasyDraft_CoreColoursPicker" or "FantasyDraft_CoreColousPicker")
                    return "Core colours, " + action;
            }
        }
        if (!IsDraftClub(element)) return null;
        var kit = FindKit(element);
        if (kit == null) return null;
        if (name is "ShuffleButton" or "AdvancedButton") return $"{KitCaption(kit)}, {action}";
        var part = FindKitPart(element);
        return part != null ? $"{KitCaption(kit)}, {PartCaption(part)}, {action}" : null;
    }

    internal static string PlayerPickLabel(VisualElement element)
    {
        if (element.name is not ("" or "DraftPlayerButton" or "draft-player-button" or "CellButton")
            || (string.IsNullOrEmpty(element.name) || element.name == "CellButton")
                && !element.ClassListContains("shuffle-draft-draft-tile-action-button")
                && !element.ClassListContains("shuffle-draft-draft-button-background"))
            return null;

        bool draftAction = false;
        for (var current = element; current != null; current = current.hierarchy.parent)
        {
            if (current.name is "ReturnPlayerEnabled" or "RemovePlayerEnabled" or "ShortlistButtonSwitch")
                return null;
            if (current.name is "DraftPlayerButton" or "draft-player-button"
                || current.ClassListContains("shuffle-draft-draft-button-background")
                || current.TryCast<TemplateContainer>()?.templateId == "DraftPlayerButton")
                draftAction = true;

            var panel = current.TryCast<SI.Bindable.Panel>();
            if (panel == null) continue;
            if (!draftAction || panel.PanelID?.name is not ("FantasyDraftClassicDraftPanel" or "ShuffleDraft_PlayerReportPanel"))
                return null;
            return Server.DocumentLanguage.IsTurkish(SI.Translation.TranslationManager.CurrentLanguage)
                ? "Drafta ekle" : "Add to draft";
        }
        return null;
    }

    private static bool IsDraftClub(VisualElement element)
    {
        for (var current = element; current != null; current = current.hierarchy.parent)
        {
            if (current.name == PanelName) return true;
            var panel = current.TryCast<SI.Bindable.Panel>();
            if (panel != null) return panel.PanelID?.name == PanelName;
        }
        return false;
    }

    private static VisualElement FindKit(VisualElement element) =>
        FindAncestor(element, "HomeKitRemapper", "AwayKitRemapper");

    private static VisualElement FindKitPart(VisualElement element) =>
        FindAncestor(element, "ShirtRemapper", "ShortsRemapper", "SocksRemapper");

    private static bool IsLogoStepper(VisualElement element)
    {
        for (var current = element; current != null; current = current.hierarchy.parent)
            if (current.name == "ClubCrest" || current.TryCast<TemplateContainer>()?.templateId == "inputs-stepper-style")
                return true;
        return false;
    }

    private static VisualElement FindAncestor(VisualElement element, string first, string second = null, string third = null)
    {
        for (var current = element; current != null; current = current.hierarchy.parent)
        {
            var name = current.name;
            if (name == first || (second != null && name == second) || (third != null && name == third))
                return current;
        }
        return null;
    }

    private static string KitCaption(VisualElement kit) =>
        Caption(kit, "KitHeader") ?? (kit.name == "HomeKitRemapper" ? "Home kit" : "Away kit");

    private static string PartCaption(VisualElement part) => Caption(part, "HeadingText") ?? (part.name switch
    {
        "ShirtRemapper" => "Shirt",
        "ShortsRemapper" => "Shorts",
        _ => "Socks"
    });

    private static string Caption(VisualElement root, string name)
    {
        foreach (var label in NativeTreeQuery.All<TextElement>(root, name))
            if (ElementBridge.IsVisibleInHierarchy(label) && !string.IsNullOrWhiteSpace(label.text))
                return label.text;
        return null;
    }

    private sealed class StyleButton : ButtonAdapter
    {
        private readonly SIInputStepper stepper;
        private readonly string caption;
        private readonly bool forward;

        internal StyleButton(SIButton button, SIInputStepper stepper, string caption, bool forward) : base(button)
        {
            this.stepper = stepper;
            this.caption = caption;
            this.forward = forward;
        }

        public override string GetLabel()
        {
            var action = forward ? "Next style" : "Previous style";
            var value = stepper.m_label?.text;
            return string.IsNullOrWhiteSpace(value) ? $"{caption}, {action}" : $"{caption}, {action}, {value}";
        }

        public override void Activate()
        {
            var current = forward ? stepper.m_nextButton : stepper.m_prevButton;
            if (current == null || current.Pointer != Element.Pointer || !current.enabledInHierarchy
                || !ElementBridge.IsVisibleInHierarchy(current))
                throw new InvalidOperationException("The native style button is no longer available.");
            if (forward) stepper.FireNext();
            else stepper.FirePrev();
        }
    }
}
