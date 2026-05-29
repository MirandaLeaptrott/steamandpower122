using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class SteamEngine : Block
{
	public override bool CanPlaceBlock(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref string failureCode)
	{
		if (!base.CanPlaceBlock(world, byPlayer, blockSel, ref failureCode))
		{
			return false;
		}
		BlockFacing[] orient = Block.SuggestedHVOrientation(byPlayer, blockSel);
		BlockEntityBehaviorSteamEngineWheal wheal = BlockEntitySteamEngine.GetFacingWheal(blockSel.Position, orient[0].Opposite, api);
		if (wheal != null)
		{
			if (wheal.IsEngineConnected())
			{
				failureCode = "multipleengine";
				return false;
			}
			if (Variant.Get("metal", "copper") != wheal.Block.Variant.Get("metal", "copper"))
			{
				failureCode = "differentmetal";
				return false;
			}
		}
		return true;
	}
}
