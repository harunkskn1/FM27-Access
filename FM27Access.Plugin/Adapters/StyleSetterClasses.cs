using UnityEngine.UIElements;

namespace FM27Access.Plugin.Adapters;

internal static class StyleSetterClasses
{
    // FM 27.2 stores the applied classes in the style setter's native core.
    internal static Il2CppSystem.Collections.Generic.List<string> GetApplied(VisualElement element)
        => element?.TryCast<SI.Bindable.SIStyleSetter>()?.m_core?.m_addedClasses;

    internal static string Read(VisualElement element)
    {
        var classes = GetApplied(element);
        if (classes == null) return null;
        var values = new List<string>(classes.Count);
        for (int i = 0; i < classes.Count; i++) values.Add(classes[i]);
        return string.Join(" ", values);
    }
}
