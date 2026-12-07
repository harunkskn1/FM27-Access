namespace FM27Access.Navigation;

/// <summary>Apply the saved Companion theme before either document draws its body.</summary>
public static class CompanionTheme
{
    public const string Head =
        "<style>html{color-scheme:light;background:#fff;color:#111}"
        + "html[data-theme=dark]{color-scheme:dark;background:#17191c;color:#f1f3f5}</style>"
        + "<script>try{document.documentElement.dataset.theme=localStorage.getItem('fm27-companion-theme')==='dark'?'dark':'light';}catch(_){}</script>";
}
