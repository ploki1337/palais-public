using palais.Menu.Core;

namespace palais.Menu.UI;

public class Theme
{
    public static readonly Theme Dark = new Theme();

    public RColor MainBg { get; set; } = new RColor(10, 10, 10, 255);
    public RColor PanelBg { get; set; } = new RColor(15, 15, 15, 255);
    public RColor Border { get; set; } = new RColor(35, 35, 35, 255);
    public RColor TextDark { get; set; } = new RColor(110, 110, 110, 255);
    public RColor TextLight { get; set; } = new RColor(240, 240, 240, 255);
    public RColor Accent { get; set; } = RColor.White;
}