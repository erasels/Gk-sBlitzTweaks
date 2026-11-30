using BaseLib.Config;

namespace GkBlitzTweaks.GkBlitzTweaksCode;

public class Config : SimpleModConfig
{
    [ConfigHoverTip]
    [ConfigSlider(0, 3)]
    public static int BlitzEventNodes { get; set; } = 1;
}