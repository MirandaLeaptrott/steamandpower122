using System;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace SteamAndPower;

public class BEBCoalPileHeatSource : BlockEntityBehavior, IBoilerHeatSource
{
	public new BlockEntityCoalPile Blockentity;

	public BEBCoalPileHeatSource(BlockEntity blockentity)
		: base(blockentity)
	{
		if (blockentity is BlockEntityCoalPile)
		{
			Blockentity = (BlockEntityCoalPile)blockentity;
			return;
		}
		throw new Exception("Block entity is not a `BlockEntityCoalPile`");
	}

	public float GetTemperature()
	{
		return Blockentity.BurnTemperature;
	}

	public bool IsBurning()
	{
		return Blockentity.IsBurning;
	}
}
