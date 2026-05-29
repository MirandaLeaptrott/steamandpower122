using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class BlockEntityFake : BlockEntity
{
	public BlockPos parentPos;

	public override void OnBlockBroken(IPlayer byPlayer = null)
	{
		Api.World.BlockAccessor.BreakBlock(parentPos, byPlayer);
		base.OnBlockBroken(byPlayer);
	}

	public override void ToTreeAttributes(ITreeAttribute tree)
	{
		tree.SetBlockPos("parent", parentPos);
		base.ToTreeAttributes(tree);
	}

	public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
	{
		parentPos = tree.GetBlockPos("parent");
		base.FromTreeAttributes(tree, worldAccessForResolve);
	}
}
