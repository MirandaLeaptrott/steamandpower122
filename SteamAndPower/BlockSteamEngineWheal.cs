using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;
using Vintagestory.GameContent.Mechanics;

namespace SteamAndPower;

public class BlockSteamEngineWheal : BlockMPBase
{
	private BlockFacing powerOutFacing;

	public override void OnLoaded(ICoreAPI api)
	{
		powerOutFacing = BlockFacing.FromCode(Variant["side"]);
		base.OnLoaded(api);
	}

	private BlockPos[] GetFakeBlocksPosition(BlockPos pos, BlockFacing face)
	{
		BlockPos[] allPositions = new BlockPos[8];
		int index = 0;
		for (int dy = -1; dy <= 1; dy++)
		{
			for (int d = -1; d <= 1; d++)
			{
				if (dy != 0 || d != 0)
				{
					allPositions[index] = new BlockPos((!face.IsAxisWE) ? (pos.X + d) : pos.X, pos.Y + dy, face.IsAxisWE ? (pos.Z + d) : pos.Z, pos.dimension);
					index++;
				}
			}
		}
		return allPositions;
	}

	public override void DidConnectAt(IWorldAccessor world, BlockPos pos, BlockFacing face)
	{
	}

	public override bool HasMechPowerConnectorAt(IWorldAccessor world, BlockPos pos, BlockFacing face, BlockMPBase forBlock)
	{
		return face == powerOutFacing;
	}

	public override bool TryPlaceBlock(IWorldAccessor world, IPlayer byPlayer, ItemStack itemstack, BlockSelection blockSel, ref string failureCode)
	{
		if (!CanPlaceBlock(world, byPlayer, blockSel, ref failureCode))
		{
			return false;
		}
		bool num = base.TryPlaceBlock(world, byPlayer, itemstack, blockSel, ref failureCode);
		if (num)
		{
			BlockFacing[] orient = Block.SuggestedHVOrientation(byPlayer, blockSel);
			PlaceFakeBlocks(world, blockSel.Position, orient[0]);
			WasPlaced(world, blockSel.Position, orient[0]);
		}
		return num;
	}

	public override bool tryConnect(IWorldAccessor world, IPlayer byPlayer, BlockPos pos, BlockFacing face)
	{
		return base.tryConnect(world, byPlayer, pos, face.Opposite);
	}

	private void PlaceFakeBlocks(IWorldAccessor world, BlockPos pos, BlockFacing face)
	{
		Block toPlaceBlock = world.GetBlock(new AssetLocation("steamandpower:steamenginewhealfake"));
		BlockPos[] fakeBlocksPosition = GetFakeBlocksPosition(pos, face);
		foreach (BlockPos tmpPos in fakeBlocksPosition)
		{
			world.BlockAccessor.SetBlock(toPlaceBlock.BlockId, tmpPos);
			if (world.BlockAccessor.GetBlockEntity(tmpPos) is BlockEntityFake be)
			{
				be.parentPos = pos;
			}
		}
	}

	public override void WasPlaced(IWorldAccessor world, BlockPos ownPos, BlockFacing connectedOnFacing)
	{
		base.WasPlaced(world, ownPos, connectedOnFacing);
		List<BlockEntitySteamEngine> engines = GetNearFacedEngines(world, ownPos, connectedOnFacing);
		if (engines.Count > 0)
		{
			engines.First().TryConnectToWheal();
		}
	}

	public override bool CanPlaceBlock(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref string failureCode)
	{
		if (!base.CanPlaceBlock(world, byPlayer, blockSel, ref failureCode))
		{
			return false;
		}
		BlockPos pos = blockSel.Position;
		BlockSelection bs = blockSel.Clone();
		BlockFacing[] orient = Block.SuggestedHVOrientation(byPlayer, blockSel);
		BlockPos[] fakeBlocksPosition = GetFakeBlocksPosition(pos, orient[0]);
		foreach (BlockPos tmpPos in fakeBlocksPosition)
		{
			bs.Position = tmpPos;
			if (!base.CanPlaceBlock(world, byPlayer, bs, ref failureCode))
			{
				return false;
			}
		}
		List<BlockEntitySteamEngine> engines = GetNearFacedEngines(world, pos, orient[0]);
		if (engines.Count > 1)
		{
			failureCode = "multipleengine";
			return false;
		}
		if (engines.Count == 1)
		{
			string text = Variant.Get("metal", "copper");
			BlockEntitySteamEngine engine = engines.First();
			if (text != engine.Block.Variant.Get("metal", "copper"))
			{
				failureCode = "differentmetal";
				return false;
			}
		}
		return true;
	}

	private List<BlockEntitySteamEngine> GetNearFacedEngines(IWorldAccessor world, BlockPos pos, BlockFacing face)
	{
		List<BlockEntitySteamEngine> allEngines = new List<BlockEntitySteamEngine>();
		for (int d = -2; d <= 2; d += 4)
		{
			BlockPos position = new BlockPos((!face.IsAxisWE) ? (pos.X + d) : pos.X, pos.Y, face.IsAxisWE ? (pos.Z + d) : pos.Z, pos.dimension);
			BlockEntitySteamEngine entity = world.BlockAccessor.GetBlockEntity<BlockEntitySteamEngine>(position);
			if (entity != null && position.AddCopy(entity.frontFace, 2).Equals(pos))
			{
				allEngines.Add(entity);
			}
		}
		return allEngines;
	}

	public override void OnBlockRemoved(IWorldAccessor world, BlockPos pos)
	{
		base.OnBlockRemoved(world, pos);
		BlockFacing face = BlockFacing.FromCode(Variant["side"]);
		BlockPos[] fakeBlocksPosition = GetFakeBlocksPosition(pos, face);
		foreach (BlockPos tmpPos in fakeBlocksPosition)
		{
			if (world.BlockAccessor.GetBlockEntity(tmpPos) is BlockEntityFake be && pos.Equals(be.parentPos))
			{
				be.parentPos = null;
				world.BlockAccessor.SetBlock(0, tmpPos);
			}
		}
		List<BlockEntitySteamEngine> engines = GetNearFacedEngines(world, pos, powerOutFacing);
		if (engines.Count > 0)
		{
			engines.First().TryDisconnectWheal();
		}
	}
}
