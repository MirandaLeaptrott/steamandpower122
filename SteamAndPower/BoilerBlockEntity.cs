using System;
using Vintagestory.API.Common;

namespace SteamAndPower;

public class BoilerBlockEntity : BlockEntity, IEntityLiquidSystem
{
	private BlockEntityBehaviorLiquidSystem LiquidSystemBehavior;

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		LiquidSystemBehavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (LiquidSystemBehavior == null)
		{
			throw new Exception("Engine block dont have `BlockEntityBehaviorLiquidSystem`");
		}
	}

	private bool IsLiquidSystemConnected()
	{
		if (LiquidSystemBehavior != null)
		{
			return LiquidSystemBehavior.GetLiquidSystem() != null;
		}
		return false;
	}

	private void CheckHeat(float hours)
	{
		IBoilerHeatSource becp = Api.World.BlockAccessor.GetBlockEntity(Pos.DownCopy())?.GetBehavior<IBoilerHeatSource>();
		if (becp != null && becp.IsBurning())
		{
			float temp = becp.GetTemperature();
			float joule = LiquidSystemBehavior.surfaceSize / 6f * 58f * (temp - LiquidSystemBehavior.GetLiquidSystem().GetTemperature()) * (hours * 60f * 60f);
			if (joule > 0f)
			{
				LiquidSystemBehavior.GetLiquidSystem().Heat(joule);
			}
		}
		else
		{
			LiquidSystemBehavior.GetLiquidSystem().SystemTemp.UnRegisterEvent(GetHashCode());
		}
	}

	public void OnSystemConnected(LiquidSystem LSystem)
	{
		IBoilerHeatSource becp = Api.World.BlockAccessor.GetBlockEntity(Pos.DownCopy())?.GetBehavior<IBoilerHeatSource>();
		if (becp != null && becp.IsBurning())
		{
			LSystem.SystemTemp.RegisterEvent(GetHashCode(), CheckHeat);
		}
	}

	public void RegisterBoilEvent()
	{
		if (IsLiquidSystemConnected() && Api.Side == EnumAppSide.Server)
		{
			LiquidSystemBehavior.GetLiquidSystem().SystemTemp.RegisterEvent(GetHashCode(), CheckHeat);
		}
	}

	public void OnSystemDisConnected(LiquidSystem LSystem)
	{
		LSystem.SystemTemp.UnRegisterEvent(GetHashCode());
	}

	public void OnRemove(LiquidSystem LSystem)
	{
		LSystem.SystemTemp.UnRegisterEvent(GetHashCode());
	}
}
