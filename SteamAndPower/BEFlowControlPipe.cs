using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace SteamAndPower;

public class BEFlowControlPipe : BEPipe, IFlowControl
{
	public BlockFacing[] CheckFlowControl(BlockFacing[] allFaces)
	{
		if (base.Block.Variant["state"] == "open")
		{
			return allFaces;
		}
		return new BlockFacing[0];
	}

	public override void OnExchanged(Block block)
	{
		base.OnExchanged(block);
		if (IsLeaked())
		{
			LiquidSystemBehavior.GetLiquidSystem()?.DrainEvents.RegisterEvent(GetHashCode(), base.DrainSteam);
		}
		else
		{
			LiquidSystemBehavior.GetLiquidSystem()?.DrainEvents.UnRegisterEvent(GetHashCode());
		}
	}

	public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
	{
		base.GetBlockInfo(forPlayer, dsc);
		string state = base.Block.Variant["state"];
		dsc.AppendLine(Lang.Get("valve-" + state));
	}
}
