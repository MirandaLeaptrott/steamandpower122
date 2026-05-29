using System;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

internal class BlockEntitySteamEngine : BlockEntity, IEntityLiquidSystem
{
	private BlockEntityBehaviorLiquidSystem LiquidSystemBehavior;

	private BlockEntityBehaviorSteamEngineWheal WhealBehavior;

	public BlockFacing frontFace;

	private float steamVolumeUse = 2.4f;

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		frontFace = BlockFacing.FromCode(base.Block.Variant["side"]).Opposite;
		LiquidSystemBehavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (LiquidSystemBehavior == null)
		{
			throw new Exception("Engine block dont have `BlockEntityBehaviorLiquidSystem`");
		}
		TryConnectToWheal();
	}

	private bool IsWheelConnected()
	{
		return WhealBehavior != null;
	}

	private bool IsLiquidSystemConnected()
	{
		return LiquidSystemBehavior.GetLiquidSystem() != null;
	}

	private bool HavePressure()
	{
		return LiquidSystemBehavior.GetLiquidSystem().GetPressure() > 0f;
	}

	public void TryConnectToWheal()
	{
		BlockEntityBehaviorSteamEngineWheal whealBehavior = GetFacingWheal(Pos, frontFace, Api);
		if (whealBehavior != null && !whealBehavior.IsEngineConnected(frontFace.Opposite))
		{
			WhealBehavior = whealBehavior;
			WhealBehavior.SetAttachedFace(frontFace.Opposite);
		}
	}

	public void TryDisconnectWheal()
	{
		if (WhealBehavior != null)
		{
			WhealBehavior = null;
		}
	}

	public static BlockEntityBehaviorSteamEngineWheal GetFacingWheal(BlockPos pos, BlockFacing frontFace, ICoreAPI api)
	{
		BlockPos whealPos = pos.AddCopy(frontFace, 2);
		return api.World.BlockAccessor.GetBlockEntity(whealPos)?.GetBehavior<BlockEntityBehaviorSteamEngineWheal>();
	}

	private void CheckPressure(float hours)
	{
		if (IsWheelConnected())
		{
			if (HavePressure())
			{
				float volume = steamVolumeUse * hours;
				float steam = LiquidSystemBehavior.GetLiquidSystem().DrainSteam(volume);
				WhealBehavior.SetEnginePower((steam == 0f) ? 0f : (steam / volume));
			}
			else
			{
				WhealBehavior.SetEnginePower(0f);
			}
		}
	}

	public void OnSystemConnected(LiquidSystem LSystem)
	{
		LSystem.DrainEvents.RegisterEvent(GetHashCode(), CheckPressure);
	}

	public void OnSystemDisConnected(LiquidSystem LSystem)
	{
		if (IsWheelConnected())
		{
			WhealBehavior.SetEnginePower(0f);
		}
		LSystem.DrainEvents.UnRegisterEvent(GetHashCode());
	}

	public void OnRemove(LiquidSystem LSystem)
	{
		LSystem.DrainEvents.UnRegisterEvent(GetHashCode());
		if (IsWheelConnected())
		{
			WhealBehavior.SetEnginePower(0f);
			WhealBehavior.SetAttachedFace();
		}
	}

	public override void OnBlockRemoved()
	{
		if (IsWheelConnected())
		{
			WhealBehavior.SetEnginePower(0f);
			WhealBehavior.SetAttachedFace();
		}
		base.OnBlockRemoved();
	}
}
