using UnityEngine.UIElements;

namespace FM27Access.Plugin.Adapters;

internal class SpriteImageAdapter : PluginAdapterBase
{
    private readonly string _label;
    private readonly bool _isCondition;

    public SpriteImageAdapter(VisualElement element, string label) : base(element)
    {
        _label = label;
        _isCondition = SpriteHelper.TryConditionLabel(SpriteHelper.ReadSpriteName(element)) != null;
    }

    public override string Role => "image";
    public override bool CanActivate => false;
    public override string GetLabel() => _isCondition
        ? SpriteHelper.TryConditionLabel(SpriteHelper.ReadSpriteName(Element)) ?? Speech.Degrade.Unreadable
        : _label;
    public override string GetState() => "";
    public override string GetAnnouncement() => GetLabel();
    public override void Activate() { }
}
