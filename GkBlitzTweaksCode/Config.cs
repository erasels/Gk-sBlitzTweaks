using BaseLib.Config;

namespace GkBlitzTweaks.GkBlitzTweaksCode;

public class Config : SimpleModConfig
{
    // TODO: This has to be host based in multiplayer
    [ConfigHoverTip]
    [ConfigSlider(0, 3)]
    public static int BlitzEventNodes { get; set; } = 1;
}