using System;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace SteamAndPower;

public class BEWaterLoader : BlockEntity
{
	private BlockEntityBehaviorLiquidSystem LiquidSystemBehavior;

	public override void Initialize(ICoreAPI api)
	{
		base.Initialize(api);
		LiquidSystemBehavior = GetBehavior<BlockEntityBehaviorLiquidSystem>();
		if (LiquidSystemBehavior == null)
		{
			throw new Exception("Water loader block dint have `BlockEntityBehaviorLiquidSystem`");
		}
	}

	private bool IsLiquidSystemConnected()
	{
		return LiquidSystemBehavior.GetLiquidSystem() != null;
	}

	public float GetEmptySpace()
	{
		if (!IsLiquidSystemConnected())
		{
			return 0f;
		}
		return LiquidSystemBehavior.GetLiquidSystem().GetEmptySpace() * 1000f;
	}

	public float GetContainLiquid()
	{
		if (!IsLiquidSystemConnected())
		{
			return 0f;
		}
		return LiquidSystemBehavior.GetLiquidSystem().GetLiquidContainInLiters();
	}

	public void Fill(int mLiters)
	{
		if (IsLiquidSystemConnected())
		{
			LiquidSystemBehavior.GetLiquidSystem().Fill((float)mLiters / 100f / 1000f, 25f);
			LiquidSystemBehavior.GetLiquidSystem().BoilerController.MarkDirty();
		}
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		if (IsLiquidSystemConnected())
		{
			dsc.AppendLine(Lang.Get("boiler-water-loader-contains", GetContainLiquid().ToString("0.00")));
		}
	}
}
