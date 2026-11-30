using BaseLib.Abstracts;
using GkBlitzTweaks.GkBlitzTweaksCode.Enchantments;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Powers;

public sealed class FlexPower : CustomTemporaryPowerModelWrapper<Flexing, StrengthPower>
{
    public override string CustomPackedIconPath => ModelDb.Power<StrengthPower>().PackedIconPath;
    public override string CustomBigIconPath => ModelDb.Power<StrengthPower>().ResolvedBigIconPath;
}