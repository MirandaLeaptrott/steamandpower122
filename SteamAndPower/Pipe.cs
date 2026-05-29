using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class Pipe : Block
{
	public override bool TryPlaceBlock(IWorldAccessor world, IPlayer byPlayer, ItemStack itemstack, BlockSelection blockSel, ref string failureCode)
	{
		bool flag = base.TryPlaceBlock(world, byPlayer, itemstack, blockSel, ref failureCode);
		if (flag)
		{
			BlockFacing[] orient = Block.SuggestedHVOrientation(byPlayer, blockSel);
			if (orient.Length != 0)
			{
				Dictionary<string, Dictionary<string, string>> placing = Attributes["placingVariant"].AsObject<Dictionary<string, Dictionary<string, string>>>();
				if (placing != null)
				{
					Dictionary<string, string> variants = new Dictionary<string, string>();
					BlockFacing[] array = orient;
					foreach (BlockFacing face in array)
					{
						if (face != null && placing.TryGetValue(face.Opposite.Code, out var placingDict))
						{
							variants.AddRange(placingDict);
						}
					}
					if (variants.Count > 0)
					{
						AssetLocation blockCode = CodeWithVariants(variants);
						Block block = world.BlockAccessor.GetBlock(blockCode);
						if (block == null)
						{
							return false;
						}
						world.BlockAccessor.SetBlock(block.BlockId, blockSel.Position);
						BlockEntity be = world.BlockAccessor.GetBlockEntity(blockSel.Position);
						if (be != null)
						{
							BEBRotationSystem rotationSystem = be.GetBehavior<BEBRotationSystem>();
							if (rotationSystem != null && orient.Length != 0)
							{
								BlockFacing mainFace = orient[0];
								if (mainFace == BlockFacing.NORTH)
								{
									rotationSystem.Rotate(1);
								}
								else if (mainFace == BlockFacing.EAST)
								{
									rotationSystem.Rotate(0);
								}
								else if (mainFace == BlockFacing.UP)
								{
									rotationSystem.Rotate(2);
								}
							}
						}
						return true;
					}
				}
			}
		}
		return flag;
	}
}
