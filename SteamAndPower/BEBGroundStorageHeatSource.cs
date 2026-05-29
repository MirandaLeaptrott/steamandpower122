using System;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace SteamAndPower;

public class BEBGroundStorageHeatSource : BlockEntityBehavior, IBoilerHeatSource
{
	public new BlockEntityGroundStorage Blockentity;

	public BEBGroundStorageHeatSource(BlockEntity blockentity)
		: base(blockentity)
	{
		if (blockentity is BlockEntityGroundStorage)
		{
			Blockentity = (BlockEntityGroundStorage)blockentity;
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
		return Blockentity.Inventory[0].Itemstack.Collectible.CombustibleProps.BurnTemperature;
	}

	public bool IsBurning()
	{
		return Blockentity.IsBurning;
	}
}
