using System;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace SteamAndPower;

public class BEBFirePitHeatSource : BlockEntityBehavior, IBoilerHeatSource
{
	public new BlockEntityFirepit Blockentity;

	public BEBFirePitHeatSource(BlockEntity blockentity)
		: base(blockentity)
	{
		if (blockentity is BlockEntityFirepit)
		{
			Blockentity = (BlockEntityFirepit)blockentity;
			return;
		}
		throw new Exception("Block entity is not a `BlockEntityFirepit`");
	}

	public override void Initialize(ICoreAPI api, JsonObject properties)
	{
		base.Initialize(api, properties);
	}

	public float GetTemperature()
	{
		return Blockentity.furnaceTemperature;
	}

	public bool IsBurning()
	{
		if (!Blockentity.IsBurning)
		{
			return Blockentity.IsSmoldering;
		}
		return true;
	}
}
