using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

public class BoilerController : Block
{
	public override bool CanPlaceBlock(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref string failureCode)
	{
		BlockFacing[] orient = Block.SuggestedHVOrientation(byPlayer, blockSel);
		BoilerBlockEntity entity = world.BlockAccessor.GetBlockEntity<BoilerBlockEntity>(blockSel.Position.AddCopy(orient[0]));
		if (entity != null)
		{
			BlockEntityBehaviorLiquidSystem system = entity.GetBehavior<BlockEntityBehaviorLiquidSystem>();
			if (system != null && !system.HaveLiquidSystem())
			{
				return true;
			}
			failureCode = "onecontrolleralowed";
			return false;
		}
		failureCode = "conectedonboiler";
		base.CanPlaceBlock(world, byPlayer, blockSel, ref failureCode);
		return false;
	}
}
